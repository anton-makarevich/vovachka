using Sanet.Vovachka.Presentation.Tests.Fixtures;

namespace Sanet.Vovachka.Presentation.Tests;

public class MenuViewModelTests
{
    [Fact]
    public void Close_WhenClosed_IsRejected()
    {
        var game = TestGameFactory.CreateCustomGame();

        var outcome = game.Menu.Close();

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("menu is not open");
        game.Menu.IsOpen.ShouldBeFalse();
    }

    [Fact]
    public void Open_WhenAlreadyOpen_IsRejectedWithoutStackingPause()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Menu.Open();

        var outcome = game.Menu.Open();
        game.Menu.Close();

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("menu is already open");
        game.Menu.IsOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void Toggle_WhenClosedThenOpen_OpensAndClosesMenu()
    {
        var game = TestGameFactory.CreateCustomGame();

        var opened = game.Menu.Toggle();
        var openState = game.Menu.IsOpen;
        var closed = game.Menu.Toggle();

        opened.Accepted.ShouldBeTrue();
        openState.ShouldBeTrue();
        closed.Accepted.ShouldBeTrue();
        game.Menu.IsOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void ToggleMenuCommand_WhenExecuted_TogglesMenuOpenState()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.ToggleMenuCommand.Execute(null);
        var opened = game.Menu.IsOpen;
        game.ToggleMenuCommand.Execute(null);

        opened.ShouldBeTrue();
        game.Menu.IsOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void OnSessionReplaced_WhenMenuOpen_ResetsMenuAndPause()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Menu.Open();
        game.Menu.IsOpen.ShouldBeTrue();

        game.Quest.NewGame();
        game.OnSessionReplaced();

        game.Menu.IsOpen.ShouldBeFalse();
        game.IsPaused.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }
}
