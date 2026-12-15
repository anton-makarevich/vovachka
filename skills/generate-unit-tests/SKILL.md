---
name: generate-unit-tests
description: "Generate xUnit.net v3 unit tests following Vovachka's established conventions for a given C# source file, covering untested public methods using NSubstitute for mocks and Shouldly for assertions. Use this skill whenever the user asks to add tests, generate unit tests, write test coverage, or create a test file for a C# class in this repository — even if they just say \"add tests for this\" or \"what needs test coverage\". Follows tests/AGENTS.md and tests/Directory.Build.props."
---

# Generate Unit Tests

Generate xUnit.net v3 tests following Vovachka's established patterns for a given file,
covering untested public methods using NSubstitute for mocks and Shouldly for assertions.
The stack and rules are mandated by `tests/AGENTS.md` and enforced in
`tests/Directory.Build.props`.

## Context Validation Checkpoints

- Is the source file path provided and accessible?
- Does the target class have public methods that need testing?
- Are there existing tests for this class to avoid duplication?
- Are dependencies identifiable for mocking with NSubstitute?
- Is the target project testable, and is the test project location known?
  - Testable libraries: `Sanet.Quest`, `Vovachka.Game`, `Vovachka.Localization`,
    `Vovachka.Presentation`, `Vovachka.UI`.
  - Do **not** add unit test projects for platform heads
    (`Vovachka.<Renderer>.<Platform>`) or shared renderer/bootstrap projects
    (`Vovachka.Monogame`, `Vovachka.Avalonia`).
- If any checkpoint cannot be resolved with confidence, stop and ask the user for
  clarification before generating or modifying tests.

## Implementation Steps

### Step 1: Analyze Source File

Read the source file to identify the class name, namespace, public methods, and dependencies.
Determine which methods need test coverage based on the optional method name parameter.
Respect layer boundaries when deciding what is worth testing: test engine, game,
presentation, and UI logic, not framework or third-party behaviour.

### Step 2: Check Existing Tests

Search for existing test files matching the pattern `*Tests.cs` for the target class. Identify
which public methods are already tested to avoid duplication. Keep one test class in one
separate file per class under test.

### Step 3: Determine Test File Location

Locate the matching test project — one test project per testable `src/` project, named
`<ProjectName>.Tests`:

| Source project | Test project |
| --- | --- |
| `src/Sanet.Quest` | `tests/Sanet.Quest.Tests` |
| `src/Vovachka.Game` | `tests/Vovachka.Game.Tests` |
| `src/Vovachka.Localization` | `tests/Vovachka.Localization.Tests` |
| `src/Vovachka.Presentation` | `tests/Vovachka.Presentation.Tests` |
| `src/Vovachka.UI` | `tests/Vovachka.UI.Tests` |

Test classes live under the matching `RootNamespace` (for example
`Sanet.Vovachka.Presentation.Tests`), use file-scoped namespaces, and follow the
one-public-type-per-file convention. Tests are standalone executables
(`OutputType=Exe`, xUnit v3); they can be run with `mise run test`,
`dotnet test tests/<Project>.Tests/<Project>.Tests.csproj`, or
`dotnet run --project tests/<Project>.Tests`. Only if you add a new test project, also add it
to `Vovachka.slnx` and the path filters of the matching `.github/workflows/*.yml`.

### Step 4: Generate Test Class Structure

Create the test class with proper naming (`<ClassName>Tests`), namespace matching the test
project structure, and a `_sut` field for the system under test.
Always use a single test class in a separate file for each class under test.

```csharp
namespace Sanet.Vovachka.Game.Tests;

public class SceneManagerTests
{
    private readonly SceneManager _sut;
    private readonly ISceneLoader _sceneLoader = Substitute.For<ISceneLoader>();
    private readonly IEventLog _eventLog = Substitute.For<IEventLog>();

    public SceneManagerTests()
    {
        _sut = new SceneManager(_sceneLoader, _eventLog);
    }
}
```

### Step 5: Generate Test Methods

For each untested public method, generate test methods using the arrange-act-assert pattern
with descriptive underscore-separated names in the form `Method_Scenario_ExpectedResult`.
Use one logical behaviour per test and keep tests deterministic: no sleeps, no real files, no
network, and no clock or registry access — inject abstractions instead and assert with
Shouldly (`ShouldBe`, `ShouldBeTrue`, `ShouldThrow`, ...) rather than `Assert.Equal` for
value comparisons.

```csharp
[Fact]
public void Advance_WhenNextSceneExists_ReturnsNextScene()
{
    // Arrange
    var nextScene = new Scene("hall");
    _sceneLoader.Load("hall").Returns(nextScene);

    // Act
    var result = _sut.Advance();

    // Assert
    result.ShouldBe(nextScene);
}
```

### Step 6: Add Parameterized Tests Where Applicable

For methods with multiple input scenarios, use `[Theory]` and `[InlineData]` for
parameterized testing.

```csharp
[Theory]
[InlineData("open", true)]
[InlineData("locked", false)]
public void IsVerbAvailable_WithInventoryState_ReturnsExpectedResult(string verb, bool expected)
{
    var result = _sut.IsVerbAvailable(verb);
    result.ShouldBe(expected);
}
```

### Step 7: Usings and Constructor

`Xunit`, `NSubstitute`, and `Shouldly` are already global usings from
`tests/Directory.Build.props`; do not repeat them in test files or individual test project
files. Add only the using directives needed for the source types under test (or rely on
project references/namespaces as appropriate). Implement the constructor with dependency
initialization (or initialize fields inline), keeping collaborators as NSubstitute
substitutes.

### Step 8: Write or Update Test File

Create the new test file in the matching test project and ensure proper formatting and
organization. If file location, class mapping, or coverage status is ambiguous, request
clarification first.

## Common Patterns

1. Use NSubstitute (`Substitute.For<T>()`) for collaborators. Configure return values with
   `.Returns(...)` and verify interactions with `.Received(...)`; do not hand-roll mocks or
   introduce Moq, FluentAssertions, NUnit, MSTest, or xUnit v2.
2. When a production call returns a boolean success flag, assert the successful result
   explicitly with Shouldly (`ShouldBeTrue()`) so silent failures are caught.
3. Prefer testing platform-neutral presentation logic in `tests/Vovachka.Presentation.Tests`
   rather than host/view code. View models there can be tested with NSubstitute collaborators
   and Shouldly assertions without any Avalonia, Gum, or MonoGame dependencies.
4. Verify the tests with the narrowest command, for example:
   `dotnet test tests/<Project>.Tests/<Project>.Tests.csproj`.
