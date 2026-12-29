using Sanet.MVVM.Core.Services;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class GameOverBinderTests
{
    [Fact]
    public void Attach_ProjectsHiddenStateAndLocalizedLabels()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IGameOverVisual>();
        using var sut = new GameOverBinder(game.GameOver, visual);

        sut.Attach();

        visual.Received(1).SetVisible(false);
        visual.Received(1).SetLabels(new GameOverLabels(
            "loc:ui.gameover.title",
            string.Empty,
            "loc:ui.gameover.load",
            "loc:ui.gameover.main-menu",
            "loc:ui.gameover.exit"));
    }

    [Fact]
    public void Attach_WhenAlreadyAttached_DoesNotDuplicateSubscriptions()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IGameOverVisual>();
        using var sut = new GameOverBinder(game.GameOver, visual);
        sut.Attach();
        sut.Attach();
        visual.ClearReceivedCalls();

        TestUiFactory.EndWithSuicide(game);
        visual.LoadClicked += Raise.Event<Action>();

        visual.Received(1).SetVisible(true);
        game.SaveLoad.IsOpen.ShouldBeTrue();
    }

    [Fact]
    public void FailureEnding_ShowsOverlayWithReason()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IGameOverVisual>();
        using var sut = new GameOverBinder(game.GameOver, visual);
        sut.Attach();
        visual.ClearReceivedCalls();

        TestUiFactory.EndWithSuicide(game);

        visual.Received(1).SetVisible(true);
        visual.Received().SetLabels(Arg.Is<GameOverLabels>(labels =>
            labels.Title == "loc:ui.gameover.title" &&
            labels.Reason == "loc:self.hammer.death" &&
            labels.Load == "loc:ui.gameover.load" &&
            labels.MainMenu == "loc:ui.gameover.main-menu" &&
            labels.Exit == "loc:ui.gameover.exit"));
    }

    [Fact]
    public void LoadClicked_OpensSaveLoadOverlay()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IGameOverVisual>();
        using var sut = new GameOverBinder(game.GameOver, visual);
        sut.Attach();
        TestUiFactory.EndWithSuicide(game);

        visual.LoadClicked += Raise.Event<Action>();

        game.SaveLoad.IsOpen.ShouldBeTrue();
        game.SaveLoad.IsLoadOnly.ShouldBeTrue();
    }

    [Fact]
    public async Task MainMenuClicked_NavigatesToMainMenu()
    {
        var localization = TestUiFactory.CreateLocalization();
        var game = TestUiFactory.CreateGame(localization);
        var navigation = Substitute.For<INavigationService>();
        var mainMenu = new MainMenuViewModel(game.Quest, localization);
        var navigated = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        navigation.GetNewViewModelAsync<MainMenuViewModel>()
            .Returns(Task.FromResult<MainMenuViewModel?>(mainMenu));
        navigation.NavigateToViewModelAsync(Arg.Any<MainMenuViewModel>())
            .Returns(call =>
            {
                navigated.TrySetResult();
                return Task.CompletedTask;
            });
        game.SetNavigationService(navigation);
        var visual = Substitute.For<IGameOverVisual>();
        using var sut = new GameOverBinder(game.GameOver, visual);
        sut.Attach();
        TestUiFactory.EndWithSuicide(game);

        visual.MainMenuClicked += Raise.Event<Action>();
        await navigated.Task;

        await navigation.Received(1).NavigateToViewModelAsync(mainMenu);
    }

    [Fact]
    public void ExitClicked_RequestsApplicationExit()
    {
        var exit = Substitute.For<IApplicationExitService>();
        var game = TestUiFactory.CreateGame(applicationExit: exit);
        var visual = Substitute.For<IGameOverVisual>();
        using var sut = new GameOverBinder(game.GameOver, visual);
        sut.Attach();
        TestUiFactory.EndWithSuicide(game);

        visual.ExitClicked += Raise.Event<Action>();

        exit.Received(1).RequestExit();
    }

    [Fact]
    public void Detach_StopsGameOverSubscriptionsAndVisualInput()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IGameOverVisual>();
        using var sut = new GameOverBinder(game.GameOver, visual);
        sut.Attach();
        sut.Detach();
        visual.ClearReceivedCalls();

        TestUiFactory.EndWithSuicide(game);
        visual.LoadClicked += Raise.Event<Action>();

        visual.DidNotReceive().SetVisible(Arg.Any<bool>());
        game.SaveLoad.IsOpen.ShouldBeFalse();
    }
}
