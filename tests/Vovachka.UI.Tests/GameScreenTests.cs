using Gum.DataTypes;
using Gum.Forms;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Screens;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumGlobalStateCollection.Name)]
public class GameScreenTests : IDisposable
{
    private readonly ICursor _cursor = Substitute.For<ICursor>();

    public GameScreenTests()
    {
        FrameworkElement.MainCursor = _cursor;
    }

    public void Dispose()
    {
        FrameworkElement.MainCursor = null!;
    }

    [Fact]
    public void OverlayState_WhenNoViewModel_ReturnsNonBlockingDefaults()
    {
        using var sut = new GameScreen();

        sut.Binding.ShouldBeNull();
        sut.Hotkeys.ShouldBeNull();
        sut.IsAttached.ShouldBeFalse();
        sut.OverlayState.ShouldBe(new GameOverlayState(false, false, false, false, false, false));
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
    public void Update_WhenPausedWithInventoryOpen_TracksPointerForInventoryCursorFeedback()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallBag(game);
        using var sut = new GameScreen();
        sut.ViewModel = game;
        sut.Attach();
        _cursor.XRespectingGumZoomAndBounds().Returns(UiStyles.SceneViewportWidth + 50f);
        _cursor.YRespectingGumZoomAndBounds().Returns(100f);
        sut.Update(TimeSpan.FromSeconds(0.016));
        sut.CursorKey.ShouldBeNull();

        game.Inventory.Open().Accepted.ShouldBeTrue();
        game.Inventory.LookMode();
        game.IsPaused.ShouldBeTrue();
        _cursor.XRespectingGumZoomAndBounds().Returns(280f);
        _cursor.YRespectingGumZoomAndBounds().Returns(417f);

        sut.Update(TimeSpan.FromSeconds(0.016));

        sut.CursorKey.ShouldBe(game.Inventory.LookModeIconKey);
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
        var eventFeedRoot = sut.Descendants().OfType<StackPanel>().Single(panel =>
            panel.Spacing == UiStyles.EventFeedEntrySpacing &&
            HeadlessGumForms.Descendants(panel).OfType<EventFeedEntryPanel>().Any());
        eventFeedRoot.IsVisible.ShouldBeTrue();
        eventFeedRoot.HeightUnits.ShouldBe(DimensionUnitType.RelativeToChildren);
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
