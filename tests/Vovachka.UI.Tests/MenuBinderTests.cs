using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class MenuBinderTests
{
    [Fact]
    public void OpenAndResume_UpdateVisibilityAndLabels()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IMenuVisual>();
        using var sut = new MenuBinder(game, visual);
        sut.Attach();

        visual.Received(1).SetVisible(false);
        visual.Received(1).SetLabels(new MenuLabels(
            "loc:ui.menu.title",
            "loc:ui.menu.resume",
            "loc:ui.menu.save-load",
            "loc:ui.menu.settings"));
        visual.ClearReceivedCalls();

        game.OpenMenuCommand.Execute(null);
        visual.Received(1).SetVisible(true);

        visual.ResumeClicked += Raise.Event<Action>();

        game.IsMenuOpen.ShouldBeFalse();
        visual.Received(1).SetVisible(false);
    }

    [Fact]
    public void SaveLoadClick_ClosesMenuAndOpensSaveLoadOverlay()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IMenuVisual>();
        using var sut = new MenuBinder(game, visual);
        sut.Attach();
        game.OpenMenuCommand.Execute(null);

        visual.SaveLoadClicked += Raise.Event<Action>();

        game.IsMenuOpen.ShouldBeFalse();
        game.SaveLoad.IsOpen.ShouldBeTrue();
    }

    [Fact]
    public void SettingsClick_OpensSettingsAndHidesMenuOverlayWhilePauseRemains()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IMenuVisual>();
        using var sut = new MenuBinder(game, visual);
        sut.Attach();
        game.OpenMenuCommand.Execute(null);
        visual.ClearReceivedCalls();

        visual.SettingsClicked += Raise.Event<Action>();

        game.Settings.IsOpen.ShouldBeTrue();
        game.IsMenuOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
        visual.Received(1).SetVisible(false);
    }

    [Fact]
    public void Detach_StopsMenuSubscriptionsAndVisualInput()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IMenuVisual>();
        using var sut = new MenuBinder(game, visual);
        sut.Attach();
        sut.Detach();
        visual.ClearReceivedCalls();

        game.OpenMenu();
        visual.ResumeClicked += Raise.Event<Action>();

        visual.DidNotReceive().SetVisible(Arg.Any<bool>());
        game.IsMenuOpen.ShouldBeTrue();
    }
}
