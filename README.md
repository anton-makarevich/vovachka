# Vovachka (Вовачка)

A ground-up rebuild of my first game — a story-driven point-and-click adventure written in Visual Basic 6 in 1998 — on a modern, reusable architecture.

The original game and the 2015 XNA/MonoGame rewrite attempt are preserved under [`references/`](references/). They are reference material only: the rebuild does not share code with them.

## Goals

- Rebuild Vovachka as a modern cross-platform game on **.NET 11**.
- Use **MonoGame** as the primary game runtime.
- Build the UI with **Gum** (`https://github.com/vchelaru/Gum`), MonoGame backend first.
- Extract a reusable **point-and-click engine** so other games can use the same foundation.
- Keep dependencies strictly one-directional and testable.

## Why a rewrite

The 1998 version is a VB6 project written before I knew anything about software architecture. It works, but its forms, globals, and hard-coded quest logic are not a sensible base for a modern game.

The 2015 version was an early XNA/MonoGame experiment. It is useful mainly as a source of recovered content and as a record of how the game was meant to play; its architecture is not a model for the rebuild.

This repository starts clean: no compatibility constraints and no legacy project files in the build. The old work stays available for behaviour, art, audio, text, and data recovery.

## Target architecture

Five layers. Source-code dependencies point downward and never back up.

```text
L5  Platform heads (hosts)        MonoGame (primary), Avalonia (optional), Uno (research)
          |
          v
L4  UI                           Gum screens, components, styles, bindings
          |
          v
L3  Presentation                 ViewModels, commands, UI state (Sanet.MVVM)
          |
          v
L2  Vovachka game                Story, scenes, puzzles, content, game-specific rules
          |
          v
L1  Point-and-click engine       Reusable engine primitives (no Vovachka knowledge)
```

| Layer | Working project(s) | Responsibility | May reference |
| --- | --- | --- | --- |
| 5. Platform heads (hosts) | `Vovachka.Monogame` (`.Desktop`, `.Android`, `.iOS`, `.Web`) and `Vovachka.Avalonia` (`.Desktop`, `.Android`, `.iOS`, `.Browser`) | Bootstrap, platform services, input/audio, Gum renderer, `IGumNavigationHost` adapter, DI composition root | L4 and below |
| 4. UI | `Vovachka.UI` | Gum layouts/screens (`Sanet.MVVM.Views.Gum` `BaseView<TViewModel>` views with explicit lifecycle) and bindings to view models | L3 |
| 3. Presentation | `Vovachka.Presentation` | View models, commands, UI state, and screen navigation through `INavigationService`; `Sanet.MVVM.Core` only | L2, L1 |
| 2. Game | `Vovachka.Game` | Concrete scenes, characters, items, dialogues, puzzles, rules | L1 |
| 1. Engine | `Sanet.Quest` | Reusable scene/hotspot/verb/inventory/dialogue systems and state snapshot/restore | None |

Rules that keep the boundaries honest:

- A layer may reference only layers below it. Prefer referencing only the immediate lower layer; hosts are the exception because they compose the application.
- The engine must not know about Vovachka, MonoGame, Gum, Avalonia, or MVVM.
- The game layer must not contain rendering or UI dependencies.
- View models must not reference Gum, MonoGame, or Avalonia. Use `Sanet.MVVM.Core` (1.8.0), not Gum or Avalonia-specific Sanet.MVVM packages, in `Vovachka.Presentation`; screen navigation lives in presentation via `INavigationService`.
- `Vovachka.UI` uses `Sanet.MVVM.Views.Gum` (`BaseView<TViewModel>` and explicit `IGumViewLifecycle` attach/detach) and `FlatRedBall.GumCommon`. It contains no game rules and never mutates engine state directly; it calls commands exposed by view models. Gum navigation belongs to `Sanet.MVVM.Navigation.Gum` in the renderer/host, not UI.
- Renderers/hosts implement an `IGumNavigationHost` adapter (root/current screen, modal overlay + dimmed hit-test-blocking backdrop, game-loop marshalling) and compose `GumNavigationService` from `Sanet.MVVM.Navigation.Gum` (1.8.12210). Navigation and lifecycle calls are driven by that service, not by the UI screens directly.
- Game overlays (inventory, dialogue, save/load, pause menu, Game Over) are state-bound components of the game screen, not navigation entries, and game messages appear in a non-blocking inline event feed in the right side rail beneath the inventory control. `Sanet.MVVM.Views.Gum` and `Sanet.MVVM.Navigation.Gum` are renderer-neutral packages.
- Hosts contain no business logic. Platform executables remain thin entry points over each shared renderer project.
- MonoGame and Avalonia are cross-platform renderers, not platforms. Each renderer has a shared `Vovachka.<Renderer>` project plus one executable per platform, named `Vovachka.<Renderer>.<Platform>`: `Vovachka.Monogame` (`.Desktop`, `.Android`, `.iOS`, `.Web`) and `Vovachka.Avalonia` (`.Desktop`, `.Android`, `.iOS`, `.Browser`). The MonoGame `.Web` head is the WebGL2 browser executable.

`tests/Vovachka.Architecture.Tests` enforces the declared project-reference graph, the production assembly-reference boundaries (including the Sanet.MVVM Gum package split between UI and renderers), the `Sanet.Quest` anti-corruption rule, and the shared MonoGame runtime content props/manifest contract. Platform-head source and Gum UI game logic remain review-enforced.

## Documentation

- [Documentation index](docs/INDEX.md)
- [Legacy VB6 game analysis](docs/architecture/legacy-vb6-analysis.md)
- [Sanet.Quest engine design](docs/architecture/sanet-quest-engine-design.md)
- [Vovachka game content model](docs/architecture/vovachka-game-content-model.md)
- [Engine / game responsibility split](docs/architecture/engine-game-responsibility-split.md)
- [Asset recovery and provenance](docs/development/assets.md)
- [Project layout and CI](docs/development/project-layout.md)
- [MonoGame WebGL2 content, fonts, and startup payload](docs/development/webgl2.md)

## Repository layout

```text
Vovachka/
├── .github/workflows/             # per-library and per-platform build workflows
├── assets/                        # recovered runtime content (manifest, Textures, Audio)
├── references/
│   ├── Old/                       # 1998 VB6 original (read-only)
│   └── MG/                        # 2015 XNA/MonoGame prototype (read-only)
├── src/
│   ├── Sanet.Quest/               # L1 reusable engine
│   ├── Vovachka.Game/             # L2 game-specific layer
│   ├── Vovachka.Localization/     # game strings + Sanet.Localization wrapper
│   ├── Vovachka.Presentation/     # L3 Sanet.MVVM view models and navigation
│   ├── Vovachka.UI/               # L4 Gum screens, components, and MVVM bindings
│   ├── Vovachka.Monogame/         # L5 MonoGame renderer
│   │   ├── Vovachka.Monogame/     # shared MonoGame bootstrap
│   │   ├── Vovachka.Monogame.Desktop/
│   │   ├── Vovachka.Monogame.Android/
│   │   ├── Vovachka.Monogame.iOS/
│   │   └── Vovachka.Monogame.Web/ # WebGL2 browser head
│   └── Vovachka.Avalonia/         # L5 Avalonia renderer
│       ├── Vovachka.Avalonia/     # shared Avalonia bootstrap
│       ├── Vovachka.Avalonia.Desktop/
│       ├── Vovachka.Avalonia.Android/
│       ├── Vovachka.Avalonia.iOS/
│       └── Vovachka.Avalonia.Browser/
├── tests/                         # one test project per testable src project, architecture tests, and desktop-head benchmarks
├── tools/                         # repo tooling (diff-scoped analyzer gate)
├── docs/                          # design notes as the rebuild takes shape
├── Vovachka.slnx
├── mise.toml                      # Tool versions and root scripts/tasks
└── global.json                    # .NET SDK pin
```

The engine, game, localization, presentation, and Gum UI layers contain the implemented Act I, Act II and Act III vertical slices: platform-neutral view models split into `MainMenuViewModel` and `GameViewModel` with navigation through `INavigationService`, and Gum screens derived from `BaseView<TViewModel>` with explicit `IGumViewLifecycle` attachment. The Gum UI uses a `1280x800` widescreen design shell: the logical `1100x800` scene viewport on the left (recovered `550x400` source art stretched to fill it independent of source pixel dimensions), a `180x800` right toolbox side rail, an inline non-blocking event feed beneath the side-rail inventory control, and centered state-bound modal overlays; `ShellLayoutProjection` computes the letterboxed shell, viewport/rail rectangles, scene fit scale, and pointer mapping for non-base windows. The shared `Vovachka.Monogame` renderer is wired on the MonoGame/Gum stack: its composition root registers the view/view-model pairs, constructs `GumNavigationService(serviceProvider, host)` from `Sanet.MVVM.Navigation.Gum`, and starts navigation on `MainMenuScreen`/`MainMenuViewModel`; `MonogameGumNavigationHost` owns the design-resolution screen and overlay layers and marshals navigation to the game loop, and `VovachkaMonogameGame` drives the heads' update/draw/input/audio/cursor/teardown around the active screen using the recovered `assets/` content. Its MonoGame package references are `MonoGame.Framework.Native` 3.8.7-preview.1, `Gum.MonoGame`, `KernSmith.MonoGameGum`, `KernSmith.Rasterizers.StbTrueType` 0.28.0, `Sanet.MVVM.Navigation.Gum` (1.8.12210), and `Microsoft.Extensions.DependencyInjection`; each platform head selects its runtime package (`MonoGame.Runtime.Windows/Mac/Linux.DesktopGL4` for desktop, `MonoGame.Runtime.Browser.WebGL2` for web). Manifest-declared runtime content is listed once in `Vovachka.Monogame.Content.props`: the shared renderer copies it to `Content/` in desktop/mobile build and publish output, and the web head links the same items as static web assets published under `publish/wwwroot/Content/` without duplicating the asset list; it stages a gitignored copy into `wwwroot/Content/` so the development server can serve them. Architecture tests verify the props match `assets/manifest.json` and that both heads consume the shared list; a web publish target removes the renderer-propagated duplicate top-level `publish/Content/`. Text is rasterized at runtime by Gum's KernSmith font creator with the Cyrillic range enabled (replacing Gum's Latin-1 embedded default fonts) so Belarusian text renders; desktop uses the default native backend while the browser uses the pure-C# `StbTrueType` backend with the bundled Liberation Sans font because FreeType is unavailable in WebAssembly, validated in the published Release AOT/trimmed build. If a `.gumx`/`.gumj` project is added later, Release web builds should pack it with `gumcli pack` (`.gumpkg`) and pass that package to `GumUI.Initialize`. See [MonoGame WebGL2 content, fonts, and startup payload](docs/development/webgl2.md) for packaging details and the measured startup payload/asset-pack decision. `Vovachka.Monogame.Web` is a thin `Microsoft.NET.Sdk.WebAssembly` `browser-wasm` head (`MonoGamePlatform=WebGL2`) whose `Program.cs` calls `BrowserGame.RunAsync(new VovachkaMonogameGame())`; its `wwwroot/index.html` follows the official MonoGame web host template (`_monogame/monogame-web-host.js`, loading/error UI, Adaptive canvas sizing). Browser behavior stays in shared renderer platform adapters: `BrowserSaveStore` uses MonoGame browser storage backed by `localStorage` with source-generated JSON save serialization, `BrowserInputAdapter` bridges DOM mouse/keyboard/touch input into MonoGame's managed input state (working around MonoGame 3.8.7-preview.1's Emscripten 3.1 html5 event layout on the .NET 11 Emscripten 6 toolchain), the Adaptive canvas resize policy owns browser canvas sizing, and the browser font path uses `StbTrueType`. `Vovachka.Avalonia` remains a composition-root stub with thin platform executables until its bootstrap lands; platform executables stay thin entry points over each shared renderer. See [project layout](docs/development/project-layout.md) for references, packages, and conventions.

## Technology choices

- **.NET 11** — pinned through `global.json`.
- **MonoGame** — primary game runtime (`MonoGame.Framework.Native` 3.8.7-preview.1 with platform runtime packages); the desktop and WebGL2 heads share the same renderer.
- **Gum** — all game UI (`FlatRedBall.GumCommon` 2026.12.2.1). The MonoGame backend is the reference implementation. `Sanet.MVVM.Views.Gum` 1.8.12210 connects Gum Forms `BaseView<TViewModel>` views to view models with explicit lifecycle, and `Sanet.MVVM.Navigation.Gum` 1.8.12210 provides `GumNavigationService` + `IGumNavigationHost` for renderer-hosted screens and overlays. Both packages are renderer-neutral. Gum's Avalonia integration is less mature, so the Avalonia host is a secondary goal that will be attempted only after the UI boundary is proven to be renderer-agnostic.
- **Sanet.MVVM** — presentation framework ([upstream](https://github.com/anton-makarevich/Sanet.MVVM); local sibling checkout used during development: `../Sanet.Mvvm`). Presentation logic stays platform-neutral: `Vovachka.Presentation` uses `Sanet.MVVM.Core` 1.8.0 only, while Gum views/navigation (`1.8.12210`) live in the UI and renderer/host layers.
- **Sanet.Localization** — culture-invariant localization engine ([upstream](https://github.com/anton-makarevich/Sanet.Localization); local sibling checkout used during development: `../Sanet.Localization`), wrapped by a thin `Vovachka.Localization` project.
- **xUnit.net v3 + Shouldly + NSubstitute** — unit tests; architecture tests use `TngTech.ArchUnitNET.xUnitV3` and Mono.Cecil. Conventions are enforced in [`tests/AGENTS.md`](tests/AGENTS.md).
- **GitHub Actions** — one build + test workflow per library, following the MakaMek CI conventions; platform head build workflows run on push to `main` and manual dispatch only for now, and will return to pull requests once the platform heads are wired. The MonoGame web workflow also deploys the Release publish to GitHub Pages.
- **mise** — root of project scripts and task definitions, and the place for pinned CLI tooling.

Uno is a long-term research option, not a current target. Nothing in the architecture should prevent it, but it will not be planned until the MonoGame and Avalonia hosts are stable.

## Localization

Localization follows the same approach as MakaMek: the platform-neutral **Sanet.Localization** engine plus a thin game-specific wrapper.

- `Vovachka.Localization` owns the game's `.resx` resources, a resource anchor (the embedded resource base name), and `VovachkaLocalizationResourcesProvider`, which adapts the pinned provider so the neutral resource set is exposed as Belarusian (`be`, default) with English (`en`) selectable.
- The host/composition root registers it with `services.AddLocalization(new VovachkaLocalizationResourcesProvider(typeof(LocalizationResourcesAnchor).Assembly, LocalizationResourcesAnchor.ResourceBaseName))`.
- Presentation and UI consume an injected `ILocalizationService.GetString(key)` and re-resolve text when `LanguageChanged` fires.
- Resources stay culture-invariant and keyed by stable keys: no `CultureInfo` or `IStringLocalizer` dependency. Default-language resources are embedded as `{base}.resources`; additional languages as `{base}-{code}.resources`.

`Vovachka.Localization` is a leaf support project: it references only `Sanet.Localization`, and the game, presentation, and UI layers may reference it. It must not reference them back.

## Recovered legacy material

`references/Old` contains VB6 forms, modules, image/audio assets, and data. `references/MG` contains the 2015 XNA/MonoGame solution, scene XML, and content. Both are kept for behaviour and asset recovery.

Do not add them to the solution, build them, or refactor them. Extract what is useful into new locations.

Recovered Act I, Act II and Act III runtime content lives in [`assets/`](assets/), versioned by [`assets/manifest.json`](assets/manifest.json). It includes room backgrounds (Form1–Form13), the 21 hero frames, five policeman frames and eight dog frames, item and verb/cursor icons, Act I/II/III scene overlays and ending sprites, SFX (including dog cues), and loopable music tracks for all three acts; `.ico` files and FRX-embedded ending images were converted to `.png` and MIDI tracks to loopable WAV. `src/Vovachka.Monogame/Vovachka.Monogame/Vovachka.Monogame.Content.props` declares the manifest-backed runtime content once; the shared renderer copies it to `Content/` in desktop/mobile build and publish output, the web head stages them into gitignored `wwwroot/Content/` for the development server and publishes them under `publish/wwwroot/Content/`, `ContentPropsTests` keeps the props in sync with `assets/manifest.json`, and the runtime/build never reads `references/`. The MonoGame host consumes it at runtime: `GameAssetProvider` loads recovered scene backgrounds, hero frames, overlays, item icons, and cursor textures from `Content/Textures` by stable asset key and fails fast on missing or corrupt recovered files instead of generating placeholder art; `HostAudioService` loads recovered SFX and music from `Content/Audio`, loops music and alarm/bus cues, and keeps driver/OpenAL failures non-fatal. `VovachkaWorld.CreateAssetIndex()` maps textures and audio cues to the chapters that reference them; the shared renderer releases chapter-scoped assets not referenced by the active chapter when the presentation raises `ChapterChangedHostCue`, retaining shared/global assets and releasing all chapter-scoped resources when returning to the menu. `Vovachka.Game` declares the overlay/pickup sprite placements and chapter/Act ambience cues (with optional scene overrides), `Vovachka.Presentation` projects visibility/animation state and audio cues, `Vovachka.UI` renders the generic scene/sprite/actor-frame/hero-frame/toolbar bindings, and the host draws the active verb/tool cursor texture with a logical `64x64` footprint scaled by scene/shell scale and letterbox handling. Scene backgrounds remain the original `550x400` recovered source assets and hero frames remain `43x85` source pixels (`42x85` for the five left-walk frames, policeman frames `70x174`); at runtime they are stretched/fitted into logical `1100x800` scene units (`86x170` logical hero frame, `140x348` logical policeman frame) independently of source pixel dimensions. The Gum UI renders that logical scene 1:1 in the `1100x800` left viewport of the `1280x800` widescreen shell with the vertical toolbox in the `180x800` right rail; non-`16:10` windows letterbox the shell while preserving aspect ratio and pointer mapping. The walking footstep cue (`sfx.krok`) plays while the hero walks. See [Asset recovery and provenance](docs/development/assets.md) and [`assets/README.md`](assets/README.md) for the stable key mapping, conversion provenance, validation tests, and remaining unrecovered material.

`MG` may be dropped later if its recovered content is no longer useful. For now it stays as a reference.

## Development setup

1. Install the .NET 11 SDK (the exact version is pinned in `global.json`).
2. Install Node.js 22.20.0 or later (required by `npx` for `mise run install-skills`; it is not installed by `mise install`).
3. Install [mise](https://mise.jdx.dev/).
4. Run `mise install` to install repo-managed tools (currently `uv`), then `mise run install-serena` to install the Serena MCP server and `mise run install-skills` to install the repo-local agent skills (including the vendored Gum skills `gum-overview`, `gum-forms-controls`, `gum-layout`, and `gum-styling` used by `src/Vovachka.UI`), then `mise tasks` to see available commands.

```bash
mise run install-skills
mise run build
mise run test
mise run format
mise run analyzer-gate
mise run run
mise run run-monogame-web
mise run publish-monogame-web
mise run benchmarks-avalonia
mise run benchmarks-monogame
```

The solution builds all projects. See [project layout](docs/development/project-layout.md) for per-project commands.

To run the MonoGame WebGL2 head in development, use `mise run run-monogame-web` (`dotnet run --project src/Vovachka.Monogame/Vovachka.Monogame.Web/Vovachka.Monogame.Web.csproj`) and open the URL printed by the .NET WebAssembly development server. To produce the runnable static site, run `mise run publish-monogame-web` (`dotnet publish src/Vovachka.Monogame/Vovachka.Monogame.Web/Vovachka.Monogame.Web.csproj -c Release -o publish`) and serve `publish/wwwroot` over HTTP (opening `index.html` via `file://` will not work). The published site at `publish/wwwroot` contains `index.html`, `_framework/`, `_monogame/`, and `Content/`; manifest-declared content is staged into the gitignored `wwwroot/Content/` for the development server and published under `publish/wwwroot/Content/` with no duplicate `publish/Content/` directory. The Release payload is about 67.6 MB of originals (111.2 MB including static web asset compression sidecars), with Content at 15.1 MB across 86 files, and local headless Chrome reaches the first frame in about 0.9-1.1 s; see [MonoGame WebGL2 content, fonts, and startup payload](docs/development/webgl2.md) for the measured numbers and startup-manifest decision.

Pushes to `main` and manual `workflow_dispatch` runs of `.github/workflows/vovachka-monogame-web.yml` publish the same Release site and deploy it to GitHub Pages. Enable it once with Settings → Pages → Source: **GitHub Actions**; the game is served at `https://anton-makarevich.github.io/vovachka/`. The workflow adds `.nojekyll` to the artifact, and the site uses relative URLs so it works under the `/vovachka/` subpath. See [MonoGame WebGL2 content, fonts, and startup payload](docs/development/webgl2.md) for the workflow and deployment details.

Desktop UI-head performance benchmarks are local, Release-only BenchmarkDotNet projects for `Vovachka.Avalonia.Desktop` (`tests/Vovachka.Avalonia.Benchmarks`) and `Vovachka.Monogame.Desktop` (`tests/Vovachka.Monogame.Benchmarks`). Run them with `mise run benchmarks-avalonia` and `mise run benchmarks-monogame`; pass BenchmarkDotNet arguments or suite flags after `--`. The default and `--render` suite run each head's smoke benchmark, and `BenchmarkDotNet.Artifacts/` is ignored.

A solution-wide build also compiles the Android, iOS, and browser heads (including `Vovachka.Monogame.Web`), so it requires the `android`, `ios`, and `wasm-tools` workloads (`dotnet workload install android ios wasm-tools`). Build a single head directly if those are not installed. The MonoGame desktop and WebGL2 heads start on the main menu and run Acts I, II and III through the win ending; the Avalonia desktop head starts and exits immediately until its renderer bootstrap lands.

## Rebuild roadmap

1. Scaffold the solution, project boundaries, and architecture tests. Projects, test harness, CI, and architecture tests are in place.
2. Recover the original art, audio, scene data, and text into a modern content format.
3. Prototype the reusable engine: scenes, hotspots, verbs, inventory, conditions, save/load.
4. Build one playable room in the Vovachka game layer.
5. Connect view models, Gum UI, and the MonoGame desktop head.
6. Evaluate the Avalonia host; revisit Uno only if there is a concrete need.

## Name

"Vovachka" (Вовачка) is the original title. The 2015 prototype already included English, Russian, and Belarusian text; the rebuild will keep localization as a first-class concern.
