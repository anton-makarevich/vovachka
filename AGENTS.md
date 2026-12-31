# AGENTS.md

Guidance for AI coding agents working in this repository.

## What this repository is

Vovachka is a ground-up .NET 11 rebuild of a 1998 VB6 point-and-click adventure. The target is a reusable point-and-click engine, a game-specific layer, a Sanet.MVVM presentation layer, a Gum UI layer, and thin MonoGame/Avalonia hosts.

Read `README.md` first. Its architecture section is normative.

## Current state

- `src/` contains the implemented engine (`Sanet.Quest`), game content and rules (`Vovachka.Game`), localization leaf (`Vovachka.Localization`), presentation view models/navigation (`Vovachka.Presentation`, `Sanet.MVVM.Core` 1.8.0), and Gum UI (`Vovachka.UI`, `FlatRedBall.GumCommon` 2026.12.2.1 + `Sanet.MVVM.Views.Gum` 1.8.12210). The `Vovachka.Monogame` shared renderer is implemented on MonoGame/Gum with `Sanet.MVVM.Navigation.Gum` 1.8.12210: `MonogameGumNavigationHost` implements `IGumNavigationHost`, the composition root composes `GumNavigationService` and registers `MainMenuScreen`/`GameScreen`, and the desktop head runs the Stage 1 slice starting at the main menu. A thin MonoGame WebGL2 head (`src/Vovachka.Monogame/Vovachka.Monogame.Web`) shares the same renderer, Gum UI, and manifest-backed content (`Vovachka.Monogame.Content.props`), with browser-specific input/storage/font behavior in shared renderer platform adapters. The `Vovachka.Avalonia` shared renderer and its platform entries remain composition-root/bootstrap stubs. `tests/` contains one test project per testable project plus `Vovachka.Architecture.Tests` and the two desktop-head benchmark projects under `tests/Vovachka.Avalonia.Benchmarks` and `tests/Vovachka.Monogame.Benchmarks`. See [project layout](docs/development/project-layout.md).
- `references/` contains the old VB6 game and the 2015 XNA/MonoGame prototype. Treat it as read-only.
- `mise run build` and `mise run test` cover the whole solution.

## Hard rules

1. Dependencies point inward only: `Hosts -> UI -> Presentation -> Game -> Engine`. Never add a reference in the other direction.
2. `Sanet.Quest` must not know about Vovachka, MonoGame, Gum, Avalonia, or MVVM.
3. `Vovachka.Game` must not reference UI, Gum, MonoGame, or Avalonia.
4. `Vovachka.Presentation` uses `Sanet.MVVM.Core` only. Do not add Gum, MonoGame, or Avalonia-specific/non-core `Sanet.MVVM` packages there; screen navigation uses `INavigationService` from `Sanet.MVVM.Core`.
5. `Vovachka.UI` (Gum) contains layout and bindings only, using Gum Forms `BaseView<TViewModel>` from `Sanet.MVVM.Views.Gum` and explicit `IGumViewLifecycle` attach/detach. No game rules, no direct engine mutation, and no `Sanet.MVVM.Navigation.Gum` or renderer packages.
6. Hosts are composition roots and platform adapters only. No business logic. Shared renderers own the DI composition root, `IGumNavigationHost` adapter, and `GumNavigationService` from `Sanet.MVVM.Navigation.Gum`; platform heads stay thin.
7. Never modify, build, or add projects from `references/` to the solution. Extract content into new locations instead.
8. Do not add a project without updating `Vovachka.slnx`, the architecture description in `README.md` if the layout changes, and the architecture tests when the layer layout changes.
9. Keep changes focused. Do not reformat or refactor unrelated files.
10. Do not commit build outputs, local IDE state, or secrets. Do not commit unless the user asks.
11. The project is pre-release: do not implement version or backward-compatibility concerns (such as format-version bumps, migrations, or compatibility shims) unless explicitly requested; treat review findings based only on compatibility as out of scope until release.

## Conventions

- C# / .NET 11; nullable reference types and implicit usings are enabled centrally.
- One public type per file, named after the type.
- Keep comments rare; use XML documentation for public contracts.
- Inject collaborators and wire the object graph in the host/composition root.
- Each renderer has a shared `Vovachka.<Renderer>` project; executable heads target one platform and are named `Vovachka.<Renderer>.<Platform>` (`Vovachka.Monogame.Desktop`, `Vovachka.Monogame.Web`, `Vovachka.Avalonia.Browser`).
- Gum screens derive from `Sanet.MVVM.Views.Gum` `BaseView<TViewModel>` with a public parameterless constructor, override `OnViewModelSet` for bindings, and implement/forward `IGumViewLifecycle` `Attach`/`Detach` when they coordinate binder subscriptions. Renderer navigation/host owns lifecycle calls; binders own only their own subscriptions and never call view-model `AttachHandlers`/`DetachHandlers`.
- Screen navigation lives in presentation view models through `INavigationService` (`BaseViewModel.NavigationService` is lazily supplied by navigation). Shared renderers implement `IGumNavigationHost` and construct `GumNavigationService(serviceProvider, host)`; game overlays (inventory, message log, dialogue, save/load, pause menu, Game Over) are state-bound components, not navigation entries.
- Tests use xUnit.net v3 + Shouldly + NSubstitute. The stack and conventions are enforced in [`tests/AGENTS.md`](tests/AGENTS.md) and `tests/Directory.Build.props`; do not add other frameworks.
- Golden record / single source of truth: do not duplicate shared constants, dimensions, identifiers, key mappings, or contracts across files or layers to avoid drift; define the shared value once and reference it everywhere. Tests may assert explicit expected values against that golden record.
- Every pull request targeting `main` must increment `VersionPrefix` in `Directory.Build.props` relative to its base branch (the PR Version Check enforces this for shipped `src/**` changes). In a stacked series, bump the version on each PR that will target `main`.
- Test engine, game, presentation, and UI logic. Keep hosts thin; do not put testable logic there.
- Consult the Sanet.MVVM source and docs at `../Sanet.Mvvm` before adding view models, Gum views, or navigation.

## Context efficiency

- Use Serena symbol/pattern search and targeted reads (offsets/ranges) instead of reading whole files.
- Run filtered tests first with minimal output; avoid dumping full build/test logs.
- Preserve existing file line endings when editing to keep diffs focused.

## Commands

| Task | Command |
| --- | --- |
| Install pinned tools | `mise install` |
| Install repo-local skills | `mise run install-skills` |
| Install Serena MCP server | `mise run install-serena` |
| Update Serena MCP server | `mise run update-serena` |
| List tasks | `mise tasks` |
| Restore | `mise run restore` |
| Build | `mise run build` |
| Test | `mise run test` |
| Format | `mise run format` |
| Analyzer gate | `mise run analyzer-gate` |
| Run MonoGame host | `mise run run` |
| Run MonoGame WebGL2 head | `mise run run-monogame-web` |
| Publish MonoGame WebGL2 head | `mise run publish-monogame-web` |
| Run Avalonia host | `mise run run-avalonia` |
| Avalonia desktop-head benchmarks | `mise run benchmarks-avalonia` |
| MonoGame desktop-head benchmarks | `mise run benchmarks-monogame` |

Run the desktop-head benchmarks (local Release runs only; pass BenchmarkDotNet arguments or suite flags after `--`, default/`--render` run the smoke suite) when working on UI or rendering performance in the Avalonia or MonoGame heads.

Repo-managed CLI tools (`uv`, used by the Serena tasks, and `gh`, used for GitHub operations) are pinned in `mise.toml`. The .NET SDK is pinned in `global.json`, not in `mise.toml`. Node.js 22.20.0 or later is a local prerequisite for `mise run install-skills` (`npx`) and `install-opencode` (`npm`); it is not managed by `mise`.

## Skills

Repo-local skills live in `skills/` and are installed to `.agents/skills` and `.claude/skills` with `mise run install-skills`; the generated install outputs and `skills-lock.json` are ignored. Consult `sanet-mvvm` before changing view models, commands, or navigation in `Vovachka.Presentation`, and `generate-unit-tests` before adding tests. OpenCode-native skills live under `.opencode/skills/`.

## Analyzer gate

`mise run analyzer-gate` runs the diff-scoped gate over the C# files changed against `origin/main` (override with `ANALYZER_BASE`, or pass files after `--`). The reusable libraries run both `dotnet format analyzers` and `dotnet format style`; the shared renderer projects run only the style pass. Rule severities live in `.editorconfig`, the code-metric thresholds in `CodeMetricsConfig.txt`, and the narrow allowlist in `tools/analyzer-gate/exclusions.txt`. The gate is zero-tolerance: fix findings, do not add `#pragma warning disable`, `[SuppressMessage]`, or allowlist entries for new code.

## Working with the legacy references

- `references/Old` is the 1998 VB6 project: forms, modules, images, audio, and data. Use it to understand behaviour and recover content.
- `references/MG` is the 2015 XNA/MonoGame attempt: a small playable slice, scene XML, and content. It may be useful for assets and data, but not as an architectural template.
- When extracting content, copy it into a new location and keep the legacy files untouched. Do not port old code mechanically.
