using ArchUnitNET.Fluent;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using ArchModel = ArchUnitNET.Domain.Architecture;

namespace Sanet.Vovachka.Architecture.Tests;

/// <summary>
/// Deterministic architecture rules for the Vovachka layer graph:
/// Renderers -> UI -> Presentation -> Game -> Engine, with Localization as a leaf support layer.
/// See README.md and docs/architecture/engine-game-responsibility-split.md.
/// </summary>
public class LayerArchitectureTests
{
    private static readonly ArchModel Architecture = ArchitectureSetup.Architecture;

    [Fact]
    public void Engine_ShouldNotDependOnAnyVovachkaOrFrameworkLayer()
    {
        var rule = Types().That()
            .Are(ArchitectureSetup.EngineLayer)
            .Should().NotDependOnAny(ArchitectureSetup.GameLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.LocalizationLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.PresentationLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.UiLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.RendererLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.MvvmCoreLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.SanetLocalizationLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.AvaloniaLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.MonoGameLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.GumLayer)
            .Because("Sanet.Quest is the reusable L1 engine and must not know about Vovachka or any UI framework")
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void Game_ShouldNotDependOnPresentationUiRenderersOrFrameworks()
    {
        var rule = Types().That()
            .Are(ArchitectureSetup.GameLayer)
            .Should().NotDependOnAny(ArchitectureSetup.LocalizationLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.PresentationLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.UiLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.RendererLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.MvvmCoreLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.SanetLocalizationLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.AvaloniaLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.MonoGameLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.GumLayer)
            .Because("Vovachka.Game depends only on Sanet.Quest and must stay free of UI, rendering, and MVVM dependencies")
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void Localization_ShouldNotDependOnVovachkaOrUiFrameworks()
    {
        var rule = Types().That()
            .Are(ArchitectureSetup.LocalizationLayer)
            .Should().NotDependOnAny(ArchitectureSetup.EngineLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.GameLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.PresentationLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.UiLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.RendererLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.MvvmCoreLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.AvaloniaLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.MonoGameLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.GumLayer)
            .Because("Vovachka.Localization is a leaf support project that wraps Sanet.Localization only")
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void Presentation_ShouldNotDependOnUiRenderersOrUiFrameworks()
    {
        var rule = Types().That()
            .Are(ArchitectureSetup.PresentationLayer)
            .Should().NotDependOnAny(ArchitectureSetup.UiLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.RendererLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.AvaloniaLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.MonoGameLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.GumLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.MvvmNonCoreLayer)
            .Because("Presentation must stay platform-neutral and use Sanet.MVVM.Core only")
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void Ui_ShouldNotDependOnLowerLayersOrRenderers()
    {
        var rule = Types().That()
            .Are(ArchitectureSetup.UiLayer)
            .Should().NotDependOnAny(ArchitectureSetup.EngineLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.GameLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.LocalizationLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.RendererLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.AvaloniaLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.MonoGameLayer)
            .Because("Vovachka.UI is Gum layout and view-model bindings only and must not depend on the renderers")
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void Renderers_ShouldNotDependOnEachOtherOrSwapFrameworks()
    {
        var monogame = Types().That()
            .Are(ArchitectureSetup.MonogameRendererLayer)
            .Should().NotDependOnAny(ArchitectureSetup.AvaloniaRendererLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.AvaloniaLayer)
            .Because("the MonoGame renderer must not depend on the Avalonia renderer or Avalonia")
            .WithoutRequiringPositiveResults();

        var avalonia = Types().That()
            .Are(ArchitectureSetup.AvaloniaRendererLayer)
            .Should().NotDependOnAny(ArchitectureSetup.MonogameRendererLayer)
            .AndShould().NotDependOnAny(ArchitectureSetup.MonoGameLayer)
            .Because("the Avalonia renderer must not depend on the MonoGame renderer or MonoGame")
            .WithoutRequiringPositiveResults();

        IArchRule combined = monogame.And(avalonia);
        combined.Check(Architecture);
    }

    [Fact]
    public void DependencyDirection_IsOneWay_DownwardThroughLayers()
    {
        var engine = Types().That()
            .Are(ArchitectureSetup.EngineLayer)
            .Should().NotDependOnAny(ArchitectureSetup.GameLayer)
            .Because("Sanet.Quest is below Vovachka.Game")
            .WithoutRequiringPositiveResults();

        var game = Types().That()
            .Are(ArchitectureSetup.GameLayer)
            .Should().NotDependOnAny(ArchitectureSetup.PresentationLayer)
            .Because("Vovachka.Game is below Vovachka.Presentation")
            .WithoutRequiringPositiveResults();

        var presentation = Types().That()
            .Are(ArchitectureSetup.PresentationLayer)
            .Should().NotDependOnAny(ArchitectureSetup.UiLayer)
            .Because("Vovachka.Presentation is below Vovachka.UI")
            .WithoutRequiringPositiveResults();

        var ui = Types().That()
            .Are(ArchitectureSetup.UiLayer)
            .Should().NotDependOnAny(ArchitectureSetup.RendererLayer)
            .Because("Vovachka.UI is below the shared renderers")
            .WithoutRequiringPositiveResults();

        IArchRule combined = engine.And(game).And(presentation).And(ui);
        combined.Check(Architecture);
    }
}
