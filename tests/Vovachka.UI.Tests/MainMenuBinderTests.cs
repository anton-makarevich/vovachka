using Sanet.MVVM.Core.Services;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class MainMenuBinderTests
{
    [Fact]
    public void Attach_ProjectsLabelsAndStatus()
    {
        var menu = TestUiFactory.CreateMainMenu();
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(menu, visual);

        sut.Attach();

        visual.Received(1).SetLabels(new MainMenuLabels(
            "loc:ui.mainmenu.title",
            "loc:ui.mainmenu.new-game",
            "loc:ui.mainmenu.continue",
            "loc:ui.mainmenu.settings"));
        visual.Received(1).SetStatus(null, false);
    }

    [Fact]
    public async Task VisualNewGameClick_InvokesCommandAndNavigates()
    {
        var navigation = Substitute.For<INavigationService>();
        var created = TestUiFactory.CreateGame();
        var navigated = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(Task.FromResult<GameViewModel?>(created));
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(call =>
            {
                navigated.TrySetResult();
                return Task.CompletedTask;
            });
        var menu = TestUiFactory.CreateMainMenu(navigation: navigation);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(menu, visual);
        sut.Attach();

        visual.NewGameClicked += Raise.Event<Action>();
        await navigated.Task;

        await navigation.Received(1).NavigateToViewModelAsync(created);
    }

    [Fact]
    public async Task VisualContinueClick_WithSavedGame_NavigatesToGame()
    {
        var store = new InMemorySaveStore();
        var writer = TestUiFactory.CreateGame(store: store.Store);
        await writer.SaveLoad.SaveAsync("slot-1");
        var navigation = Substitute.For<INavigationService>();
        var created = TestUiFactory.CreateGame(store: store.Store);
        var navigated = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(Task.FromResult<GameViewModel?>(created));
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(_ =>
            {
                navigated.TrySetResult();
                return Task.CompletedTask;
            });
        var menu = TestUiFactory.CreateMainMenu(store: store.Store, navigation: navigation);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(menu, visual);
        sut.Attach();

        visual.ContinueClicked += Raise.Event<Action>();
        await navigated.Task;

        await navigation.Received(1).NavigateToViewModelAsync(created);
    }

    [Fact]
    public void SettingsClick_OpensSettingsAndBlocksMenuNavigation()
    {
        var navigation = Substitute.For<INavigationService>();
        var menu = TestUiFactory.CreateMainMenu(navigation: navigation);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(menu, visual);
        sut.Attach();

        visual.SettingsClicked += Raise.Event<Action>();
        visual.NewGameClicked += Raise.Event<Action>();
        visual.ContinueClicked += Raise.Event<Action>();

        menu.Settings.IsOpen.ShouldBeTrue();
        navigation.DidNotReceive().GetNewViewModelAsync<GameViewModel>();
    }

    [Fact]
    public async Task ContinueAsync_WhenNoSave_ReportsStatusWithoutNavigating()
    {
        var navigation = Substitute.For<INavigationService>();
        var menu = TestUiFactory.CreateMainMenu(navigation: navigation);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(menu, visual);
        sut.Attach();

        var succeeded = await sut.ContinueAsync();

        succeeded.ShouldBeFalse();
        sut.IsContinuing.ShouldBeFalse();
        menu.StatusMessage.ShouldBe("loc:ui.continue.no-save");
        visual.Received().SetStatus("loc:ui.continue.no-save", true);
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public async Task ContinueAsync_WhenSavedGameExists_NavigatesThroughViewModel()
    {
        var store = new InMemorySaveStore();
        var writer = TestUiFactory.CreateGame(store: store.Store);
        await writer.SaveLoad.SaveAsync("slot-1");
        var navigation = Substitute.For<INavigationService>();
        var created = TestUiFactory.CreateGame(store: store.Store);
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(Task.FromResult<GameViewModel?>(created));
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = TestUiFactory.CreateMainMenu(store: store.Store, navigation: navigation);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(menu, visual);
        sut.Attach();

        var succeeded = await sut.ContinueAsync();

        succeeded.ShouldBeTrue();
        menu.StatusMessage.ShouldBeNull();
        await navigation.Received(1).NavigateToViewModelAsync(created);
    }
}
