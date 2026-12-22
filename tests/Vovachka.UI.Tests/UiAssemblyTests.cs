using Sanet.MVVM.Views.Gum;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Screens;

namespace Sanet.Vovachka.UI.Tests;

public class UiAssemblyTests
{
    [Fact]
    public void UiAssembly_ReferencesDoNotIncludeEngineGameRenderersOrAvalonia()
    {
        var references = typeof(GameScreen).Assembly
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
        references.ShouldNotContain("Sanet.MVVM.Navigation.Gum");
        references.ShouldNotContain("Sanet.MVVM.Views.Avalonia");
        references.ShouldNotContain("Sanet.MVVM.Navigation.Avalonia");
        references.ShouldNotContain("Sanet.MVVM.DI.Avalonia");
        references.ShouldContain("Vovachka.Presentation");
        references.ShouldContain("GumCommon");
        references.ShouldContain("Sanet.MVVM.Views.Gum");
    }

    [Fact]
    public void Screens_ShouldHostViewModelsThroughGumBaseViewsWithParameterlessConstructors()
    {
        typeof(MainMenuScreen).BaseType.ShouldBe(typeof(BaseView<MainMenuViewModel>));
        typeof(GameScreen).BaseType.ShouldBe(typeof(BaseView<GameViewModel>));
        typeof(IGumViewLifecycle).IsAssignableFrom(typeof(MainMenuScreen)).ShouldBeTrue();
        typeof(IGumViewLifecycle).IsAssignableFrom(typeof(GameScreen)).ShouldBeTrue();
        typeof(MainMenuScreen).GetConstructor(Type.EmptyTypes).ShouldNotBeNull();
        typeof(GameScreen).GetConstructor(Type.EmptyTypes).ShouldNotBeNull();
    }
}
