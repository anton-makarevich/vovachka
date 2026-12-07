# Project Layout

This document describes the scaffolded solution: which projects exist, how they reference each other, and how they are built and tested.

## Projects

| Project | Layer | Kind | References | Test project |
| --- | --- | --- | --- | --- |
| `src/Sanet.Quest` | L1 engine | library | none | `tests/Sanet.Quest.Tests` |
| `src/Vovachka.Game` | L2 game | library | `Sanet.Quest` | `tests/Vovachka.Game.Tests` |
| `src/Vovachka.Localization` | leaf support | library | `Sanet.Localization` (NuGet) | `tests/Vovachka.Localization.Tests` |
| `src/Vovachka.Presentation` | L3 presentation | library | `Sanet.MVVM.Core` (NuGet), `Sanet.Quest`, `Vovachka.Game`, `Vovachka.Localization` | `tests/Vovachka.Presentation.Tests` |
| `src/Vovachka.UI` | L4 UI | library | `Vovachka.Presentation` | `tests/Vovachka.UI.Tests` |
| `src/Vovachka.Hosts.MonoGame` | L5 host | executable | all of the above | none (composition root) |
| `src/Vovachka.Hosts.Avalonia` | L5 host | executable | all of the above | none (composition root) |

```text
Vovachka.Hosts.MonoGame ─┐
Vovachka.Hosts.Avalonia ─┼─> Vovachka.UI ─> Vovachka.Presentation ─> Vovachka.Game ─> Sanet.Quest
                         ├─> Vovachka.Localization ─> Sanet.Localization
                         └─> Sanet.Quest, Vovachka.Game, Vovachka.Presentation
```

The projects are intentionally empty: they establish the boundaries, build graph, and test harness. No game code, Gum layout, or MonoGame/Avalonia bootstrap has landed yet.

## Shared build settings

- `global.json` pins the .NET 11 SDK (`11.0.100`, `rollForward: latestFeature`).
- `Directory.Build.props` sets the version, nullable reference types, implicit usings, `LangVersion`, and deterministic builds for every project.
- Each `src/` project sets its own `TargetFramework` (`net11.0`) and, where needed, `OutputType` and `IsPackable`.
- `tests/Directory.Build.props` imports the root settings and adds the test stack so individual test projects only declare their project references.

## Test stack

Tests use **xUnit.net v3** (`xunit.v3.mtp-off`, run through VSTest), **Shouldly** for assertions, and **NSubstitute** for test doubles. The packages, `OutputType=Exe`, `net11.0`, and the global `Xunit`/`NSubstitute`/`Shouldly` usings are declared once in `tests/Directory.Build.props`. The conventions are enforced in [`tests/AGENTS.md`](../../tests/AGENTS.md).

xUnit v3 test projects are stand-alone executables, so a test project can also be run directly with `dotnet run --project tests/<Project>.Tests`.

## Build and test

```bash
mise run restore          # dotnet restore Vovachka.slnx
mise run build            # dotnet build Vovachka.slnx
mise run test             # dotnet test Vovachka.slnx
mise run format           # dotnet format Vovachka.slnx
mise run run              # empty MonoGame host (exits immediately)
mise run run-avalonia     # empty Avalonia host (exits immediately)
```

A single project can be built or tested directly:

```bash
dotnet build src/Vovachka.Presentation/Vovachka.Presentation.csproj
dotnet test tests/Vovachka.Presentation.Tests/Vovachka.Presentation.Tests.csproj
```

## Continuous integration

Each library has its own workflow under `.github/workflows/`. They run on pull requests that touch the library, its test project, its dependencies, or the shared build files, on pushes to `main`, and on manual dispatch. The always-green gate is build + test; no package is published yet.

| Workflow | Builds and tests |
| --- | --- |
| `sanet-quest.yml` | `Sanet.Quest` + `Sanet.Quest.Tests` |
| `vovachka-game.yml` | `Vovachka.Game` + `Vovachka.Game.Tests` |
| `vovachka-localization.yml` | `Vovachka.Localization` + `Vovachka.Localization.Tests` |
| `vovachka-presentation.yml` | `Vovachka.Presentation` + `Vovachka.Presentation.Tests` |
| `vovachka-ui.yml` | `Vovachka.UI` + `Vovachka.UI.Tests` |
| `hosts.yml` | `Vovachka.Hosts.MonoGame` and `Vovachka.Hosts.Avalonia` (build only) |

The workflows follow the MakaMek CI conventions: `actions/checkout@v7`, `actions/setup-dotnet@v6` with `global-json-file: global.json`, and pull-request path filters. Coverage upload and NuGet packing are deliberately absent until a coverage service is configured and a library is ready to ship.

## Adding a project

1. Create `src/<Name>/<Name>.csproj` with `net11.0`, a `Description`, and only the references allowed by the layer rules in the root `AGENTS.md`.
2. Create `tests/<Name>.Tests/<Name>.Tests.csproj` with only the `ProjectReference` items; the test stack comes from `tests/Directory.Build.props`.
3. Add both projects to `Vovachka.slnx` (the `dotnet sln` command currently mishandles solution folders in `.slnx`, so edit the file directly).
4. Add the new paths to the matching workflow filters, or create a workflow following `sanet-quest.yml`.
5. Update this document and the architecture table in `README.md` if the layer layout changes.

## Not yet in the build

- Gum, MonoGame, and Avalonia package references and host bootstrap code.
- Game content, `.resx` resources, and recovered legacy assets.
- Architecture tests; they will be added once the boundary rules have types to enforce.
- NuGet packing and publishing.
