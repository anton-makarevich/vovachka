using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using Shouldly;
using Assembly = System.Reflection.Assembly;
using ArchModel = ArchUnitNET.Domain.Architecture;

namespace Sanet.Vovachka.Architecture.Tests;

/// <summary>
/// Guards against rules passing vacuously because an assembly failed to load or a
/// predicate no longer matches anything.
/// </summary>
public class ArchitectureSetupTests
{
    private static readonly ArchModel Architecture = ArchitectureSetup.Architecture;

    [Fact]
    public void Architecture_ShouldContainEveryProductionAssembly()
    {
        var assemblies = Architecture.Assemblies.Select(assembly => assembly.Name).ToList();

        assemblies.ShouldContain(ArchitectureSetup.EngineAssembly.GetName().Name!);
        assemblies.ShouldContain(ArchitectureSetup.GameAssembly.GetName().Name!);
        assemblies.ShouldContain(ArchitectureSetup.LocalizationAssembly.GetName().Name!);
        assemblies.ShouldContain(ArchitectureSetup.PresentationAssembly.GetName().Name!);
        assemblies.ShouldContain(ArchitectureSetup.UiAssembly.GetName().Name!);
        assemblies.ShouldContain(ArchitectureSetup.MonogameAssembly.GetName().Name!);
        assemblies.ShouldContain(ArchitectureSetup.AvaloniaRendererAssembly.GetName().Name!);
    }

    [Fact]
    public void LayerProviders_ShouldMatchExactlyTheTypesInTheirAssemblies()
    {
        AssertLayerMatches("Engine", ArchitectureSetup.EngineAssembly, ArchitectureSetup.EngineLayer);
        AssertLayerMatches("Game", ArchitectureSetup.GameAssembly, ArchitectureSetup.GameLayer);
        AssertLayerMatches("Localization", ArchitectureSetup.LocalizationAssembly, ArchitectureSetup.LocalizationLayer);
        AssertLayerMatches("Presentation", ArchitectureSetup.PresentationAssembly, ArchitectureSetup.PresentationLayer);
        AssertLayerMatches("UI", ArchitectureSetup.UiAssembly, ArchitectureSetup.UiLayer);
        AssertLayerMatches("MonoGame renderer", ArchitectureSetup.MonogameAssembly, ArchitectureSetup.MonogameRendererLayer);
        AssertLayerMatches("Avalonia renderer", ArchitectureSetup.AvaloniaRendererAssembly, ArchitectureSetup.AvaloniaRendererLayer);
    }

    private static void AssertLayerMatches(
        string layerName,
        Assembly assembly,
        IObjectProvider<IType> layer)
    {
        var assemblyName = assembly.GetName().Name!;
        var expected = Architecture.Types
            .Where(type => type.Assembly.Name == assemblyName)
            .Select(type => type.FullName)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();
        var actual = layer.GetObjects(Architecture)
            .Select(type => type.FullName)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();

        actual.ShouldBe(expected, $"Layer '{layerName}' must match every type in {assemblyName}");
    }
}
