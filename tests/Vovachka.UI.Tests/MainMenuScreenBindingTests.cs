using Sanet.MVVM.Core.Services;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class MainMenuScreenBindingTests
{
    // Gum Forms controls require an initialized GumService, so screens cannot be constructed
    // headlessly. These tests verify binder lifecycle and simulate BaseView-driven view-model
    // AttachHandlers/DetachHandlers explicitly.
    [Fact]
    public void Attach_DoesNotAttachViewModelHandlers()
    {
        var translations = new Dictionary<string, string>
        {
            ["ui.mainmenu.new-game"] = "New-1"
        };
        var localization = TestUiFactory.CreateLocalization(translations);
        var menu = TestUiFactory.CreateMainMenu(localization);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuScreenBinding(menu, visual);

        sut.Attach();
        visual.ClearReceivedCalls();
        translations["ui.mainmenu.new-game"] = "New-2";
        TestUiFactory.RaiseLanguageChanged(localization);

        visual.DidNotReceive().SetLabels(Arg.Any<MainMenuLabels>());
        menu.NewGameLabel.ShouldBe("New-1");
    }

    [Fact]
    public void AttachAndDetach_ManageBinderSubscriptionsWhenViewModelAttached()
    {
        var translations = new Dictionary<string, string>
        {
            ["ui.mainmenu.new-game"] = "New-1"
        };
        var localization = TestUiFactory.CreateLocalization(translations);
        var menu = TestUiFactory.CreateMainMenu(localization);
        menu.AttachHandlers();
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuScreenBinding(menu, visual);

        sut.Attach();
        translations["ui.mainmenu.new-game"] = "New-2";
        TestUiFactory.RaiseLanguageChanged(localization);
        visual.Received().SetLabels(new MainMenuLabels(
            "ui.mainmenu.title",
            "New-2",
            "ui.mainmenu.continue",
            "ui.mainmenu.settings"));

        sut.Detach();
        visual.ClearReceivedCalls();
        translations["ui.mainmenu.new-game"] = "New-3";
        TestUiFactory.RaiseLanguageChanged(localization);

        sut.IsAttached.ShouldBeFalse();
        visual.DidNotReceive().SetLabels(Arg.Any<MainMenuLabels>());
        menu.NewGameLabel.ShouldBe("New-3");
        menu.DetachHandlers();
    }

    [Fact]
    public async Task NewGameAndContinue_NavigateThroughViewModel()
    {
        var store = new InMemorySaveStore();
        var writer = TestUiFactory.CreateGame(store: store.Store);
        await writer.SaveLoad.SaveAsync("slot-1");
        var navigation = Substitute.For<INavigationService>();
        var created = new List<GameViewModel>();
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ =>
            {
                var game = TestUiFactory.CreateGame(store: store.Store);
                created.Add(game);
                return Task.FromResult<GameViewModel?>(game);
            });
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = TestUiFactory.CreateMainMenu(store: store.Store, navigation: navigation);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuScreenBinding(menu, visual);
        sut.Attach();

        var newGameSucceeded = await sut.NewGameAsync();
        var continued = await sut.ContinueAsync();

        newGameSucceeded.ShouldBeTrue();
        continued.ShouldBeTrue();
        created.Count.ShouldBe(2);
        await navigation.Received(1).NavigateToViewModelAsync(created[0]);
        await navigation.Received(1).NavigateToViewModelAsync(created[1]);
    }

    [Fact]
    public async Task ContinueAsync_WhenNoSave_ReportsStatusWithoutNavigating()
    {
        var navigation = Substitute.For<INavigationService>();
        var menu = TestUiFactory.CreateMainMenu(navigation: navigation);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuScreenBinding(menu, visual);
        sut.Attach();

        var continued = await sut.ContinueAsync();

        continued.ShouldBeFalse();
        sut.IsAttached.ShouldBeTrue();
        menu.StatusMessage.ShouldBe("loc:ui.continue.no-save");
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public void Dispose_DetachesSubscriptions()
    {
        var menu = TestUiFactory.CreateMainMenu();
        var visual = Substitute.For<IMainMenuVisual>();
        var sut = new MainMenuScreenBinding(menu, visual);
        sut.Attach();

        sut.Dispose();

        sut.IsAttached.ShouldBeFalse();
    }
}
