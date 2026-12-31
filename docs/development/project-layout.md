# Project Layout

This document describes the solution: which projects exist, how they reference each other, and how they are built and tested.

## Structure

Shared layers live directly in `src/`. Each renderer owns a folder with a shared renderer project and one executable project per platform:

```text
src/
├── Sanet.Quest/                     # L1 engine
├── Vovachka.Game/                   # L2 game
├── Vovachka.Localization/           # leaf support
├── Vovachka.Presentation/           # L3 presentation
├── Vovachka.UI/                     # L4 Gum UI
├── Vovachka.Monogame/               # L5 MonoGame renderer
│   ├── Vovachka.Monogame/           # shared bootstrap and adapters
│   ├── Vovachka.Monogame.Desktop/
│   ├── Vovachka.Monogame.Android/
│   ├── Vovachka.Monogame.iOS/
│   └── Vovachka.Monogame.Web/       # WebGL2 web head
└── Vovachka.Avalonia/               # L5 Avalonia renderer
    ├── Vovachka.Avalonia/           # shared bootstrap and adapters
    ├── Vovachka.Avalonia.Desktop/
    ├── Vovachka.Avalonia.Android/
    ├── Vovachka.Avalonia.iOS/
    └── Vovachka.Avalonia.Browser/   # web head
```

A renderer is not a platform, so there is no single cross-platform executable. Platform heads are named `Vovachka.<Renderer>.<Platform>` and reference only the shared renderer project. MonoGame has a native WebGL2 browser head (`Vovachka.Monogame.Web`) alongside its desktop and mobile heads.

## Projects

### Shared layers

| Project | Layer | Kind | References | Test project |
| --- | --- | --- | --- | --- |
| `src/Sanet.Quest` | L1 engine | library | none | `tests/Sanet.Quest.Tests` |
| `src/Vovachka.Game` | L2 game | library | `Sanet.Quest` | `tests/Vovachka.Game.Tests` |
| `src/Vovachka.Localization` | leaf support | library | `Sanet.Localization` (NuGet) | `tests/Vovachka.Localization.Tests` |
| `src/Vovachka.Presentation` | L3 presentation | library | `Sanet.MVVM.Core` (NuGet 1.8.0), `Sanet.Quest`, `Vovachka.Game`, `Vovachka.Localization` | `tests/Vovachka.Presentation.Tests` |
| `src/Vovachka.UI` | L4 UI | library | `Vovachka.Presentation`, `FlatRedBall.GumCommon` (NuGet 2026.12.2.1), `Sanet.MVVM.Views.Gum` (NuGet 1.8.12210, with transitive `Sanet.MVVM.Core` 1.8.0) | `tests/Vovachka.UI.Tests` |

### MonoGame

| Project | Kind | Target | References |
| --- | --- | --- | --- |
| `src/Vovachka.Monogame/Vovachka.Monogame` | library | `net11.0` | `Sanet.Quest`, `Vovachka.Game`, `Vovachka.Localization`, `Vovachka.Presentation`, `Vovachka.UI`; NuGet: `MonoGame.Framework.Native` 3.8.7-preview.1, `Gum.MonoGame` + `FlatRedBall.GumCommon` 2026.12.2.1, `KernSmith.MonoGameGum` 2026.12.2.1, `KernSmith.Rasterizers.StbTrueType` 0.28.0, `Sanet.MVVM.Navigation.Gum` 1.8.12210, `Microsoft.Extensions.DependencyInjection` 11.0.1 |
| `.../Vovachka.Monogame.Desktop` | desktop executable | `net11.0` | `Vovachka.Monogame`; NuGet: `MonoGame.Runtime.Windows/Mac/Linux.DesktopGL4` 3.8.7-preview.1 |
| `.../Vovachka.Monogame.Android` | mobile executable | `net11.0-android` | `Vovachka.Monogame` |
| `.../Vovachka.Monogame.iOS` | mobile executable | `net11.0-ios` | `Vovachka.Monogame` |
| `.../Vovachka.Monogame.Web` | WebGL2 browser executable | `net11.0` (`browser-wasm`) | `Vovachka.Monogame`; NuGet: `MonoGame.Runtime.Browser.WebGL2` 3.8.7-preview.1 |

### Avalonia

| Project | Kind | Target | References |
| --- | --- | --- | --- |
| `src/Vovachka.Avalonia/Vovachka.Avalonia` | library | `net11.0` | `Sanet.Quest`, `Vovachka.Game`, `Vovachka.Localization`, `Vovachka.Presentation`, `Vovachka.UI` |
| `.../Vovachka.Avalonia.Desktop` | desktop executable | `net11.0` | `Vovachka.Avalonia` |
| `.../Vovachka.Avalonia.Android` | mobile executable | `net11.0-android` | `Vovachka.Avalonia` |
| `.../Vovachka.Avalonia.iOS` | mobile executable | `net11.0-ios` | `Vovachka.Avalonia` |
| `.../Vovachka.Avalonia.Browser` | web executable | `net11.0-browser` | `Vovachka.Avalonia` |

```text
Vovachka.<Renderer>.<Platform> ──> Vovachka.<Renderer> ──┬─> Vovachka.UI ─> Vovachka.Presentation ─> Vovachka.Game ─> Sanet.Quest
                                                         ├─> Vovachka.Localization ─> Sanet.Localization
                                                         └─> Sanet.Quest, Vovachka.Game, Vovachka.Presentation
```

The shared-layer projects implement the Act I, Act II and Act III vertical slices: the engine, game content/rules, localization resources, platform-neutral view models (`MainMenuViewModel` and `GameViewModel`) with `INavigationService` navigation, and Gum UI screens/components with binder classes. `Vovachka.UI` screens derive from `Sanet.MVVM.Views.Gum` `BaseView<TViewModel>` and implement `IGumViewLifecycle`; lifecycle calls are owned by the navigation service/host, while binders own only their own visual-target subscriptions. The Gum UI targets a `1280x800` widescreen shell: `GameScreen` maps the logical `1100x800` scene 1:1 into the left scene viewport (recovered `550x400` source art is stretched into logical units independently of source pixel dimensions) and places the vertical toolbox and an inline non-blocking event feed in the `180x800` side rail on the right, with centered state-bound modal overlays. `Vovachka.UI` also provides pure layout helpers (`SceneViewportProjection`, `ShellLayoutProjection`, `SceneCoordinateMapper`, and `ShellPointerMapping`) for scene fitting, shell/scene/rail rectangles, and letterboxed pointer mapping.

The shared renderer projects are composition roots and host adapters only. The implemented `Vovachka.Monogame` renderer owns the MonoGame/Gum bootstrap and host adapters: `MonogameGumNavigationHost` implements `IGumNavigationHost` (design-resolution `1280x800` screen and overlay layers, dimmed hit-test-blocking modal backdrop, and game-loop marshalling through `InvokeAsync`/`ProcessPendingActions`), the composition root constructs `GumNavigationService(serviceProvider, gumHost)` from `Sanet.MVVM.Navigation.Gum` (1.8.12210, also pulling `Sanet.MVVM.Views.Gum` 1.8.12210 and `Sanet.MVVM.Core` 1.8.0), registers each view/view-model pair once (`MainMenuScreen`/`MainMenuViewModel`, `GameScreen`/`GameViewModel`), and starts navigation on `MainMenuViewModel`. `VovachkaMonogameGame` initializes Gum, enables KernSmith runtime font generation with the Cyrillic range (replacing Gum's Latin-1 embedded default fonts), drains pending navigation work before updating the active `GameScreen`, routes cues and input, and tears down the host/screens/DI/Gum in order. Browser-adaptive behavior stays in the shared renderer: `VovachkaMonogameGame` uses `/Content` as the browser content root, leaves canvas resizing to the host's Adaptive policy, and switches Gum fonts to the `StbTrueType` backend with the bundled Liberation Sans font; `BrowserSaveStore` stores saves through MonoGame browser `StorageDevice`/`StorageContainer` (`localStorage`) with source-generated JSON serialization; `BrowserInputAdapter` forwards DOM mouse/keyboard/touch input through JS interop into MonoGame's managed input state because the 3.8.7-preview.1 browser native runtime uses the Emscripten 3.1 html5 event struct layout while .NET 11 uses Emscripten 6. The web head's `wwwroot/vovachka-browser-input.js` provides that DOM bridge. `Sanet.MVVM.Views.Gum` and `Sanet.MVVM.Navigation.Gum` are renderer-neutral packages; they do not reference MonoGame or Avalonia. `Vovachka.Monogame.Content.props` declares the manifest-declared runtime content from `assets/` (manifest, textures, audio) once as `VovachkaRuntimeContent` with forward-slash paths for Windows and Linux CI; the shared renderer links it into `Content/` in desktop/mobile build and publish output so `GameAssetProvider` and `HostAudioService` can load recovered content without reading `references/`, while the web project links the same items as static web assets, stages a gitignored `wwwroot/Content/` copy for the development server, publishes them under `publish/wwwroot/Content/`, and removes the duplicate renderer-propagated `publish/Content/`. `ContentPropsTests` enforces that the shared props match `assets/manifest.json` and that both heads consume the shared list without duplicating it. `GameAssetProvider` fails on missing/corrupt recovered textures instead of generating placeholders, `HostAudioService` plays and loops the recovered SFX/music, and the host renders the active cursor texture with a logical `64x64` footprint scaled by scene/shell scale and letterbox mapping. The host settings default the desktop window to `1280x800`; non-`16:10` window sizes letterbox the design shell through `ShellLayoutProjection`/`ViewportScaler` while preserving pointer and cursor transforms. `Vovachka.Monogame.Desktop` is a thin executable entry point that starts the shared game; `Vovachka.Monogame.Web` is a thin `Microsoft.NET.Sdk.WebAssembly` `browser-wasm` executable (`MonoGamePlatform=WebGL2`, Release AOT/trimming enabled) whose `Program.cs` calls `BrowserGame.RunAsync(new VovachkaMonogameGame())`. Its `wwwroot/index.html` is based on the official MonoGame web host template; published output is a static site in `publish/wwwroot` with `index.html`, `_framework/`, `_monogame/`, and `Content/`. `Vovachka.Monogame.Web/ILLink.Descriptors.xml` preserves the activatable Gum screens and DI-constructed view models plus the MonoGame input members accessed by the browser input adapter. The optional `Vovachka.Avalonia` renderer and its heads are still composition-root/bootstrap stubs. The benchmark projects below are infrastructure for the desktop UI heads.

### Architecture tests

| Project | Kind | References |
| --- | --- | --- |
| `tests/Vovachka.Architecture.Tests` | test project | `Sanet.Quest`, `Vovachka.Game`, `Vovachka.Localization`, `Vovachka.Presentation`, `Vovachka.UI`, shared `Vovachka.Monogame`, shared `Vovachka.Avalonia` |

The architecture test project references only the shared libraries, never the platform heads, so running it does not require the Android, iOS, or WebAssembly workloads. It uses `TngTech.ArchUnitNET.xUnitV3` and `Mono.Cecil` to enforce the layer graph and anti-corruption rules, plus assembly-reference, declared project-reference, and source checks.

### Desktop-head benchmarks

| Project | Kind | References | Purpose |
| --- | --- | --- | --- |
| `tests/Vovachka.Avalonia.Benchmarks` | BenchmarkDotNet executable | `Vovachka.Avalonia.Desktop` | Headless Skia render smoke suite for the Avalonia desktop head |
| `tests/Vovachka.Monogame.Benchmarks` | BenchmarkDotNet executable | `Vovachka.Monogame.Desktop` | Offscreen render smoke suite for the MonoGame desktop head |

Both benchmarks are local, Release-only developer tooling. They reference only the desktop heads (never the Android, iOS, or Browser heads), so they build without the Android, iOS, or WebAssembly workloads. They are not xUnit test projects and do not inherit the test stack from `tests/Directory.Build.props`: projects whose name ends in `.Benchmarks` get `IsTestProject=false` and skip the xUnit/Shouldly/NSubstitute/coverlet package and using references. `dotnet test Vovachka.slnx` therefore ignores them.

Each project has a suite dispatcher in `Program.cs`: no BenchmarkDotNet arguments runs the default suite with `BenchmarkRunner`, while remaining arguments go through `BenchmarkSwitcher` so normal BenchmarkDotNet options pass through. The default and `--render` suite run the head's smoke benchmark (`AvaloniaHeadlessRenderBenchmarks` renders a deterministic control tree into an offscreen bitmap on the headless Skia surface; `MonogameDesktopRenderBenchmarks` runs an offscreen `Game` update/draw/present tick). Additional suite flags can be added as real UI suites and bootstrap code land; when the Avalonia renderer gets its real `App`/DI graph, point the Avalonia benchmark helper at it. The MonoGame smoke benchmark remains a deterministic offscreen harness. Benchmarks must stay deterministic with no network, external file assets, sleeps, or clock dependence.

## Runtime content

Recovered Act I, Act II and Act III assets live in `assets/` (`manifest.json`, `Textures/`, `Audio/`) and are documented with key mapping, provenance, and conversion steps in [assets.md](assets.md). `Vovachka.Monogame/Vovachka.Monogame.Content.props` is the single source for the manifest-declared files: the shared `Vovachka.Monogame` project links them into `Content/` in desktop/mobile build and publish output, and `Vovachka.Monogame.Web` links the same list as static web assets, stages a gitignored `wwwroot/Content/` copy for the development server, publishes under `publish/wwwroot/Content/`, and does not duplicate the asset list; `ContentPropsTests` prevents drift from `assets/manifest.json`, and no runtime or build path reads `references/`. Browser Gum/KernSmith font fallback (`StbTrueType` + bundled Liberation Sans) is validated in the Release AOT/trimmed publish, and the measured startup payload/asset-pack decision is recorded in [webgl2.md](webgl2.md). At runtime `GameAssetProvider` loads recovered textures and fails on missing/corrupt recovered files (no generated placeholder art), `HostAudioService` resolves SFX/music and loops music while tolerating audio-device failures, and the host draws the active verb/tool cursor texture with a logical `64x64` footprint scaled by scene/shell scale and letterbox mapping. Recovered source art keeps its original resolution (`550x400` backgrounds, `43x85` hero frames with `42x85` left-walk frames, original overlay/icon pixels) and is stretched/fitted into the logical `1100x800` scene coordinate space (logical `86x170` hero, doubled overlay/pickup rectangles) independently of source pixel dimensions. The Gum UI renders that logical scene 1:1 in the `1100x800` left viewport of the `1280x800` shell with the vertical toolbox in the `180x800` right rail; non-base windows letterbox the design shell while preserving pointer mapping.

## Shared build settings

- `global.json` pins the .NET 11 SDK (`11.0.100`, `rollForward: latestFeature`).
- `Directory.Build.props` sets the version, nullable reference types, implicit usings, `LangVersion`, and deterministic builds for every project. It is also the single source of truth for `AvaloniaVersion` (`12.2.2`, used by Avalonia packages and the headless benchmarks), `MonoGameVersion` (`3.8.7-preview.1`, used by the shared MonoGame renderer and every MonoGame runtime head), `GumVersion` (`2026.12.2.1`, for `FlatRedBall.GumCommon`, `Gum.MonoGame`, and `KernSmith.MonoGameGum`), `SanetMvvmCoreVersion` (`1.8.0`), and `SanetMvvmGumVersion` (`1.8.12210`, for `Sanet.MVVM.Views.Gum` and `Sanet.MVVM.Navigation.Gum`). It enables the deterministic analyzer suite (`AnalysisMode=Recommended`, `EnforceCodeStyleInBuild`, `SonarAnalyzer.CSharp`) for the reusable libraries only: `Sanet.Quest`, `Vovachka.Game`, `Vovachka.Localization`, `Vovachka.Presentation`, and `Vovachka.UI`.
- `.editorconfig` is the single source of rule severities. Analyzer rules are off by default and opt in the deterministic style, code-metric, and Sonar rules; the strict CA opt-ins apply to `src/**/*.cs`. `CodeMetricsConfig.txt` holds the CA1502/CA1506 thresholds, and `.globalconfig` enables CA1509 because it cannot be configured from `.editorconfig`.
- `tools/analyzer-gate/AnalyzerGate.cs` is a .NET file-based app that runs the diff-scoped gate. It runs `dotnet format analyzers` for the reusable libraries and `dotnet format style` for them and the shared renderer projects, and fails on any finding outside the allowlist in `tools/analyzer-gate/exclusions.txt`. It also rejects suppressions introduced by the diff.
- Each `src/` project sets its own `TargetFramework` and, where needed, `OutputType` and `IsPackable`.
- `tests/Directory.Build.props` imports the root settings and adds the test stack for test projects only, so individual test projects only declare their project references. Projects matching `*.Benchmarks` are conditioned out of `IsTestProject` and the test package/usings items.

The solution therefore contains `net11.0-android`, `net11.0-ios`, `net11.0-browser` (Avalonia), and `net11.0` `RuntimeIdentifier=browser-wasm` (MonoGame WebGL2) projects. A solution-wide build or restore needs the `android`, `ios`, and `wasm-tools` workloads (`dotnet workload install android ios wasm-tools`). Individual heads can be built without the other workloads.

## Test stack

Tests use **xUnit.net v3** (`xunit.v3.mtp-off`, run through VSTest), **Shouldly** for assertions, and **NSubstitute** for test doubles. The packages, `OutputType=Exe`, `net11.0`, and the global `Xunit`/`NSubstitute`/`Shouldly` usings are declared once in `tests/Directory.Build.props` for non-benchmark projects. The conventions are enforced in [`tests/AGENTS.md`](../../tests/AGENTS.md). Architecture tests additionally use **ArchUnitNET** and **Mono.Cecil**; benchmark projects use **BenchmarkDotNet** and are ordinary local executables, not test projects.

xUnit v3 test projects are stand-alone executables, so a test project can also be run directly with `dotnet run --project tests/<Project>.Tests`.

## Build and test

```bash
mise run restore          # dotnet restore Vovachka.slnx
mise run build            # dotnet build Vovachka.slnx
mise run test             # dotnet test Vovachka.slnx
mise run format           # dotnet format Vovachka.slnx
mise run analyzer-gate    # diff-scoped analyzer + style gate (vs origin/main)
mise run run              # MonoGame desktop head (Act I + Act II slice, starts at main menu)
mise run run-monogame-web # MonoGame WebGL2 head (.NET WebAssembly dev server)
mise run publish-monogame-web # Release publish of the MonoGame WebGL2 head to publish/wwwroot
mise run run-avalonia     # Avalonia desktop head (stub until renderer bootstrap)
mise run benchmarks-avalonia  # Avalonia desktop-head benchmarks (Release, local only)
mise run benchmarks-monogame  # MonoGame desktop-head benchmarks (Release, local only)
```

Benchmark tasks run in Release and forward arguments after `--`. Use `mise run benchmarks-avalonia -- --list`, `mise run benchmarks-monogame -- --list`, or pass `-- --render` / BenchmarkDotNet options such as `-- --job Dry`. Benchmark results are written to the ignored `BenchmarkDotNet.Artifacts/` directory. There is no benchmark CI workflow.

The MonoGame WebGL2 head runs locally with `mise run run-monogame-web` (`dotnet run --project src/Vovachka.Monogame/Vovachka.Monogame.Web/Vovachka.Monogame.Web.csproj`), which starts the .NET WebAssembly development server and prints its URL. Publishing uses the standard command:

```bash
dotnet publish src/Vovachka.Monogame/Vovachka.Monogame.Web/Vovachka.Monogame.Web.csproj -c Release -o publish
```

Serve `publish/wwwroot` over HTTP with a local static server (the MonoGame docs include a small `serve.cs` script); opening `index.html` from `file://` does not work. The published site in `publish/wwwroot` contains `index.html`, `_framework/`, `_monogame/`, and `Content/`; there is no duplicate `publish/Content/` directory; the web project's `wwwroot/Content/` staging copy is generated and gitignored for the development server. The `vovachka-monogame-web.yml` workflow deploys this same `publish/wwwroot` directory to GitHub Pages. See [webgl2.md](webgl2.md) for the shared content flow, browser font behavior, GitHub Pages deployment details, and measured payload/startup decision.

A single project can be built or tested directly:

```bash
dotnet build src/Vovachka.Presentation/Vovachka.Presentation.csproj
dotnet build src/Vovachka.Avalonia/Vovachka.Avalonia.Browser/Vovachka.Avalonia.Browser.csproj
dotnet build src/Vovachka.Monogame/Vovachka.Monogame.Web/Vovachka.Monogame.Web.csproj
dotnet test tests/Vovachka.Presentation.Tests/Vovachka.Presentation.Tests.csproj
```

## Continuous integration

Every library and every platform head has its own workflow under `.github/workflows/`. Library workflows and the architecture test workflow run on pull requests that touch the project, its tests, its dependencies, or the shared build files, on pushes to `main`, and on manual dispatch. Platform head workflows run on pushes to `main` and on manual dispatch only; they do not run on pull requests for now because the platform heads remain thin entry points and the Avalonia/mobile heads are still stubs, and they will return to pull requests once those heads are wired. No package is published yet.

| Workflow | Builds and tests |
| --- | --- |
| `sanet-quest.yml` | `Sanet.Quest` + `Sanet.Quest.Tests` |
| `vovachka-game.yml` | `Vovachka.Game` + `Vovachka.Game.Tests` |
| `vovachka-localization.yml` | `Vovachka.Localization` + `Vovachka.Localization.Tests` |
| `vovachka-presentation.yml` | `Vovachka.Presentation` + `Vovachka.Presentation.Tests` |
| `vovachka-ui.yml` | `Vovachka.UI` + `Vovachka.UI.Tests` |
| `vovachka-architecture.yml` | `Vovachka.Architecture.Tests` (analyses the production libraries; no coverage artifact) |
| `vovachka-monogame-desktop.yml` | `Vovachka.Monogame.Desktop` |
| `vovachka-monogame-android.yml` | `Vovachka.Monogame.Android` (installs the Android workload) |
| `vovachka-monogame-ios.yml` | `Vovachka.Monogame.iOS` (macOS runner, installs the iOS workload) |
| `vovachka-monogame-web.yml` | `Vovachka.Monogame.Web` (installs the WebAssembly workload, publishes the Release site, and deploys it to GitHub Pages) |
| `vovachka-avalonia-desktop.yml` | `Vovachka.Avalonia.Desktop` |
| `vovachka-avalonia-android.yml` | `Vovachka.Avalonia.Android` (installs the Android workload) |
| `vovachka-avalonia-ios.yml` | `Vovachka.Avalonia.iOS` (macOS runner, installs the iOS workload) |
| `vovachka-avalonia-browser.yml` | `Vovachka.Avalonia.Browser` (installs the WebAssembly workload) |
| `analyzers.yml` | Diff-scoped analyzer and style gate (pull requests only) |
| `coverage-comment.yml` | Sticky Cocodif diff-coverage comment for pull requests |

Platform heads are never built together: each one has its own workflow, runner, and workload. The workflows follow the MakaMek CI conventions (`actions/checkout@v7`, `actions/setup-dotnet@v6` with `global-json-file: global.json`, pull-request path filters). `vovachka-monogame-web.yml` is the deployment workflow: on pushes to `main` and manual `workflow_dispatch` it installs the `wasm-tools` workload, publishes `Vovachka.Monogame.Web` in Release to `publish`, adds an empty `publish/wwwroot/.nojekyll`, and uploads `publish/wwwroot` with `actions/upload-pages-artifact@v5` (with `include-hidden-files: true` so `.nojekyll` is included). Its `build` job has only `contents: read`; the `deploy` job runs in the `github-pages` environment with `pages: write` and `id-token: write`, runs `actions/configure-pages@v6` (which reads Pages metadata and therefore needs Pages permission) followed by `actions/deploy-pages@v5`, and serializes deployments under the `pages` concurrency group. No secrets are required. One-time repository setup is required: set Settings → Pages → Source to **GitHub Actions**. The site is published at `https://<user>.github.io/vovachka/` (for this repository, `https://anton-makarevich.github.io/vovachka/`); the web host keeps all asset URLs relative, so it works under the `/vovachka/` subpath. The five library workflows run tests with coverlet OpenCover coverage and, on pull requests, upload it as the `coverage-<slug>` artifact. `coverage-comment.yml` runs on `workflow_run`, waits until all existing library workflow runs for the pull request head SHA are complete, downloads the artifacts, reads the changed files and unified diff through the GitHub API without checking out PR code, and runs [Cocodif](https://github.com/sanet/Cocodif) once over the merged reports. It posts a single sticky comment (`header: cocodif-coverage`) with line-level patch coverage for changed source files; missing artifacts are called out in the comment and coverage is informational only (there is no failing threshold). For local diff coverage, install or upgrade the pinned CLI with `mise run install-cocodif`. NuGet packing is still deliberately absent until a library is ready to ship.

`pr-review.yml` and `pr-review-fork-notice.yml` add the AI review: automatic reviews run only for same-repository, non-draft PRs targeting `main` (excluding `agent/...` stacked branches), publishing through the pinned Sanet.Forge reusable workflow as a single PR review with inline comments where possible. Fork PRs get a notice, and a maintainer can request a review on any open PR branch, fork or non-`main`, with a `/code-review` comment. The reviewer definition, its read-only permission ruleset, and the vendored .NET checklist remain under `.opencode/`; the workflow requires the `OPENCODE_API_KEY` repository secret and fails on purpose when it is missing rather than passing silently.
`analyzers.yml` is different: it is diff-scoped, so it only runs on pull requests and checks the C# files the pull request changes against the base branch. Run the same gate locally with `mise run analyzer-gate` (use `ANALYZER_BASE` to diff against another branch, or pass explicit files after `--`).

## Adding a project

1. Add a shared layer library under `src/<Name>/` with a `net11.0` target, a `Description`, and only the references allowed by the root `AGENTS.md`.
2. For a renderer, add `src/<Renderer>/<Renderer>/` (shared library) and one `src/<Renderer>/<Renderer>.<Platform>/` executable per platform. Platform heads reference only the shared renderer project.
3. Add a test project under `tests/<Name>.Tests/` when the project has testable logic; hosts and platform heads do not get test projects. Benchmark projects are the separate `tests/<Head>.Benchmarks/` exception: they are not xUnit projects, reference only the desktop head they benchmark, and are conditioned out of the test stack in `tests/Directory.Build.props`.
4. Add every project to `Vovachka.slnx` under the matching solution folder (the `dotnet sln` command currently mishandles solution folders in `.slnx`, so edit the file directly).
5. Add the project to the matching workflow path filters, or create a workflow following `sanet-quest.yml` (libraries) or `vovachka-monogame-desktop.yml` (platform heads).
6. If the project is a reusable library, add it to the analyzer gate: the `EnableDeterministicAnalyzers` regex in `Directory.Build.props` and `AnalyzedProjectPrefixes` in `tools/analyzer-gate/AnalyzerGate.cs`.
7. Update this document, the architecture table in `README.md`, and the architecture tests if the layer layout changes.

## Not yet in the build

- Avalonia renderer packages, `IGumNavigationHost`/`GumNavigationService` wiring, and renderer bootstrap code for the optional Avalonia host (the shared `Vovachka.Avalonia` project and its heads remain stubs; the benchmark projects only carry their headless benchmark harness packages and desktop-head references); Android and iOS platform bootstrap for the MonoGame heads.
- Legacy art/audio recovery beyond the three-act subset. The recovered subset now lives in [`assets/`](../../assets/README.md) with provenance in [assets.md](assets.md) and is copied to output by `Vovachka.Monogame`; it covers backgrounds Form1–Form13, 21 hero frames, five policeman frames and eight dog frames, item and cursor icons, Act I/II/III overlays and ending sprites, and SFX/music for all three acts. The MonoGame renderer consumes the subset at runtime in logical `1100x800` scene space (`86x170` logical hero frame, `140x348` policeman frame, dog frames `66x106`/`218x92`; recovered `550x400` backgrounds, `43x85` hero frames, `70x174` policeman frames and `33x53`/`109x46` dog frames keep their original resolution and are stretched/fitted into logical units independently of source pixel dimensions): backgrounds render in the `1100x800` scene viewport of the `1280x800` shell with the vertical toolbox in the `180x800` side rail, hero, policeman and dog frames play movement cycles, overlays/pickups/ending sprites follow scene flags and hotspot visibility with doubled logical rectangles, item/verb icons bind to controls, the active cursor texture follows the cursor-key projection with a logical `64x64` footprint scaled by scene/shell scale, chapter/Act ambience (`ChapterDefinition.AmbienceCue`, with optional scene overrides), walking footsteps, alarm, policeman steps, bus and dog cues use the recovered audio, and missing recovered textures fail fast instead of falling back to generated placeholders. Menu/intro art and remaining unused legacy art/audio (such as `ZAGR.JPG`, `EMBLEM1.JPG`, `BOL1.WAV` and `4.MID`) are still unrecovered, and the Avalonia renderer does not consume the recovered content yet.
- NuGet packing and publishing.
