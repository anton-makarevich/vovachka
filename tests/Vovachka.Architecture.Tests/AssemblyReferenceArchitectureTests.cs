using System.Reflection;
using Shouldly;

namespace Sanet.Vovachka.Architecture.Tests;

/// <summary>
/// Assembly-metadata rules for the allowed reference graph. These complement the type-level
/// ArchUnitNET rules and remain meaningful while the scaffolded production assemblies are empty.
/// </summary>
public class AssemblyReferenceArchitectureTests
{
    private static readonly string[] BclExactNames =
    [
        "System",
        "netstandard",
        "mscorlib",
        "Microsoft.CSharp"
    ];

    private static readonly string[] BclPrefixes = ["System."];

    private static readonly string[] SharedLayerNames =
    [
        "Sanet.Quest",
        "Vovachka.Game",
        "Vovachka.Localization",
        "Vovachka.Presentation",
        "Vovachka.UI"
    ];

    [Fact]
    public void SanetQuest_ShouldReferenceOnlyBclAndApprovedLeafAssemblies()
    {
        var unexpected = GetUnexpectedReferences(
            ArchitectureSetup.EngineAssembly,
            allowedExact: [],
            allowedPrefixes: []);

        unexpected.ShouldBeEmpty(
            "Sanet.Quest must not reference Vovachka, UI, renderer, MVVM, or localization assemblies. " +
            $"Unexpected references: {string.Join(", ", unexpected)}");
    }

    [Fact]
    public void VovachkaGame_ShouldReferenceOnlyEngineLocalizationAndBcl()
    {
        var unexpected = GetUnexpectedReferences(
            ArchitectureSetup.GameAssembly,
            allowedExact: ["Sanet.Quest", "Vovachka.Localization"],
            allowedPrefixes: []);

        unexpected.ShouldBeEmpty(
            "Vovachka.Game may reference only Sanet.Quest, Vovachka.Localization, and the BCL. " +
            $"Unexpected references: {string.Join(", ", unexpected)}");
    }

    [Fact]
    public void VovachkaLocalization_ShouldReferenceOnlySanetLocalizationAndBcl()
    {
        var unexpected = GetUnexpectedReferences(
            ArchitectureSetup.LocalizationAssembly,
            allowedExact: ["Sanet.Localization"],
            allowedPrefixes: []);

        unexpected.ShouldBeEmpty(
            "Vovachka.Localization may reference only Sanet.Localization and the BCL. " +
            $"Unexpected references: {string.Join(", ", unexpected)}");
    }

    [Fact]
    public void VovachkaPresentation_ShouldReferenceOnlyAllowedLayersMvvmCoreAndBcl()
    {
        var unexpected = GetUnexpectedReferences(
            ArchitectureSetup.PresentationAssembly,
            allowedExact:
            [
                "Sanet.MVVM.Core",
                "AsyncAwaitBestPractices.MVVM",
                "Sanet.Localization",
                "Sanet.Quest",
                "Vovachka.Game",
                "Vovachka.Localization"
            ],
            allowedPrefixes: []);

        unexpected.ShouldBeEmpty(
            "Vovachka.Presentation may reference only Sanet.MVVM.Core (and its AsyncAwaitBestPractices.MVVM " +
            "dependency), the lower layers (including Sanet.Localization through the localization contract), " +
            "and the BCL; Gum, MonoGame, Avalonia, and Avalonia-specific Sanet.MVVM packages are forbidden. " +
            $"Unexpected references: {string.Join(", ", unexpected)}");
    }

    [Fact]
    public void VovachkaUi_ShouldReferenceOnlyPresentationLocalizationMvvmCoreGumAndBcl()
    {
        var unexpected = GetUnexpectedReferences(
            ArchitectureSetup.UiAssembly,
            allowedExact:
            [
                "Vovachka.Presentation",
                "Vovachka.Localization",
                "Sanet.MVVM.Core",
                "Sanet.MVVM.Views.Gum",
                "AsyncAwaitBestPractices.MVVM"
            ],
            allowedPrefixes: ["Gum"]);

        unexpected.ShouldBeEmpty(
            "Vovachka.UI may reference only Vovachka.Presentation, Vovachka.Localization, Sanet.MVVM.Core, " +
            "Sanet.MVVM.Views.Gum, Gum, and the BCL; MonoGame, XNA, Avalonia, Game, Engine, and " +
            "Sanet.MVVM.Navigation.Gum are forbidden. " +
            $"Unexpected references: {string.Join(", ", unexpected)}");
    }

    [Fact]
    public void VovachkaMonogame_ShouldReferenceOnlyDownwardLayersMonogameStackGumMvvmAndBcl()
    {
        var unexpected = GetUnexpectedReferences(
            ArchitectureSetup.MonogameAssembly,
            allowedExact: SharedLayerNames,
            allowedPrefixes: ["MonoGame", "Microsoft.Xna", "Gum", "Sanet.MVVM"]);

        unexpected.ShouldBeEmpty(
            "The shared MonoGame renderer may reference only the lower layers, the MonoGame/Gum/Sanet.MVVM stacks, " +
            "and the BCL; it must not reference Avalonia or platform heads. " +
            $"Unexpected references: {string.Join(", ", unexpected)}");
    }

    [Fact]
    public void VovachkaAvalonia_ShouldReferenceOnlyDownwardLayersAvaloniaStackGumMvvmAndBcl()
    {
        var unexpected = GetUnexpectedReferences(
            ArchitectureSetup.AvaloniaRendererAssembly,
            allowedExact: SharedLayerNames,
            allowedPrefixes: ["Avalonia", "Gum", "Sanet.MVVM"]);

        unexpected.ShouldBeEmpty(
            "The shared Avalonia renderer may reference only the lower layers, the Avalonia/Gum/Sanet.MVVM stacks, " +
            "and the BCL; it must not reference MonoGame or platform heads. " +
            $"Unexpected references: {string.Join(", ", unexpected)}");
    }

    private static List<string> GetUnexpectedReferences(
        Assembly assembly,
        IEnumerable<string> allowedExact,
        IEnumerable<string> allowedPrefixes)
    {
        var exact = allowedExact.ToHashSet(StringComparer.Ordinal);
        var prefixes = allowedPrefixes.ToArray();

        return assembly.GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .OfType<string>()
            .Where(name => !IsBcl(name))
            .Where(name => !exact.Contains(name))
            .Where(name => !prefixes.Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal)))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();
    }

    private static bool IsBcl(string assemblyName) =>
        BclExactNames.Any(name => string.Equals(name, assemblyName, StringComparison.Ordinal)) ||
        BclPrefixes.Any(prefix => assemblyName.StartsWith(prefix, StringComparison.Ordinal));
}
