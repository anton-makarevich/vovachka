#!/usr/bin/env python3
"""Recover the Act I–III runtime assets from the legacy VB6 tree.

The manifest in ``assets/manifest.json`` is the source of truth for asset keys,
deterministic output paths, legacy sources, and conversion kinds. The legacy
files are only read when this script runs; runtime builds consume the committed
output under ``assets/``.

Usage:
    python tools/assets/recover_legacy_assets.py
    python tools/assets/recover_legacy_assets.py --source references/Old/Vovachka --output assets
"""

from __future__ import annotations

import argparse
import bisect
import io
import json
import math
import os
import shutil
import struct
import sys
import tempfile
import wave
from array import array
from contextlib import contextmanager
from pathlib import Path

from PIL import Image, ImageDraw

REPO_ROOT = Path(__file__).resolve().parents[2]
REFERENCES_ROOT = (REPO_ROOT / "references").resolve()
LEGACY_PREFIX = "references/Old/Vovachka/"
AUTHORED_SOURCE = "authored"
DEFAULT_SOURCE = "references/Old/Vovachka"
DEFAULT_OUTPUT = "assets"
DEFAULT_MANIFEST = "assets/manifest.json"
SAMPLE_RATE = 11025
PERCUSSION_CHANNEL = 9
WAVETABLE_SIZE = 1024
WAVETABLE_MASK = WAVETABLE_SIZE - 1
NOISE_SIZE = 2048
NOISE_MASK = NOISE_SIZE - 1
UI_ICON_SIZE = 32
BLACK = (0, 0, 0, 255)
WHITE = (255, 255, 255, 255)
NAVY = (0, 0, 128, 255)
LIGHT_GREY = (192, 192, 192, 255)
GREY = (128, 128, 128, 255)


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", default=DEFAULT_SOURCE, help="legacy Vovachka source directory")
    parser.add_argument("--output", default=DEFAULT_OUTPUT, help="runtime content output directory")
    parser.add_argument("--manifest", default=DEFAULT_MANIFEST, help="asset manifest path")
    return parser.parse_args()


def resolve_repo_path(value: str) -> Path:
    path = Path(value)
    return path if path.is_absolute() else (REPO_ROOT / path)


def validate_boundaries(source_root: Path, output_root: Path, manifest_path: Path) -> None:
    """Validate the source/output/manifest boundaries before any file I/O."""
    source = source_root.resolve()
    output = output_root.resolve()
    manifest = manifest_path.resolve()
    if not source.is_relative_to(REFERENCES_ROOT):
        raise ValueError(
            f"Legacy source root '{source_root}' must stay inside the read-only references tree."
        )
    if output.is_relative_to(REFERENCES_ROOT) or REFERENCES_ROOT.is_relative_to(output):
        raise ValueError(
            f"Output root '{output_root}' must not overlap the read-only references tree."
        )
    if output == source or output.is_relative_to(source) or source.is_relative_to(output):
        raise ValueError(
            f"Output root '{output_root}' must not overlap the legacy source root '{source_root}'."
        )
    if manifest.is_relative_to(REFERENCES_ROOT):
        raise ValueError(
            f"Manifest path '{manifest_path}' must not be inside the read-only references tree."
        )
    if not source.is_dir():
        raise ValueError(f"Legacy source root '{source_root}' does not exist or is not a directory.")
    if not manifest.is_file():
        raise ValueError(f"Manifest '{manifest_path}' does not exist or is not a file.")


def resolve_legacy_source(source_root: Path, manifest_source: str) -> Path:
    if not isinstance(manifest_source, str) or not manifest_source.startswith(LEGACY_PREFIX):
        raise ValueError(
            f"Manifest source '{manifest_source}' must stay under '{LEGACY_PREFIX}'."
        )
    relative = manifest_source[len(LEGACY_PREFIX) :]
    if not relative or Path(relative).is_absolute():
        raise ValueError(f"Manifest source '{manifest_source}' is not a relative legacy path.")
    resolved = (source_root / relative).resolve()
    if not resolved.is_relative_to(source_root.resolve()):
        raise ValueError(
            f"Manifest source '{manifest_source}' escapes the legacy source root '{source_root}'."
        )
    if not resolved.is_relative_to(REFERENCES_ROOT):
        raise ValueError(
            f"Manifest source '{manifest_source}' escapes the read-only references tree."
        )
    if not resolved.is_file():
        raise ValueError(f"Legacy source file '{resolved}' does not exist.")
    return resolved


def resolve_destination(output_root: Path, relative_file: str) -> Path:
    if not isinstance(relative_file, str) or not relative_file:
        raise ValueError("Manifest output file must be a non-empty relative path.")
    relative = Path(relative_file)
    if relative.is_absolute() or ".." in relative.parts:
        raise ValueError(f"Manifest output '{relative_file}' must stay inside the output root.")
    output = output_root.resolve()
    destination = (output / relative).resolve()
    if destination == output or not destination.is_relative_to(output):
        raise ValueError(
            f"Manifest output '{relative_file}' escapes the output root '{output_root}'."
        )
    if destination.is_relative_to(REFERENCES_ROOT):
        raise ValueError(
            f"Manifest output '{relative_file}' must not write into the read-only references tree."
        )
    return destination


@contextmanager
def staged_destination(destination: Path):
    """Write to a sibling temporary file and atomically replace on success."""
    destination.parent.mkdir(parents=True, exist_ok=True)
    file_descriptor, temporary_name = tempfile.mkstemp(
        prefix=f".{destination.name}.",
        suffix=".tmp",
        dir=destination.parent,
    )
    os.close(file_descriptor)
    temporary_path = Path(temporary_name)
    try:
        yield temporary_path
        os.replace(temporary_path, destination)
    except BaseException:
        temporary_path.unlink(missing_ok=True)
        raise


def read_vlq(data: bytes, index: int) -> tuple[int, int]:
    value = 0
    while True:
        byte = data[index]
        index += 1
        value = (value << 7) | (byte & 0x7F)
        if not byte & 0x80:
            return value, index


def parse_midi(path: Path) -> tuple[list[dict], list[tuple[int, int]], int, int]:
    data = path.read_bytes()
    if data[:4] != b"MThd":
        raise ValueError(f"{path} is not a Standard MIDI File")
    header_length, _format, track_count, division = struct.unpack_from(">IHHH", data, 4)
    if division & 0x8000:
        raise ValueError(f"{path} uses SMPTE time division, which is not supported")
    offset = 8 + header_length
    raw_events: list[tuple[int, int, str, tuple]] = []
    order = 0
    track_end_tick = 0
    for track_index in range(track_count):
        if data[offset : offset + 4] != b"MTrk":
            raise ValueError(f"{path} track {track_index} has no MTrk header")
        length = struct.unpack_from(">I", data, offset + 4)[0]
        track = data[offset + 8 : offset + 8 + length]
        offset += 8 + length
        index = 0
        tick = 0
        running_status: int | None = None
        while index < len(track):
            delta, index = read_vlq(track, index)
            tick += delta
            first = track[index]
            if first & 0x80:
                status = first
                index += 1
                if status < 0xF0:
                    running_status = status
            elif running_status is None:
                raise ValueError(f"{path} track {track_index} has running status without a prior status byte")
            else:
                status = running_status

            if status == 0xFF:
                meta_type = track[index]
                index += 1
                length_value, index = read_vlq(track, index)
                payload = track[index : index + length_value]
                index += length_value
                if meta_type == 0x51 and length_value == 3:
                    tempo = int.from_bytes(payload, "big")
                    raw_events.append((tick, order, "tempo", (tempo,)))
                elif meta_type == 0x2F:
                    track_end_tick = max(track_end_tick, tick)
            elif status in (0xF0, 0xF7):
                length_value, index = read_vlq(track, index)
                index += length_value
            else:
                event_type = status & 0xF0
                channel = status & 0x0F
                if event_type in (0xC0, 0xD0):
                    data1 = track[index]
                    index += 1
                    if event_type == 0xC0:
                        raw_events.append((tick, order, "program", (channel, data1)))
                else:
                    data1, data2 = track[index], track[index + 1]
                    index += 2
                    if event_type == 0x90 and data2 > 0:
                        raw_events.append((tick, order, "note_on", (channel, data1, data2)))
                    elif event_type == 0x80 or (event_type == 0x90 and data2 == 0):
                        raw_events.append((tick, order, "note_off", (channel, data1)))
                    # Control changes and pitch bends are intentionally ignored by the
                    # lightweight synthesiser; note timing, tempo, program, and velocity
                    # are preserved.
            order += 1

    raw_events.sort(key=lambda event: (event[0], event[1]))
    tempos: list[tuple[int, int]] = [(0, 500000)]
    programs: dict[int, int] = {}
    active_notes: dict[tuple[int, int], list[tuple[int, int, int]]] = {}
    notes: list[dict] = []

    for tick, _order, kind, payload in raw_events:
        if kind == "tempo":
            tempo = payload[0]
            if tempos and tempos[-1][0] == tick:
                tempos[-1] = (tick, tempo)
            else:
                tempos.append((tick, tempo))
        elif kind == "program":
            channel, program = payload
            programs[channel] = program
        elif kind == "note_on":
            channel, pitch, velocity = payload
            active_notes.setdefault((channel, pitch), []).append((tick, programs.get(channel, 0), velocity))
        elif kind == "note_off":
            channel, pitch = payload
            stack = active_notes.get((channel, pitch))
            if not stack:
                continue
            start_tick, program, velocity = stack.pop(0)
            if tick > start_tick:
                notes.append(
                    {
                        "start_tick": start_tick,
                        "end_tick": tick,
                        "channel": channel,
                        "program": program,
                        "pitch": pitch,
                        "velocity": velocity,
                    }
                )

    end_tick = max(track_end_tick, max((event[0] for event in raw_events), default=0))
    for (channel, pitch), stack in active_notes.items():
        for start_tick, program, velocity in stack:
            if end_tick > start_tick:
                notes.append(
                    {
                        "start_tick": start_tick,
                        "end_tick": end_tick,
                        "channel": channel,
                        "program": program,
                        "pitch": pitch,
                        "velocity": velocity,
                    }
                )

    return notes, tempos, division, end_tick


def build_tempo_segments(tempos: list[tuple[int, int]], division: int) -> tuple[list[int], list[float]]:
    ticks: list[int] = []
    seconds: list[float] = []
    current_tick = 0
    current_seconds = 0.0
    current_tempo = 500000
    for tick, tempo in tempos:
        if tick > current_tick:
            current_seconds += (tick - current_tick) * current_tempo / 1_000_000.0 / division
            current_tick = tick
        current_tempo = tempo
        if ticks and ticks[-1] == tick:
            seconds[-1] = current_seconds
        else:
            ticks.append(tick)
            seconds.append(current_seconds)
    return ticks, seconds


def midi_tick_to_seconds(tick: int, tempos: list[tuple[int, int]], division: int) -> float:
    ticks, seconds = build_tempo_segments(tempos, division)
    index = bisect.bisect_right(ticks, tick) - 1
    index = max(index, 0)
    return seconds[index] + (tick - ticks[index]) * tempos[index][1] / 1_000_000.0 / division


def make_wavetable(function) -> list[float]:
    return [function(2.0 * math.pi * index / WAVETABLE_SIZE) for index in range(WAVETABLE_SIZE)]


def make_noise_table() -> list[float]:
    state = 0x12345678
    values: list[float] = []
    for _ in range(NOISE_SIZE):
        state ^= (state << 13) & 0xFFFFFFFF
        state ^= state >> 17
        state ^= (state << 5) & 0xFFFFFFFF
        values.append(((state & 0xFFFF) / 32768.0) - 1.0)
    return values


SINE_TABLE = make_wavetable(math.sin)
TRIANGLE_TABLE = make_wavetable(lambda phase: 2.0 / math.pi * math.asin(math.sin(phase)))
SAW_TABLE = make_wavetable(lambda phase: (phase / math.pi) - 1.0 if phase <= math.pi else 2.0 - (phase / math.pi))
SQUARE_TABLE = make_wavetable(lambda phase: 1.0 if math.sin(phase) >= 0.0 else -1.0)
NOISE_TABLE = make_noise_table()


def instrument_voice(program: int) -> tuple[str, float, float, float, float]:
    """Returns (waveform, harmonics, attack_seconds, decay_per_second, duration_scale)."""
    if program == 0:
        return ("piano", 1.0, 0.004, 1.8, 1.0)
    if program == 11:
        return ("vibes", 0.9, 0.004, 1.1, 1.25)
    if program in (28, 29, 30, 31):
        return ("guitar", 0.75, 0.002, 4.0, 0.9)
    if program == 38:
        return ("bass", 0.9, 0.004, 1.4, 1.05)
    if program in (24, 25, 26, 27):
        return ("guitar", 0.8, 0.003, 2.8, 1.0)
    if program == 33:
        return ("bass", 0.85, 0.003, 1.6, 1.0)
    if program in (40, 41, 42, 43, 44, 45, 46, 47, 110, 111):
        return ("bowed", 0.85, 0.045, 0.35, 1.1)
    if program in (104, 105, 106, 107):
        return ("guitar", 0.7, 0.002, 3.6, 0.95)
    if 16 <= program <= 23:
        return ("organ", 0.8, 0.01, 0.05, 1.0)
    return ("piano", 0.8, 0.005, 1.5, 1.0)


def render_midi_to_wav(midi_path: Path, wav_path: Path) -> None:
    notes, tempos, division, end_tick = parse_midi(midi_path)
    if not notes:
        raise ValueError(f"{midi_path} contains no notes")
    for note in notes:
        note["start_seconds"] = midi_tick_to_seconds(note["start_tick"], tempos, division)
        note["end_seconds"] = midi_tick_to_seconds(note["end_tick"], tempos, division)
    duration = max(
        midi_tick_to_seconds(end_tick, tempos, division),
        max(note["end_seconds"] for note in notes),
    )
    total_samples = max(1, int(math.ceil(duration * SAMPLE_RATE)))
    mix = array("f", [0.0]) * total_samples

    for note in notes:
        start_sample = int(note["start_seconds"] * SAMPLE_RATE)
        end_sample = min(total_samples, int(note["end_seconds"] * SAMPLE_RATE))
        sample_count = end_sample - start_sample
        if sample_count <= 0:
            continue
        velocity = note["velocity"] / 127.0
        if note["channel"] == PERCUSSION_CHANNEL:
            render_percussion(mix, start_sample, sample_count, note["pitch"], velocity)
            continue
        waveform, harmonics, attack_seconds, decay_per_second, duration_scale = instrument_voice(note["program"])
        frequency = 440.0 * (2.0 ** ((note["pitch"] - 69) / 12.0))
        phase_step = frequency / SAMPLE_RATE * WAVETABLE_SIZE
        attack_samples = max(1, int(attack_seconds * SAMPLE_RATE))
        release_samples = min(64, max(1, sample_count // 4))
        release_start = end_sample - release_samples
        decay = math.exp(-decay_per_second / SAMPLE_RATE)
        amplitude = (velocity ** 1.25) * 0.24 * harmonics * duration_scale
        phase = 0.0
        envelope = amplitude
        table = SINE_TABLE
        if waveform == "guitar":
            table = SAW_TABLE
        elif waveform == "bass":
            table = SQUARE_TABLE
        elif waveform == "bowed":
            table = TRIANGLE_TABLE
        elif waveform == "organ":
            table = SQUARE_TABLE
        for sample_index in range(start_sample, end_sample):
            attack = min(1.0, (sample_index - start_sample + 1) / attack_samples)
            value = table[int(phase) & WAVETABLE_MASK]
            if waveform in ("piano", "vibes"):
                value += 0.35 * SINE_TABLE[int(phase * 2.0) & WAVETABLE_MASK]
            elif waveform in ("guitar", "bowed"):
                value = 0.75 * value + 0.25 * SINE_TABLE[int(phase) & WAVETABLE_MASK]
            elif waveform == "bass":
                value = 0.55 * value + 0.45 * SINE_TABLE[int(phase) & WAVETABLE_MASK]
            if sample_index >= release_start:
                value *= max(0.0, (end_sample - sample_index) / release_samples)
            mix[sample_index] += value * envelope * attack
            envelope *= decay
            phase += phase_step
            if phase >= WAVETABLE_SIZE:
                phase %= WAVETABLE_SIZE

    peak = max((abs(value) for value in mix), default=0.0)
    scale = (0.88 / peak) if peak > 0.88 else 1.0
    frames = array("h", (int(max(-1.0, min(1.0, value * scale)) * 32767) for value in mix))
    wav_path.parent.mkdir(parents=True, exist_ok=True)
    with wave.open(str(wav_path), "wb") as output:
        output.setnchannels(1)
        output.setsampwidth(2)
        output.setframerate(SAMPLE_RATE)
        output.writeframes(frames.tobytes())


def render_percussion(mix: array, start_sample: int, sample_count: int, pitch: int, velocity: float) -> None:
    amplitude = (velocity ** 1.25) * 0.42
    if pitch in (35, 36):  # bass drum
        phase = 0.0
        for offset in range(sample_count):
            seconds = offset / SAMPLE_RATE
            frequency = 55.0 + 90.0 * math.exp(-seconds * 30.0)
            phase += frequency / SAMPLE_RATE * WAVETABLE_SIZE
            envelope = math.exp(-seconds * 14.0) * amplitude
            mix[start_sample + offset] += SINE_TABLE[int(phase) & WAVETABLE_MASK] * envelope
        return
    decay = 20.0 if pitch in (38, 40) else 55.0
    if pitch in (42, 44, 46):
        decay = 70.0
    elif pitch in (49, 51, 52, 55, 57, 59):
        decay = 8.0
    noise_index = 0
    noise_step = 1 + (pitch % 5)
    for offset in range(sample_count):
        seconds = offset / SAMPLE_RATE
        envelope = math.exp(-seconds * decay) * amplitude
        tone = 0.0
        if pitch in (38, 40):
            tone = SINE_TABLE[int(300.0 * seconds * WAVETABLE_SIZE) & WAVETABLE_MASK] * 0.15
        mix[start_sample + offset] += (NOISE_TABLE[noise_index & NOISE_MASK] * 0.8 + tone) * envelope
        noise_index += noise_step


def validate_texture(entry: dict, path: Path) -> None:
    extension = Path(entry["file"]).suffix.lower()
    if extension == ".png":
        expected_format = "PNG"
    elif extension == ".jpg":
        expected_format = "JPEG"
    else:
        raise ValueError(f"Unsupported texture extension '{extension}' for '{entry['key']}'")
    expected = (int(entry["width"]), int(entry["height"]))
    with Image.open(path) as image:
        if image.format != expected_format:
            raise ValueError(
                f"Texture '{entry['key']}' is {image.format}, expected {expected_format}"
            )
        if image.size != expected:
            raise ValueError(
                f"Texture '{entry['key']}' is {image.size[0]}x{image.size[1]}, expected {expected[0]}x{expected[1]}"
            )


def generate_ui_icon(key: str, destination: Path) -> None:
    """Render an original pixel-art UI icon matching the recovered 32x32 icon format."""
    image = Image.new("RGBA", (UI_ICON_SIZE, UI_ICON_SIZE), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    if key == "ui.menu.icon":
        for y in (6, 14, 22):
            draw.rectangle((6, y, 25, y + 3), fill=WHITE, outline=BLACK)
    elif key == "ui.save.icon":
        draw.polygon([(3, 3), (22, 3), (29, 10), (29, 29), (3, 29)], fill=BLACK)
        draw.polygon([(4, 4), (21, 4), (28, 11), (28, 28), (4, 28)], fill=NAVY)
        draw.rectangle((9, 4, 21, 12), fill=LIGHT_GREY, outline=BLACK)
        draw.rectangle((16, 5, 20, 9), fill=BLACK)
        draw.rectangle((7, 16, 24, 26), fill=WHITE, outline=BLACK)
        draw.line((10, 20, 21, 20), fill=GREY)
        draw.line((10, 23, 18, 23), fill=GREY)
    else:
        raise ValueError(f"Unsupported authored UI icon '{key}'")
    image.save(destination, format="PNG")


def extract_frx_payload(frx_path: Path, offset_value: str) -> bytes:
    offset = int(offset_value, 16)
    data = frx_path.read_bytes()
    if offset < 0 or offset + 12 > len(data):
        raise ValueError(f"'{frx_path}' has no FRX chunk at 0x{offset:X}")
    length = struct.unpack_from("<I", data, offset + 8)[0]
    end = offset + 12 + length
    if end > len(data):
        raise ValueError(f"'{frx_path}' FRX chunk at 0x{offset:X} extends past end of file")
    return data[offset + 12 : end]


def convert_texture(entry: dict, source: Path | None, destination: Path) -> None:
    conversion = entry["conversion"]
    if conversion not in ("copy", "ico-to-png", "image-to-png", "generated-png", "frx-jpeg", "frx-image-to-png"):
        raise ValueError(f"Unsupported texture conversion '{conversion}' for '{entry['key']}'")
    with staged_destination(destination) as temporary_path:
        if conversion == "generated-png":
            generate_ui_icon(entry["key"], temporary_path)
        elif conversion == "copy":
            shutil.copyfile(source, temporary_path)
        elif conversion == "frx-jpeg":
            temporary_path.write_bytes(extract_frx_payload(source, entry["frxOffset"]))
        elif conversion == "frx-image-to-png":
            payload = extract_frx_payload(source, entry["frxOffset"])
            with Image.open(io.BytesIO(payload)) as image:
                converted = image.convert("RGBA")
                converted.save(temporary_path, format="PNG")
        else:
            with Image.open(source) as image:
                converted = image.convert("RGBA")
                converted.save(temporary_path, format="PNG")
        validate_texture(entry, temporary_path)


def read_wav_format_chunk_size(path: Path) -> int:
    data = path.read_bytes()
    if len(data) < 12 or data[:4] != b"RIFF" or data[8:12] != b"WAVE":
        raise ValueError(f"'{path}' is not a RIFF/WAVE file")
    offset = 12
    while offset + 8 <= len(data):
        chunk_id = data[offset : offset + 4]
        chunk_size = struct.unpack_from("<I", data, offset + 4)[0]
        if chunk_id == b"fmt ":
            return chunk_size
        offset += 8 + chunk_size + (chunk_size & 1)
    raise ValueError(f"'{path}' is missing a fmt chunk")


def normalize_pcm_wav(source: Path, destination: Path) -> None:
    with wave.open(str(source), "rb") as audio:
        if audio.getcomptype() != "NONE":
            raise ValueError(f"{source} must be uncompressed PCM")
        channels = audio.getnchannels()
        sample_rate = audio.getframerate()
        source_width = audio.getsampwidth()
        frames = audio.readframes(audio.getnframes())
    if source_width == 1:
        samples = array("h", ((value - 128) * 256 for value in frames))
        if sys.byteorder == "big":
            samples.byteswap()
        pcm = samples.tobytes()
    elif source_width == 2:
        pcm = frames
    else:
        raise ValueError(f"{source} must be 8-bit or 16-bit PCM")
    destination.parent.mkdir(parents=True, exist_ok=True)
    with wave.open(str(destination), "wb") as output:
        output.setnchannels(channels)
        output.setsampwidth(2)
        output.setframerate(sample_rate)
        output.writeframes(pcm)


def validate_audio(entry: dict, path: Path) -> None:
    conversion = entry["conversion"]
    if read_wav_format_chunk_size(path) != 16:
        raise ValueError(
            f"Audio '{entry['cue']}' must use a standard 16-byte fmt chunk"
        )
    with wave.open(str(path), "rb") as audio:
        if audio.getcomptype() != "NONE":
            raise ValueError(f"Audio '{entry['cue']}' must be uncompressed PCM")
        if audio.getnchannels() != 1 or audio.getsampwidth() != 2:
            raise ValueError(f"Audio '{entry['cue']}' must be mono 16-bit PCM")
        if conversion == "mid-to-wav" and audio.getframerate() != SAMPLE_RATE:
            raise ValueError(
                f"Audio '{entry['cue']}' must be 16-bit PCM at {SAMPLE_RATE} Hz"
            )
        if audio.getnframes() <= 0:
            raise ValueError(f"Audio '{entry['cue']}' contains no sample frames")


def convert_audio(entry: dict, source: Path, destination: Path) -> None:
    conversion = entry["conversion"]
    if conversion not in ("copy", "mid-to-wav", "wav-to-pcm"):
        raise ValueError(f"Unsupported audio conversion '{conversion}' for '{entry['cue']}'")
    with staged_destination(destination) as temporary_path:
        if conversion == "copy":
            shutil.copyfile(source, temporary_path)
        elif conversion == "mid-to-wav":
            render_midi_to_wav(source, temporary_path)
        else:
            normalize_pcm_wav(source, temporary_path)
        validate_audio(entry, temporary_path)


def main() -> int:
    args = parse_args()
    source_root = resolve_repo_path(args.source)
    output_root = resolve_repo_path(args.output)
    manifest_path = resolve_repo_path(args.manifest)
    validate_boundaries(source_root, output_root, manifest_path)
    manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
    if manifest.get("version") != 1:
        raise ValueError(f"Unsupported asset manifest version {manifest.get('version')}")

    texture_jobs = []
    for entry in manifest["textures"]:
        conversion = entry["conversion"]
        if conversion == "generated-png":
            source = None
        elif conversion in ("copy", "ico-to-png", "image-to-png", "frx-jpeg", "frx-image-to-png"):
            source = resolve_legacy_source(source_root, entry["source"])
        else:
            raise ValueError(f"Unsupported texture conversion '{conversion}' for '{entry['key']}'")
        texture_jobs.append(
            (
                entry,
                source,
                resolve_destination(output_root, entry["file"]),
            )
        )
    audio_jobs = []
    for entry in manifest["audio"]:
        conversion = entry["conversion"]
        if conversion not in ("copy", "mid-to-wav", "wav-to-pcm"):
            raise ValueError(f"Unsupported audio conversion '{conversion}' for '{entry['cue']}'")
        audio_jobs.append(
            (
                entry,
                resolve_legacy_source(source_root, entry["source"]),
                resolve_destination(output_root, entry["file"]),
            )
        )

    output_root.mkdir(parents=True, exist_ok=True)
    for entry, source, destination in texture_jobs:
        convert_texture(entry, source, destination)
        print(f"texture {entry['key']} <- {entry['source']} ({entry['conversion']})")
    for entry, source, destination in audio_jobs:
        convert_audio(entry, source, destination)
        print(f"audio   {entry['cue']} <- {entry['source']} ({entry['conversion']})")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
