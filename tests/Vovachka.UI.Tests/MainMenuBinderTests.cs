using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class MainMenuBinderTests
{
    [Fact]
    public void Attach_ProjectsLabelsAndStatus()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(game, visual);

        sut.Attach();

        visual.Received(1).SetLabels(new MainMenuLabels(
            "loc:ui.mainmenu.title",
            "loc:ui.mainmenu.new-game",
            "loc:ui.mainmenu.continue"));
        visual.Received(1).SetStatus(null, false);
    }

    [Fact]
    public void VisualNewGameClick_InvokesCommandAndRaisesGameStarted()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallBag(game);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(game, visual);
        var started = 0;
        sut.GameStarted += (_, _) => started++;
        sut.Attach();

        visual.NewGameClicked += Raise.Event<Action>();

        started.ShouldBe(1);
        game.Session.State.Flags.ShouldNotContain(Sanet.Vovachka.Game.Ids.Flags.BagAcquired);
    }

    [Fact]
    public void VisualContinueClick_RaisesGameStarted()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(game, visual);
        var started = 0;
        sut.GameStarted += (_, _) => started++;
        sut.Attach();

        visual.ContinueClicked += Raise.Event<Action>();

        started.ShouldBe(1);
    }
}
