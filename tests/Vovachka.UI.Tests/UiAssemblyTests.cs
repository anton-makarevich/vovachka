using Sanet.Vovachka.UI;

namespace Sanet.Vovachka.UI.Tests;

public class UiAssemblyTests
{
    [Fact]
    public void UiAssembly_ReferencesDoNotIncludeEngineGameRenderersOrAvalonia()
    {
        var references = typeof(UiShell).Assembly
            .GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .OfType<string>()
            .ToList();

        references.ShouldNotContain("Sanet.Quest");
        references.ShouldNotContain("Vovachka.Game");
        references.ShouldNotContain("Vovachka.Localization");
        references.ShouldNotContain("Sanet.Localization");
        references.ShouldNotContain("MonoGame.Framework");
        references.ShouldNotContain("Avalonia");
        references.ShouldContain("Vovachka.Presentation");
        references.ShouldContain("GumCommon");
    }
}
