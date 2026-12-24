using Gum.Forms;
using Gum.Forms.Controls;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Screens;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumUiTestEnvironment.CollectionName)]
public class GameScreenTests
{
    public GameScreenTests()
    {
        GumUiTestEnvironment.EnsureInitialized();
    }

    [Fact]
    public void OverlayState_WhenNoViewModel_ReturnsNonBlockingDefaults()
    {
        using var sut = new GameScreen();

        sut.Binding.ShouldBeNull();
        sut.Hotkeys.ShouldBeNull();
        sut.IsAttached.ShouldBeFalse();
        sut.OverlayState.ShouldBe(new GameOverlayState(false, false, false, false, false));
        sut.CanAcceptGameplayInput.ShouldBeFalse();
    }

    [Fact]
    public void ViewModelSet_AttachesBindingAndTracksOverlayState()
    {
        var game = TestUiFactory.CreateGame();
        using var sut = new GameScreen();

        sut.ViewModel = game;
        sut.Attach();

        sut.Binding.ShouldNotBeNull();
        sut.Hotkeys.ShouldNotBeNull();
        sut.IsAttached.ShouldBeTrue();
        game.OpenMenuCommand.Execute(null);
        sut.OverlayState.MenuVisible.ShouldBeTrue();
        sut.OverlayState.AnyOverlayVisible.ShouldBeTrue();
        game.CloseMenuCommand.Execute(null);
        sut.OverlayState.MenuVisible.ShouldBeFalse();
    }

    [Fact]
    public void Dispose_WhenAttached_ClearsBindingAndDisposesToolbarEventFeed()
    {
        var game = TestUiFactory.CreateGame();
        var sut = new GameScreen();
        sut.ViewModel = game;
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Look);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        var eventFeedRoot = sut.Descendants().OfType<Panel>().Single(panel =>
            panel.Height == UiStyles.EventFeedHeight &&
            panel.Width == UiStyles.SideRailWidth - (UiStyles.SideRailPadding * 2));
        eventFeedRoot.IsVisible.ShouldBeTrue();
        eventFeedRoot.Descendants().OfType<EventFeedEntryPanel>().ShouldHaveSingleItem();

        sut.Dispose();

        sut.IsAttached.ShouldBeFalse();
        sut.Binding.ShouldBeNull();
        sut.Hotkeys.ShouldBeNull();
        sut.ViewModel.ShouldBeNull();
        eventFeedRoot.IsVisible.ShouldBeFalse();
        eventFeedRoot.Descendants().OfType<EventFeedEntryPanel>().ShouldBeEmpty();
    }
}
