# Vovachka runtime assets

The Act I, Act II and Act III runtime content is recovered from the read-only legacy tree
under `references/Old/Vovachka` and consumed by the MonoGame host at runtime.

- `manifest.json` (version 1) is the authoritative mapping from stable asset keys and
  audio cues to runtime files, dimensions, legacy sources, legacy FRX copies, and
  conversion kinds.
- `Textures/` contains the recovered backgrounds, hero, policeman and dog frames, overlays,
  ending sprites, item icons, verb/cursor icons, and original UI action icons (Menu/Save).
  Original JPEGs are copied as-is; `.ico` icons, the legacy `NADPIS.GIF` fence drawing, and
  FRX-embedded ending images are converted to RGBA `.png`; authored UI icons are generated
  as RGBA `.png` by the recovery script.
- `Audio/` contains the recovered WAV sound effects (copied when already standard
  16-bit PCM, otherwise normalized by the recovery script) and loopable WAV music
  rendered from the legacy MIDI tracks.

The shared MonoGame renderer project
(`src/Vovachka.Monogame/Vovachka.Monogame/Vovachka.Monogame.csproj`) explicitly copies the
manifest-declared files to `Content/` in its build output and consumes them at runtime
through `GameAssetProvider` (fail-fast on missing or corrupt recovered textures) and
`HostAudioService` (SFX plus looped music with graceful audio-device failure handling).
Recovered source art keeps its original resolution; the renderer stretches/fits it into
the logical `1100x800` scene space independently of source image pixel dimensions.
Runtime and build code never read `references/`.

Regenerate the derived files with:

```bash
python tools/assets/recover_legacy_assets.py --source references/Old/Vovachka --output assets
```

Conversion uses Python 3.12 and Pillow 13.0.0 and is only needed when regenerating;
the derived files are committed. See
[docs/development/assets.md](../docs/development/assets.md) for the full key mapping,
conversion provenance, validation tests, and the list of legacy content not yet
recovered.
