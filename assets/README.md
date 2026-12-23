# Vovachka runtime assets

Versioned runtime content for the Act I and street-start slice, recovered from the
read-only legacy tree under `references/Old/Vovachka`.

- `manifest.json` (version 1) is the authoritative mapping from stable asset keys and
  audio cues to runtime files, dimensions, legacy sources, legacy FRX copies, and
  conversion kinds.
- `Textures/` contains the recovered backgrounds, hero frames, overlays, item icons,
  and verb/cursor icons. Original JPEGs are copied as-is; `.ico` icons are converted
  to RGBA `.png`.
- `Audio/` contains the recovered WAV sound effects (copied as-is) and loopable WAV
  music rendered from the legacy MIDI tracks.

The shared MonoGame renderer project
(`src/Vovachka.Monogame/Vovachka.Monogame/Vovachka.Monogame.csproj`) explicitly copies the
manifest-declared files to `Content/` in its build output. Runtime and build code never
read `references/`.

Regenerate the derived files with:

```bash
python tools/assets/recover_legacy_assets.py --source references/Old/Vovachka --output assets
```

Conversion uses Python 3.12 and Pillow 13.0.0 and is only needed when regenerating;
the derived files are committed. See
[docs/development/assets.md](../docs/development/assets.md) for the full key mapping,
conversion provenance, validation tests, and the list of legacy content not yet
recovered.
