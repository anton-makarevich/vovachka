# AGENTS.md — Tests

Guidance for AI coding agents working in `tests/`.

## Test stack (mandatory)

All test projects use exactly this stack:

| Concern | Tool | Package |
| --- | --- | --- |
| Test framework | xUnit.net v3 | `xunit.v3.mtp-off` |
| Assertions | Shouldly | `Shouldly` |
| Test doubles | NSubstitute | `NSubstitute` |

Do not introduce Moq, FluentAssertions, NUnit, MSTest, or xUnit v2. The shared package references, the `net11.0` target, `OutputType=Exe`, and the global `Xunit`/`NSubstitute`/`Shouldly` usings live in [`Directory.Build.props`](Directory.Build.props); do not repeat them in individual test projects.

## Rules

1. One test project per testable `src/` project, named `<ProjectName>.Tests` (`src/Sanet.Quest` → `tests/Sanet.Quest.Tests`).
2. Platform heads (`Vovachka.<Renderer>.<Platform>`, for example `Vovachka.Monogame.Desktop`) are composition roots and platform adapters; keep them thin and do not add unit test projects for them. The shared `Vovachka.<Renderer>` project is also a composition/bootstrap project and is not unit-tested.
3. Use NSubstitute (`Substitute.For<T>()`) for collaborators and Shouldly (`ShouldBe`, `ShouldThrow`, ...) for assertions. Do not hand-roll mocks or use `Assert.Equal` for value comparisons when Shouldly has a direct equivalent.
4. Test engine, game, presentation, and UI logic only. Do not test framework or third-party behaviour.
5. Keep tests deterministic: no sleeps, no real files, no network, no clock or registry access. Inject abstractions instead. Architecture tests are the scoped exception when they must read built production assemblies, repository source files, or project files, or stage temporary assembly copies.
6. Follow arrange/act/assert in that order, one logical behaviour per test, descriptive names in the form `Method_Scenario_ExpectedResult`.
7. When adding a test project, also add it to `Vovachka.slnx` and to the path filters of the matching `.github/workflows/*.yml`. Benchmark projects are local developer tooling and do not need a CI workflow.
8. Do not add a test project without a corresponding `src/` project. Architecture tests and Benchmarks are the exception: they live in the dedicated projects. Architecture tests enforce the layer and anti-corruption boundaries across the production assemblies. `*.Benchmarks` projects are not xUnit test projects, do not inherit the test stack (they are conditioned out in `tests/Directory.Build.props` with `IsTestProject=false`), and reference only the desktop heads they benchmark. They run locally in Release through the mise benchmark tasks, not through `dotnet test`.

## Commands

| Task | Command |
| --- | --- |
| Run all tests | `mise run test` |
| Run one project | `dotnet test tests/<Project>.Tests/<Project>.Tests.csproj` |
| Run Avalonia desktop-head benchmarks | `mise run benchmarks-avalonia` |
| Run MonoGame desktop-head benchmarks | `mise run benchmarks-monogame` |
