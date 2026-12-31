# MonoGame WebGL2 runtime: content, fonts, and startup payload

This document covers how the MonoGame WebGL2 head (`Vovachka.Monogame.Web`) shares runtime content with the desktop head, how Gum/KernSmith fonts work in the browser Release build, and the measured startup payload decision.

## Shared runtime content packaging

`assets/` is the runtime content source of truth: `assets/manifest.json` lists every texture and audio file, and `tests/Vovachka.Architecture.Tests/AssetContentTests.cs` validates the manifest against the files on disk. The MonoGame build consumes that list from a single shared declaration:

- `src/Vovachka.Monogame/Vovachka.Monogame/Vovachka.Monogame.Content.props` declares every manifest-declared runtime file (textures, audio, and `manifest.json`) once as `VovachkaRuntimeContent` items with explicit `Include` and `ContentPath` metadata. Paths use forward slashes so the same props work on Windows and Linux CI.
- The shared `Vovachka.Monogame` renderer imports the props and turns those items into `Content` linked under `Content/<ContentPath>` with `CopyToOutputDirectory=PreserveNewest` and `CopyToPublishDirectory=PreserveNewest`. Desktop and mobile heads get the complete `Content/` directory in their build/publish output as before.
- `Vovachka.Monogame.Web` imports the same props and adds the same items as `Content` with `Link="wwwroot/Content/%(ContentPath)"`. Its `StageMonoGameWebContent` target copies those manifest-declared files into the gitignored `src/Vovachka.Monogame/Vovachka.Monogame.Web/wwwroot/Content/` before static web assets resolve, because the .NET WebAssembly development server serves project static web assets from the project `wwwroot`. .NET static web assets fingerprint and publish the items under `publish/wwwroot/Content/`, and generate `_monogame/content-manifest.txt` from the same `Content/` prefix (`MonoGameBrowserContentRoot=Content`, matching `Content.RootDirectory`). Because the `Content` items come from the shared list rather than a `wwwroot/Content/**` glob, removed, renamed, or stray files left in the staging directory are not published.
- The shared renderer's `CopyToPublishDirectory` metadata would otherwise propagate a duplicate top-level `publish/Content/` directory into the web publish output. The web head's `RemoveDuplicateMonoGameWebContentFromPublish` target removes those `ResolvedFileToPublish` entries; web content ships only under `publish/wwwroot/Content/`.
- `tests/Vovachka.Architecture.Tests/ContentPropsTests.cs` enforces that the props declaration matches the `assets/manifest.json` entries exactly (including case, forward-slash paths, and file existence), and that both the shared renderer and web head consume the shared list without duplicating it. Adding a manifest-declared asset to `Vovachka.Monogame.Content.props` therefore feeds both desktop and web builds, and forgetting to update the props fails the architecture tests.

The browser host stages every path in `_monogame/content-manifest.txt` into the Emscripten virtual filesystem before managed startup (bounded to six concurrent fetches). `GameAssetProvider` and `HostAudioService` then open `Content/Textures/...` and `Content/Audio/...` with the exact manifest casing; the headless Chrome smoke checks requested URLs against the manifest with a case-sensitive static server.

## Browser Gum and font rasterization

The Gum UI is code-only: there is no `.gumx`/`.gumj` project. `VovachkaMonogameGame.LoadContent` in the shared renderer is the single Gum initialization site:

- It enables the Cyrillic range (`1024-1279`) before `GumService.Default.Initialize(this, DefaultVisualsVersion.V3)` and calls `UseKernSmith`.
- Desktop keeps the default native/FreeType backend (`UseKernSmith()` with no backend override), so desktop rendering is unchanged.
- Browser uses the pure C# `StbTrueType` backend via `UseKernSmith(RasterizerBackend.StbTrueType)` because FreeType is native code and cannot run in WebAssembly. The bundled Liberation Sans font (embedded resource `KernSmith.Gum.Fonts.LiberationSans-Regular.ttf` in `KernSmith.GumCommon`) is registered under the `Arial` and `Liberation Sans` families before KernSmith creates fonts. `ReplaceEmbeddedDefaultFonts` then replaces Gum's embedded Latin-1 default font entries with Cyrillic-capable KernSmith rasterizations at the default UI size.
- `KernSmith.GumCommon`/`KernSmith.MonoGameGum` support this browser-wasm path: they select `StbTrueType` on browser-wasm and force its static constructor so the reflection-based backend discovery survives trimming/AOT, and fall back to the bundled Liberation Sans for Arial/Liberation Sans when no system font is available. No additional trim descriptors were required: `Vovachka.Monogame.Web/ILLink.Descriptors.xml` continues to preserve only the activatable Gum screens, DI view models, and browser input fields.
- This path is validated in the published **Release** build (`RunAOTCompilation=true`, trimmed): headless Chrome renders the Belarusian main menu, grandfather-letter document, pause menu, save/load overlay, and gameplay labels correctly with no console errors or failed requests.

If a Gum `.gumx`/`.gumj` project is added later, per Gum's web publishing guidance Release web builds should pack it with `gumcli pack` into a `.gumpkg` and pass that package to `GumUI.Initialize`, rather than shipping raw Gum project files in `wwwroot`.

## Startup payload and asset-pack decision

Measured from a Release publish on 2026-12-31 (Windows x64, .NET SDK 11.0.101, `dotnet publish src/Vovachka.Monogame/Vovachka.Monogame.Web/Vovachka.Monogame.Web.csproj -c Release -o publish`):

| Publish output | Files | Bytes |
| --- | ---: | ---: |
| `publish/wwwroot` originals (no `.br`/`.gz` sidecars) | 169 | 67,585,001 |
| `publish/wwwroot` total (including static web asset `.br`/`.gz` sidecars) | 365 | 111,197,298 |
| `publish/wwwroot/Content` originals (manifest + 51 JPG + 20 PNG + 14 WAV) | 86 | 15,142,880 |
| `publish/wwwroot/Content` total (originals + 30 `.br`/`.gz` sidecars) | 116 | 31,041,256 |
| `publish/wwwroot/_framework` | 216 | 79,993,116 |
| `publish/wwwroot/_monogame` | 27 | 135,908 |

The largest Content items are the 14 WAV tracks/cues (14,421,202 bytes original); images are 693,549 bytes and `manifest.json` is 28,129 bytes. Served with Brotli sidecars, the whole site is about 15.75 MB and Content is about 4.51 MB (images are already compressed and stay raw); a static host without sidecar encoding transfers the 67.6 MB of originals. `publish/` has no duplicate `Content/` directory; the only generated source-tree output is the gitignored `wwwroot/Content/` staging copy used by the development server.

Startup time was measured in headless Chrome (SwiftShader) against a local static server with three fresh contexts, timing from navigation start to `onFirstFrame` removing the loading overlay: 893 ms, 900 ms, and 1110 ms (median 900 ms). Content staging took 78-91 ms (console timestamps from "Fetching assets..." through "Startup content staged."), with 167 HTTP requests and 65,327,001 uncompressed bytes transferred per cold page load. Most of the startup cost is the .NET/MonoGame/Gum WebAssembly payload (36,460,272 bytes raw for `dotnet.native.wasm`, 7,390,469 bytes Brotli).

**Decision: keep all current manifest content in the startup manifest; do not introduce MonoGame asset packs yet.** Content is only 15.1 MB raw / 4.5 MB with Brotli sidecars, staging adds under 0.1 s locally, and the current Act I/II slice uses its audio immediately (music starts on entering the game) alongside scene textures and cursors. Asset packs would save at most the Content transfer while requiring asynchronous staging before gameplay or audio, a mapping from assets to packs, and new loading/error UX. Revisit packs when Act III or future content materially grows the payload or when a startup budget requires it.

If asset packs are introduced later: mark the relevant shared items as `MonoGameAsset` with `AssetPack="<name>"` (not `base`) so MonoGame's manifest generation excludes them from `_monogame/content-manifest.txt` and writes `_monogame/asset-packs/<name>.txt`; in the shared renderer's browser adapter, await `WebInterop.StageAssetPackAsync("<name>")` before loading or playing that pack's content, surface staging failures to the user, and keep desktop content loading unchanged.
