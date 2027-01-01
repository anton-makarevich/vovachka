# Asset recovery and provenance

The Act I, Act II and Act III runtime art and audio are recovered from the read-only
1998 VB6 tree in `references/Old/Vovachka` into the versioned `assets/` content
location. `references/` is only read when regenerating derived files; no source or
build step depends on it, and nothing under `references/` is modified or built.

## Location and manifest

| Path | Purpose |
| --- | --- |
| `assets/manifest.json` | Version 1 manifest: stable asset key or audio cue, runtime file, kind/dimensions, legacy source, legacy FRX copies, and conversion kind |
| `assets/Textures/` | Backgrounds, hero/policeman/dog frames, scene overlays, ending sprites, item icons, and verb/cursor icons |
| `assets/Audio/` | SFX WAV files and loopable music WAV files |
| `assets/README.md` | Short content-location and regeneration guide |
| `tools/assets/recover_legacy_assets.py` | Conversion-only script that rebuilds `assets/` from the manifest and legacy tree |

`src/Vovachka.Monogame/Vovachka.Monogame/Vovachka.Monogame.csproj` explicitly lists the
manifest-declared texture, audio, and manifest files and copies them into
`Content/Textures`, `Content/Audio`, and `Content/manifest.json` in the output of the
shared renderer and its referencing heads; undeclared files are not copied and are
rejected by validation. `VovachkaMonogameGame` resolves the content
root as `AppContext.BaseDirectory/Content`; `GameAssetProvider` resolves
`Textures/<key>.<ext>` and `Audio/<cue>.wav`. The optional Avalonia renderer can reuse
the same `assets/` tree later.

## Stable key mapping

Runtime file names match the stable keys in
`src/Vovachka.Game/Ids/Assets.cs` and the audio cues in
`src/Vovachka.Game/Ids/AudioCues.cs`. Texture files use `.jpg` for unchanged JPEG
sources and `.png` for icons converted from `.ico` and FRX-embedded ending images.

### Scene backgrounds

All scene backgrounds keep the original `550x400` source resolution (aspect `1.375`); they are not cropped, resized, or upscaled as source assets. The `1280x800` widescreen shell renders the logical `1100x800` scene 1:1 in the left scene viewport (with the toolbox in the `180x800` right rail), stretching/fitting the source art into logical scene units independently of its source pixel dimensions. Scene overlays and in-room pickup placements remain in logical scene-space units; `SceneViewportProjection.Fit` preserves aspect ratio if a scene canvas differs from the logical extent.

| Asset key | File | Legacy source | Embedded form copy |
| --- | --- | --- | --- |
| `scene.home.hall.background` | `Textures/scene.home.hall.background.jpg` | `GRAF/FORM1.JPG` | `FORM1.FRX:0000` |
| `scene.home.bedroom.background` | `Textures/scene.home.bedroom.background.jpg` | `GRAF/FORM2.JPG` | `FORM2.FRX:0000` |
| `scene.home.living.background` | `Textures/scene.home.living.background.jpg` | `GRAF/FORM3.JPG` | `FORM3.FRX:0000` |
| `scene.home.corridor.background` | `Textures/scene.home.corridor.background.jpg` | `GRAF/FORM4.JPG` | `FORM4.FRX:0000` |
| `scene.street.background` | `Textures/scene.street.background.jpg` | `GRAF/FORM5.JPG` | `FORM5.FRX:0000` |
| `scene.shop.exterior.background` | `Textures/scene.shop.exterior.background.jpg` | `GRAF/FORM6.JPG` | `FORM6.FRX:0000` |
| `scene.pharmacy.exterior.background` | `Textures/scene.pharmacy.exterior.background.jpg` | `GRAF/FORM7.JPG` | `FORM7.FRX:0000` |
| `scene.shop.interior.background` | `Textures/scene.shop.interior.background.jpg` | `GRAF/FORM8.JPG` | `FORM8.FRX:0000` |
| `scene.pharmacy.interior.background` | `Textures/scene.pharmacy.interior.background.jpg` | `GRAF/FORM9.JPG` | `FORM9.FRX:0000` |
| `scene.bus-stop.background` | `Textures/scene.bus-stop.background.jpg` | `GRAF/FORM10.JPG` | `FORM10.FRX:0000` |
| `scene.village.background` | `Textures/scene.village.background.jpg` | `GRAF/FORM11.JPG` | `FORM11.FRX:0000` |
| `scene.bekish.yard.background` | `Textures/scene.bekish.yard.background.jpg` | `GRAF/FORM12.JPG` | `FORM12.FRX:0000` |
| `scene.grandfather.yard.background` | `Textures/scene.grandfather.yard.background.jpg` | `GRAF/FORM13.JPG` | `FORM13.FRX:0000` |

Each embedded `FRX` background payload is byte-identical to the matching `GRAF/*.JPG`
source.

### Hero frames

The 21 `GRAF/VOV*.JPG` frames are recovered as `actor.hero.*` texture keys. The
direction order was verified against the legacy `Form*.frm` walk timers: `Timer2`
cycles `intro.Image1..5` while moving left and `intro.Image6..10` while moving right;
`Timer3` cycles `intro.Image11..15` while moving up and `intro.Image16..20` while
moving down; arrival uses `intro.Image21`. Those `intro.frx` image payloads map
byte-for-byte to `VOV1..VOV20.JPG`.

| Frames | Asset keys | Legacy files | Frame size |
| --- | --- | --- | --- |
| Idle | `actor.hero.idle` | `GRAF/VOV0.JPG` | `43x85` |
| Walk left | `actor.hero.walk.left.1` … `actor.hero.walk.left.5` | `GRAF/VOV1.JPG` … `GRAF/VOV5.JPG` | `42x85` |
| Walk right | `actor.hero.walk.right.1` … `actor.hero.walk.right.5` | `GRAF/VOV6.JPG` … `GRAF/VOV10.JPG` | `43x85` |
| Walk up | `actor.hero.walk.up.1` … `actor.hero.walk.up.5` | `GRAF/VOV11.JPG` … `GRAF/VOV15.JPG` | `43x85` |
| Walk down | `actor.hero.walk.down.1` … `actor.hero.walk.down.5` | `GRAF/VOV16.JPG` … `GRAF/VOV20.JPG` | `43x85` |

The original `VOV1..VOV5` JPEGs are one pixel narrower (`42x85`); they are preserved
as shipped without resampling. `intro.frx` embedded `VOV0.GIF` (`43x83`) as the idle
pose; the `GRAF/VOV0.JPG` (`43x85`) idle frame is recovered so the full `VOV0..VOV20`
JPEG frame set stays at the documented `85` pixel height. Source frame dimensions
remain provenance; the renderer stretches/fits the recovered frames into the logical
`86x170` hero frame in scene units.

### Item icons and in-room pickup sprites

The legacy `Sumk.frm` image grid and the `Form1..Form3` pickup controls use
form-embedded `FRX` payloads. Every payload below is byte-identical to the matching
`GRAF/*.ICO`. The converted PNG icons are pixel-identical to the source icons in RGBA.

| Asset key | Legacy icon | Verified legacy copies | Notes |
| --- | --- | --- | --- |
| `item.bag.icon` | `GRAF/SUMK.ICO` | `FORM1.FRX:BEFC` (wardrobe pickup), `OPT.FRX:0000` (inventory button) | Bag has no `Sumk.frx` grid entry; it is the hallway wardrobe pickup |
| `item.letter.icon` | `GRAF/LIST.ICO` | `SUMK.FRX:44D3` (`Image1`), `FORM1.FRX:EEDF` (hallway pickup) | Letter |
| `item.hammer.icon` | `GRAF/MOLAT.ICO` | `SUMK.FRX:41C9` (`Image2`), `FORM2.FRX:AA68` (bedroom pickup) | Hammer |
| `item.wallet.icon` | `GRAF/KASAL.ICO` | `SUMK.FRX:3EBF` (`Image3`), `FORM3.FRX:EF05` (living-room pickup) | Wallet |
| `item.key.icon` | `GRAF/KLUCH.ICO` | `SUMK.FRX:3BB5` (`Image4`), `FORM3.FRX:9249` (living-room door pickup) | `KLUCH.ICO` is the item/pickup key; `KLUC.ICO` matches `MAIN.FRX:0000` / `0614` (form/options art), not the inventory key |
| `item.pencil.icon` | `GRAF/ALOV.ICO` | `ВОВАЧКА_old.EXE` (byte-identical; old-build `Sumk.Image14` / `Form2.Image4`) | Sashka's pencil (`Сашкаў аловак`) optional side quest |
| `item.bread.icon` | `GRAF/HLEB.ICO` | `SUMK.FRX:38AB` (`Image5`), `FORM8.FRX:C69A` | Bread |
| `item.baton.icon` | `GRAF/BATON.ICO` | `SUMK.FRX:35A1` (`Image6`), `FORM8.FRX:C390` | Baton |
| `item.milk.icon` | `GRAF/MALAK.ICO` | `SUMK.FRX:3297` (`Image7`), `FORM8.FRX:BD7C` | Milk |
| `item.cola.icon` | `GRAF/COCA.ICO` | `SUMK.FRX:2F8D` (`Image8`), `FORM8.FRX:C086` | Cola |
| `item.sausage.icon` | `GRAF/KALB.ICO` | `SUMK.FRX:2C83` (`Image9`), `FORM8.FRX:7E21` | Sausage and its variants |
| `item.moonshine.icon` | `GRAF/SAMAG.ICO` | `SUMK.FRX:2979` (`Image10`) | Moonshine |
| `item.vitamins.icon` | `GRAF/VITAM.ICO` | `SUMK.FRX:266F` (`Image11`), `FORM9.FRX:10185` | Vitamins |
| `item.aspirin.icon` | `GRAF/ASPER.ICO` | `SUMK.FRX:2365` (`Image12`), `FORM9.FRX:FE7B` | Aspirin |
| `item.sleeping-pills.icon` | `GRAF/SON.ICO` | `SUMK.FRX:205B` (`Image13`), `FORM9.FRX:71E7` | Sleeping pills |
| `item.stick-nails.icon` | `GRAF/PALK1.ICO` | `SUMK.FRX:0614` (`Image16`) | Stick with nails; `PALKA.JPG` is the wide in-room pickup sprite |

The same icon files serve as the item icons and the in-scene pickup sprites because
the legacy form `FRX` payloads match the `GRAF` files byte-for-byte.

### Dog frames

The eight Act III dog animation frames are recovered from `GRAF/SUKA*.JPG` and match the embedded `INTRO.FRX`/`FORM11.FRX`/`FORM12.FRX` payloads byte-for-byte. Source dimensions stay `33x53` for idle/approach frames and `109x46` for horizontal run frames; the renderer maps them to logical `66x106` and `218x92` frames.

| Asset keys | Legacy files | Legacy frame roles |
| --- | --- | --- |
| `actor.dog.idle`, `actor.dog.bark` | `GRAF/SUKA.JPG`, `GRAF/SUKAB.JPG` | Idle and bark (Form12 default and intro frame swaps) |
| `actor.dog.approach.1` … `actor.dog.approach.3` | `GRAF/SUKA1.JPG` … `GRAF/SUKA3.JPG` | Vertical approach cycle (`intro.Image28`, `Image30`, `Image29`) |
| `actor.dog.run.1` … `actor.dog.run.3` | `GRAF/SUKA4.JPG` … `GRAF/SUKA6.JPG` | Horizontal chase cycle (`intro.Image31` … `Image33`; `SUKA5.JPG` is also `FORM11.FRX:BE0A` `Form11.Image4`) |

### Verb and cursor icons

| Asset key | Legacy icon | Verified legacy copies | Notes |
| --- | --- | --- | --- |
| `verb.walk.cursor` | `GRAF/NAGA.ICO` | `MAIN.FRX:0F32` (`Main.Command1` / `Naga`) | Walk |
| `verb.use.cursor` | `GRAF/RUKA.ICO` | `MAIN.FRX:0C28` (`Main.Command2` / `ruka`), `SUMK.FRX:0000` (`Sumk.Command3`) | Use/item action |
| `verb.look.cursor` | `GRAF/VOKA.ICO` | `MAIN.FRX:091E` (`Main.Command3` / `Voka`), `SUMK.FRX:030A` (`Sumk.Command2`) | Look |
| `cursor.pipe` | `GRAF/PIPE.ICO` | `FORM4.FRX:906E` (`FORM4.Label8` `MouseIcon`) | Hover cursor on the open toilet seat |

### UI action icons

The Menu and Save toolbar actions have original `32x32` pixel-art icons authored for the
rebuild (`source: "authored"`, `conversion: "generated-png"`) and rendered deterministically
by `tools/assets/recover_legacy_assets.py`. They keep the legacy black-outline palette and
transparent padding so they match the recovered item and verb icons without introducing
third-party licensing.

| Asset key | File | Kind | Notes |
| --- | --- | --- | --- |
| `ui.menu.icon` | `Textures/ui.menu.icon.png` | `ui-icon` | Three horizontal menu bars |
| `ui.save.icon` | `Textures/ui.save.icon.png` | `ui-icon` | Floppy disk save action |

The recovered verb cursors, the pipe hotspot cursor, and item icons keep their original `32x32`
pixels and transparent padding. Their opaque artwork bounds and pointer hotspots live in
`Vovachka.UI.Binding.CursorLayout` / `CursorAssetLayout`: one entry for each recovered cursor
key (the three verb cursors, the pipe hotspot cursor, and all recovered item icons). Each
opaque bounds entry is the alpha bounding box of the recovered PNG, and the hotspot is the
center of that opaque region in source `32x32` pixel coordinates, so the pointer lands on a
visible pixel instead of the transparent top-left corner. The renderer scales the logical
`64x64` cursor footprint by scene and shell scale and offsets the draw rectangle by the scaled
hotspot, keeping the artwork under the actual pointer across resizing and letterboxed windows.
The architecture asset tests verify that the registered opaque bounds match every recovered
PNG's alpha bounds and that each hotspot pixel is opaque.

### Scene overlays

| Asset key | File | Legacy source | Embedded form copy | Size |
| --- | --- | --- | --- | --- |
| `scene.home.hall.wardrobe-open` | `Textures/scene.home.hall.wardrobe-open.jpg` | `GRAF/SHAFA.JPG` | `FORM1.FRX:6E79` (`Form1.Picture1`) | `294x149` |
| `scene.home.bedroom.lamp-on` | `Textures/scene.home.bedroom.lamp-on.jpg` | `GRAF/LAMP.JPG` | `FORM2.FRX:92C1` (`Form2.Image2`) | `42x49` |
| `scene.home.living.door-open` | `Textures/scene.home.living.door-open.jpg` | `GRAF/PORT.JPG` | `FORM3.FRX:6BF8` (`Form3.Picture1`) | `158x232` |
| `scene.home.corridor.toilet-open` | `Textures/scene.home.corridor.toilet-open.jpg` | `GRAF/TUAL.JPG` | `FORM4.FRX:9378` (`FORM4.Image1`) | `127x234` |
| `scene.street.window-left-broken` | `Textures/scene.street.window-left-broken.jpg` | `GRAF/RAZAK2.JPG` | `FORM5.FRX:1255A` (`Form5.Image1`) | `83x104` |
| `scene.street.window-middle-broken` | `Textures/scene.street.window-middle-broken.jpg` | `GRAF/RAZAK1.JPG` | `FORM5.FRX:1009A` (`Form5.Image2`) | `83x104` |
| `scene.street.window-right-broken` | `Textures/scene.street.window-right-broken.jpg` | `GRAF/RAZAK2.JPG` | `FORM5.FRX:DC42` (`Form5.Image4`) | `83x104` |
| `scene.shop.exterior.window-broken` | `Textures/scene.shop.exterior.window-broken.jpg` | `GRAF/RAZAK2.JPG` | `FORM6.FRX:1122E` (`Form6.Image1`) | `83x104` |
| `scene.shop.exterior.shop-window-broken` | `Textures/scene.shop.exterior.shop-window-broken.jpg` | `GRAF/VITR.JPG` | `FORM6.FRX:DF95` (`Form6.Image2`) | `254x157` |
| `scene.pharmacy.exterior.window-broken` | `Textures/scene.pharmacy.exterior.window-broken.jpg` | `GRAF/VITR2.JPG` | `FORM7.FRX:DD9A` (`Form7.Image1`) | `254x158` |
| `scene.shop.interior.window-broken` | `Textures/scene.shop.interior.window-broken.jpg` | `FORM8.FRX:A02B` (`frx-jpeg` extraction) | `FORM8.FRX:A02B` (`Form8.Image7`) | `44x130` |
| `scene.pharmacy.interior.window-broken` | `Textures/scene.pharmacy.interior.window-broken.jpg` | `GRAF/VITR4.JPG` | `FORM9.FRX:B538` (`Form9.Image4`) | `44x130` |
| `scene.pharmacy.interior.cabinet-broken` | `Textures/scene.pharmacy.interior.cabinet-broken.jpg` | `GRAF/APT.JPG` | `FORM9.FRX:74F1` (`Form9.Image6`) | `73x107` |
| `scene.bus-stop.bus` | `Textures/scene.bus-stop.bus.jpg` | `GRAF/AUTO.JPG` | `FORM10.FRX:E05D` (`Form10.Image1`) | `495x231` |
| `scene.bus-stop.fence-drawing` | `Textures/scene.bus-stop.fence-drawing.png` | `GRAF/NADPIS.GIF` (`image-to-png`) | optional pencil drawing on both sides of the bus-stop fence | `87x133` |
| `scene.village.stick` | `Textures/scene.village.stick.jpg` | `GRAF/PALKA.JPG` | `FORM11.FRX:1145F` (`Form11.Image2`), `SUMK.FRX:091E` (`Sumk.Image15`) | `97x11` |
| `scene.bekish.yard.smoke.1` | `Textures/scene.bekish.yard.smoke.1.jpg` | `GRAF/DYM1.JPG` | `FORM12.FRX:2828B` (`Form12.Image4`), `FORM12.FRX:2BE14` (`Form12.Image1`) | `44x38` |
| `scene.bekish.yard.smoke.2` | `Textures/scene.bekish.yard.smoke.2.jpg` | `GRAF/DYM2.JPG` | `FORM12.FRX:265B8` (`Form12.Image5`) | `44x38` |
| `scene.bekish.yard.smoke.3` | `Textures/scene.bekish.yard.smoke.3.jpg` | `GRAF/DYM3.JPG` | `FORM12.FRX:24880` (`Form12.Image6`) | `44x38` |
| `scene.grandfather.yard.grandfather` | `Textures/scene.grandfather.yard.grandfather.png` | `FORM13.FRX:2FEF8` (`frx-image-to-png` extraction) | `FORM13.FRX:2FEF8` (`Form13.Image1`) | `150x150` |
| `scene.grandfather.yard.grandmother` | `Textures/scene.grandfather.yard.grandmother.png` | `FORM13.FRX:28612` (`frx-image-to-png` extraction) | `FORM13.FRX:28612` (`Form13.Image2`) | `110x110` |

The logical scene-space placements of these overlays and of the in-room pickup sprites are mapped from the same legacy form controls and rendered at runtime as scene sprites through `SceneDefinition.Sprites`, with presentation-projected visibility tied to scene flags and hotspot visibility. Logical scene units use 2 units per recovered source pixel and are clamped to the `1100x800` logical extent; source overlay assets keep their original pixel dimensions (`294x149`, `42x49`, `158x232`, `127x234`) and are stretched/fitted into the logical rectangles. `Form1.Picture1` maps to logical `(384, 208, 594, 306)` at the hallway wardrobe, `Form2.Image2` to `(62, 188, 84, 98)` at the bedroom lamp, `Form3.Picture1` to `(746, 44, 316, 464)` at the living-room door, and `FORM4.Image1` to `(115, 141, 254, 468)` for the open corridor toilet. The in-room sprites use the converted pickup control rectangles: bag `Form1.Picture1.Image1` `(656, 448, 64, 64)`, letter `Form1.Image2` `(672, 576, 64, 64)`, pencil `(old-build Form2.Image4)` `(96, 496, 64, 64)`, hammer `Form2.Image1` `(320, 496, 64, 64)`, wallet `Form3.Image2` `(400, 592, 64, 64)` and key `Form3.Picture1.Image1` `(970, 444, 64, 64)`. They reuse the `item.*.icon` keys, so no additional texture keys are needed for the Act I pickups. The optional fence drawing overlays use `GRAF/NADPIS.GIF` at logical `(123, 278, 140, 214)` on the left fence section (`Form10.Image4`) and `(811, 278, 140, 214)` on the right clean bus-stop fence panel (`Form10.Image2`), reduced to about 80% of the original recovered placement so they stay inside the fence. The hotspot/spawn/approach table lives in [`docs/architecture/vovachka-game-content-model.md`](../architecture/vovachka-game-content-model.md#scene-geometry-and-legacy-coordinate-mapping).

### Audio

| Audio cue | File | Legacy source | Conversion | Loopable |
| --- | --- | --- | --- | --- |
| `sfx.door` | `Audio/sfx.door.wav` | `GUKI/DVER.WAV` | WAV to PCM (mono 16-bit PCM, 22050 Hz) | No |
| `sfx.item` | `Audio/sfx.item.wav` | `GUKI/ITEM.WAV` | WAV to PCM (mono 16-bit PCM, 22050 Hz) | No |
| `sfx.bol` | `Audio/sfx.bol.wav` | `GUKI/BOL.WAV` | Copy (mono 16-bit PCM, 11025 Hz) | No |
| `sfx.tual` | `Audio/sfx.tual.wav` | `GUKI/TUAL.WAV` | Copy (mono 16-bit PCM, 22050 Hz) | No |
| `sfx.krok` | `Audio/sfx.krok.wav` | `GUKI/KROK.WAV` | WAV to PCM (mono 16-bit PCM, 22050 Hz) | No |
| `music.hall` | `Audio/music.hall.wav` | `MUSIC/1.MID` | MIDI to WAV (mono 16-bit PCM, 11025 Hz) | Yes |
| `music.street` | `Audio/music.street.wav` | `MUSIC/2.MID` | MIDI to WAV (mono 16-bit PCM, 11025 Hz) | Yes |
| `music.failure` | `Audio/music.failure.wav` | `MUSIC/5.MID` | MIDI to WAV (mono 16-bit PCM, 11025 Hz) | Yes |
| `sfx.glass` | `Audio/sfx.glass.wav` | `GUKI/AKNO.WAV` | Copy (mono 16-bit PCM, 22050 Hz) | No |
| `sfx.policeman` | `Audio/sfx.policeman.wav` | `GUKI/MENT.WAV` | WAV to PCM (mono 16-bit PCM, 22050 Hz) | No |
| `sfx.policeman-step` | `Audio/sfx.policeman-step.wav` | `GUKI/MKROK.WAV` | Copy (mono 16-bit PCM, 22050 Hz) | No |
| `sfx.alarm` | `Audio/sfx.alarm.wav` | `GUKI/ALARM.WAV` | Copy (mono 16-bit PCM, 22050 Hz) | No |
| `sfx.bus-engine` | `Audio/sfx.bus-engine.wav` | `GUKI/AEDE.WAV` | Copy (mono 16-bit PCM, 32000 Hz) | No |
| `sfx.bus-stop` | `Audio/sfx.bus-stop.wav` | `GUKI/ASTOP.WAV` | Copy (mono 16-bit PCM, 22050 Hz) | No |
| `music.village` | `Audio/music.village.wav` | `MUSIC/3.MID` | MIDI to WAV (mono 16-bit PCM, 11025 Hz) | Yes |
| `sfx.dog` | `Audio/sfx.dog.wav` | `GUKI/SUKA.WAV` | WAV to PCM (mono 16-bit PCM, 11025 Hz) | No |
| `sfx.dog-run` | `Audio/sfx.dog-run.wav` | `GUKI/SUKAA.WAV` | WAV to PCM (mono 16-bit PCM, 11025 Hz) | No |
| `sfx.dog-growl` | `Audio/sfx.dog-growl.wav` | `GUKI/SUKAR.WAV` | WAV to PCM (mono 16-bit PCM, 11025 Hz) | No |
| `sfx.dog-hit` | `Audio/sfx.dog-hit.wav` | `GUKI/SUKAZ.WAV` | WAV to PCM (mono 16-bit PCM, 11025 Hz) | No |

`KROK.WAV` is recovered and listed as `sfx.krok` for the walking footstep cue; `AudioCues.Step` maps to it and the presentation layer raises the step cue while the hero is walking. `MusicFailure` (`music.failure`) plays for failure endings before the game-over message resolves. `DVER.WAV`, `ITEM.WAV`, `KROK.WAV`, and the four `SUKA*.WAV` dog cues had legacy 8-bit PCM `fmt (18)` chunks with `fact` chunks that MonoGame's `SoundEffect.FromStream` cannot decode, so recovery normalizes them to standard 16-bit PCM.

## Runtime consumption

The MonoGame host consumes the recovered content without any placeholder fallback:

- `GameAssetProvider` resolves any recovered or authored key (`scene.*`, `actor.*`, `item.*`,
  `verb.*`, `cursor.*`, `ui.*`) from `Content/Textures/<key>.jpg` or `.png`; missing or
  undecodable content files throw instead of generating stand-in graphics. `PlaceholderTextureFactory` has been retired.
- `HostAudioService` resolves `Audio/<cue>.wav` for every `AudioCues` value (SFX and looped
  music), ignoring missing cues and audio-device/OpenAL failures without interrupting play.
- `Vovachka.Game` declares scene overlay/pickup sprites (`SceneDefinition.Sprites`),
  chapter/Act ambience cues (`ChapterDefinition.AmbienceCue`, with optional
  `SceneDefinition.AmbienceCue` overrides) using stable asset/cue ids.
- `Vovachka.Presentation` projects visible sprites in logical `1100x800` scene units,
  semantic hero animation frames (`actor.hero.idle`, `actor.hero.walk.{direction}` with
  five frame keys), chapter/scene ambience changes, and the walking footstep cue (`sfx.krok`)
  into renderer-neutral state and host cues. `Vovachka.UI` renders generic backgrounds,
  sprites, logical `86x170` hero frame playback through `HeroSpriteLayout`, transparent
  hotspot regions, and item/verb icons without game-specific rendering logic; recovered
  source art keeps its original pixel dimensions and is stretched/fitted into logical
  scene units.
- The MonoGame host draws the active cursor texture from the `ToolbarViewModel.CursorKey`
  projection, overridden by a hovered hotspot cursor key (`cursor.pipe` on the open toilet seat),
  using the shared `CursorLayout` opaque bounds and hotspot: the hotspot is scaled with the logical
  `64x64` footprint and scene/shell scale, offsetting the draw rectangle so the artwork aligns with
  the actual mouse pointer across shell letterboxing and non-`16:10` windows (while cursor transform
  mapping keeps click coordinates aligned). When an overlay/menu is open, or the pointer is outside
  the scene viewport, no custom cursor key is projected so the standard system arrow is shown.

## Conversion commands and tool versions

The derived files are committed; the runtime build never invokes the conversion tools
and never reads `references/`. Regeneration was performed in the repository root with:

```bash
python --version
# Python 3.12.10
python -c "import PIL; print(PIL.__version__)"
# 13.0.0
python tools/assets/recover_legacy_assets.py --source references/Old/Vovachka --output assets
```

The script reads `assets/manifest.json` and writes each entry deterministically. It
rejects source, output, and manifest paths that escape their intended roots or overlap
the read-only `references/` tree, and each asset is written to a sibling temporary
file, validated, and atomically replaced so a failed conversion leaves no partial or
invalid destination.

- **ICO to PNG**: Pillow 13.0.0 opens the source icon, converts it to RGBA, writes a
  temporary PNG, then the icon is validated and replaced into place. The 32x32 icon
  pixels are preserved exactly (the converted RGBA images compare equal to the source
  icon pixels); transparency is preserved.
- **Image to PNG**: Pillow opens the legacy GIF (`GRAF/NADPIS.GIF`), converts it to
  RGBA, writes a temporary PNG, then validates dimensions and replaces it into place;
  the GIF transparency index is preserved as alpha.
- **MIDI to WAV**: the script's built-in deterministic synthesizer reads Standard MIDI
  File format 0/1 tracks, tempo maps, program changes, note on/off events, velocities,
  and each track's End-of-Track tick. Loop duration uses the End-of-Track time (so the
  original final rest is preserved: `music.street.wav` ends at tick 75360 rather than
  the last note-off at 73612). It renders mono 16-bit PCM WAV at 11025 Hz
  (`music.hall.wav` is ~527.9 s, `music.street.wav` is ~67.5 s,
  `music.failure.wav` is ~33.5 s). It intentionally
  ignores controller changes and pitch bend, and approximates the General MIDI
  instruments with simple deterministic waveforms; note timing, melody, tempo changes,
  and channel/percussion roles are preserved from the original MIDI. No external
  soundfont or audio tool is required. `HostAudioService` loops music through
  `SoundEffectInstance.IsLooped`, so the WAV files are loopable and use a PCM format
  accepted by `SoundEffect.FromStream`.
- **WAV to PCM**: the stdlib `wave` reader decodes legacy 8-bit or 16-bit mono PCM and
  writes standard 16-bit PCM with a 16-byte `fmt ` chunk and no `fact` chunk, so MonoGame
  can decode the legacy Act I sound effects.
- **Copy**: JPEG and standard 16-bit WAV sources whose format MonoGame consumes directly
  are copied byte-for-byte. Backgrounds, hero/policeman frames, overlays, and direct SFX copies were
  verified byte-identical to their legacy sources.
- **FRX JPEG extraction**: the unique shop-interior broken-window payload from `FORM8.FRX:A02B`
  is extracted from its VB6 FRX chunk header and written as a `.jpg` (`frx-jpeg`).
- **FRX image to PNG**: the two GIF-encoded grandfather/grandmother payloads in
  `FORM13.FRX` (`2FEF8`, `28612`) are extracted from their VB6 FRX chunks through Pillow
  and written as RGBA `.png` sprites (`frx-image-to-png`).

## Validation

`tests/Vovachka.Architecture.Tests/AssetContentTests.cs` validates the repository
content and build copy (the architecture test project is the repository's scoped
exception for tests that read repository files):

- the manifest version/provenance and uniqueness of keys/cues;
- every public `Assets` key resolves to a manifest entry and existing file, and the
  manifest contains no unexpected texture keys;
- every public `AudioCues` cue resolves to a manifest entry and existing file;
- `assets/Textures` and `assets/Audio` contain exactly the manifest-declared files
  (no undeclared or conflicting-extension files) and no path traversal;
- every texture file exists, is inside `assets/`, and has the declared dimensions;
- scene backgrounds are `550x400` with aspect `550/400` and are not upscaled;
- hero frames cover idle plus four five-frame walk cycles (`VOV0..VOV20`);
- item icons, verb cursors and hotspot cursors are converted `32x32` PNGs, their `CursorLayout` opaque bounds
  match the PNG alpha bounds with opaque hotspot pixels, all Act I/II/III scene overlays resolve, policeman frames cover five `70x174` frames, and dog frames cover idle/bark, three `33x53` approach frames and three `109x46` run frames;
- every audio file is structurally valid 16-bit mono PCM WAV with a standard 16-byte
  `fmt ` chunk, validated chunk boundaries, non-empty aligned data, and loopable
  `11025` Hz PCM music; negative tests cover truncated/negative/zero or missing chunks,
  non-PCM tags, extended `fmt ` chunks, 8-bit PCM, and misaligned PCM data;
- the shared renderer output contains exactly the declared files under `Content/`,
  byte-identical to `assets/`, and each output texture/audio copy is independently
  validated (dimensions/format and WAV structure, not just byte equality).

`mise run test` runs these tests; the architecture workflow also triggers when
`assets/**` changes.

## Not yet recovered

All runtime art and audio needed by the three-act slice is recovered.
Remaining legacy material stays under `references/Old/Vovachka` for later recovery:

- **Backgrounds and scene art**: `ZAGR.JPG`, `EMBLEM1.JPG`, and intro/menu/title art.
- **Icons and items**: `EXIT.ICO`, `GAD.ICO`, `KLUC.ICO`, and other unused icons.
- **Audio**: `BOL1.WAV` and the unused music track `4.MID`.
- **`references/MG`**: checked only for naming/sprite conventions; no files were copied
  and it is not part of the build or runtime.
