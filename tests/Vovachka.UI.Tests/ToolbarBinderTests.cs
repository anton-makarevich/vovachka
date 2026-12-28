using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class ToolbarBinderTests
{
    [Fact]
    public void Attach_ProjectsVerbsLabelsAndOverlayState()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IToolbarVisual>();
        IReadOnlyList<VerbVisualState>? verbs = null;
        visual.When(target => target.SetVerbs(Arg.Any<IReadOnlyList<VerbVisualState>>()))
            .Do(call => verbs = call.Arg<IReadOnlyList<VerbVisualState>>());
        using var sut = new ToolbarBinder(game, visual);

        sut.Attach();

        verbs.ShouldNotBeNull();
        verbs.ShouldBe([
            new VerbVisualState(Verbs.Walk.Value, "loc:verb.walk", true, Assets.WalkCursor),
            new VerbVisualState(Verbs.Use.Value, "loc:verb.use", false, Assets.UseCursor),
            new VerbVisualState(Verbs.Look.Value, "loc:verb.look", false, Assets.LookCursor)
        ]);
        visual.Received(1).SetLabels(new ToolbarLabels(
            "loc:ui.toolbar.inventory",
            "loc:ui.toolbar.menu",
            "loc:ui.toolbar.save",
            "loc:ui.toolbar.quick-item"));
        visual.Received(1).SetActionIcons(Assets.MenuIcon, Assets.SaveIcon);
        visual.Received(1).SetQuickItem(new QuickItemVisualState(
            null,
            string.Empty,
            null,
            false,
            false,
            "loc:ui.toolbar.quick-item"));
        visual.Received(1).SetInventoryAvailable(false, Assets.BagIcon);
        visual.Received(1).SetScore("loc:ui.toolbar.score");
        visual.Received(1).SetOverlayState(false, false, false);
    }

    [Fact]
    public void Score_WhenProgressActionSucceeds_UpdatesVisualScore()
    {
        var translations = new Dictionary<string, string>
        {
            [PresentationTexts.ToolbarScore.Value] = "Score: {0}"
        };
        var localization = TestUiFactory.CreateLocalization(translations);
        var game = TestUiFactory.CreateGame(localization);
        var visual = Substitute.For<IToolbarVisual>();
        using var sut = new ToolbarBinder(game, visual);
        sut.Attach();
        visual.Received(1).SetScore("Score: 0");
        visual.ClearReceivedCalls();

        TestUiFactory.TakeHallBag(game);

        game.Toolbar.Score.ShouldBe(ScoreValues.SuccessfulAction * 2);
        visual.Received().SetScore("Score: 2");
    }

    [Fact]
    public void InventoryAvailability_WhenBagIsPickedUp_ShowsInventoryActionOnVisual()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IToolbarVisual>();
        using var sut = new ToolbarBinder(game, visual);
        sut.Attach();
        visual.ClearReceivedCalls();

        TestUiFactory.TakeHallBag(game);

        game.Toolbar.HasInventory.ShouldBeTrue();
        visual.Received(1).SetInventoryAvailable(true, Assets.BagIcon);
    }

    [Fact]
    public void VisualVerbClick_SelectsVerbAndUpdatesActiveFeedback()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IToolbarVisual>();
        IReadOnlyList<VerbVisualState>? verbs = null;
        visual.When(target => target.SetVerbs(Arg.Any<IReadOnlyList<VerbVisualState>>()))
            .Do(call => verbs = call.Arg<IReadOnlyList<VerbVisualState>>());
        using var sut = new ToolbarBinder(game, visual);
        sut.Attach();

        visual.VerbClicked += Raise.Event<Action<string>>(Verbs.Use.Value);

        game.Toolbar.ActiveVerbId.ShouldBe(Verbs.Use);
        verbs.ShouldNotBeNull();
        verbs.Single(verb => verb.Id == Verbs.Use.Value).IsSelected.ShouldBeTrue();
        verbs.Single(verb => verb.Id == Verbs.Walk.Value).IsSelected.ShouldBeFalse();
    }

    [Fact]
    public void VisualActionClicks_InvokeRootCommandsAndUpdateOverlayState()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallBag(game);
        var visual = Substitute.For<IToolbarVisual>();
        using var sut = new ToolbarBinder(game, visual);
        sut.Attach();

        visual.InventoryClicked += Raise.Event<Action>();
        game.Inventory.IsOpen.ShouldBeTrue();
        visual.Received().SetOverlayState(true, false, false);

        visual.SaveClicked += Raise.Event<Action>();
        game.SaveLoad.IsOpen.ShouldBeFalse();

        game.Inventory.Close();
        visual.SaveClicked += Raise.Event<Action>();
        game.SaveLoad.IsOpen.ShouldBeTrue();
        visual.Received().SetOverlayState(false, true, false);

        visual.MenuClicked += Raise.Event<Action>();
        game.IsMenuOpen.ShouldBeFalse();

        game.SaveLoad.Close();
        visual.MenuClicked += Raise.Event<Action>();
        game.IsMenuOpen.ShouldBeTrue();
        visual.Received().SetOverlayState(false, false, true);
    }

    [Fact]
    public void SelectTool_WithOwnedItem_UpdatesToolbarState()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        var visual = Substitute.For<IToolbarVisual>();
        using var sut = new ToolbarBinder(game, visual);
        sut.Attach();

        sut.SelectTool(Items.Letter.Value);

        game.Toolbar.ActiveToolId.ShouldBe(Items.Letter);
        visual.Received().SetVerbs(Arg.Is<IReadOnlyList<VerbVisualState>>(verbs =>
            verbs.All(verb => !verb.IsSelected)));
        sut.ClearTool();
        game.Toolbar.ActiveToolId.ShouldBeNull();
    }

    [Fact]
    public void QuickItemId_TracksSelectedToolAndClearsWhenItemIsLost()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        var visual = Substitute.For<IToolbarVisual>();
        QuickItemVisualState? quickItem = null;
        visual.When(target => target.SetQuickItem(Arg.Any<QuickItemVisualState>()))
            .Do(call => quickItem = call.Arg<QuickItemVisualState>());
        using var sut = new ToolbarBinder(game, visual);
        sut.Attach();
        quickItem.ShouldNotBeNull();
        quickItem!.Id.ShouldBeNull();

        sut.SelectTool(Items.Letter.Value);

        quickItem.ShouldNotBeNull();
        quickItem!.Id.ShouldBe(Items.Letter.Value);

        game.Session.State.Inventory.Remove(Items.Letter);
        game.Toolbar.RefreshFromSession();

        quickItem.ShouldNotBeNull();
        quickItem!.Id.ShouldBeNull();
    }

    [Fact]
    public void VisualQuickItemClick_RecallsStoredItemWithoutReplacingIt()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        var visual = Substitute.For<IToolbarVisual>();
        QuickItemVisualState? quickItem = null;
        visual.When(target => target.SetQuickItem(Arg.Any<QuickItemVisualState>()))
            .Do(call => quickItem = call.Arg<QuickItemVisualState>());
        using var sut = new ToolbarBinder(game, visual);
        sut.Attach();

        sut.SelectTool(Items.Letter.Value);

        quickItem.ShouldBe(new QuickItemVisualState(
            Items.Letter.Value,
            "loc:item.letter.name",
            Assets.LetterIcon,
            true,
            true,
            "loc:item.letter.name"));
        visual.VerbClicked += Raise.Event<Action<string>>(Verbs.Look.Value);
        game.Toolbar.ActiveToolId.ShouldBeNull();
        quickItem!.IsSelected.ShouldBeFalse();
        visual.QuickItemClicked += Raise.Event<Action>();

        game.Toolbar.ActiveToolId.ShouldBe(Items.Letter);
        game.Toolbar.QuickItemId.ShouldBe(Items.Letter);
        game.Toolbar.ActiveVerbId.ShouldBeNull();
        quickItem.IsSelected.ShouldBeTrue();
    }

    [Fact]
    public void QuickItem_UpdatesOnLocalizationAndOwnershipChanges()
    {
        var strings = new Dictionary<string, string>
        {
            ["item.letter.name"] = "Letter-1",
            ["ui.toolbar.quick-item"] = "Quick-1"
        };
        var localization = TestUiFactory.CreateLocalization(strings);
        var game = TestUiFactory.CreateGame(localization);
        game.Toolbar.AttachHandlers();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        var visual = Substitute.For<IToolbarVisual>();
        QuickItemVisualState? quickItem = null;
        visual.When(target => target.SetQuickItem(Arg.Any<QuickItemVisualState>()))
            .Do(call => quickItem = call.Arg<QuickItemVisualState>());
        using var sut = new ToolbarBinder(game, visual);
        sut.Attach();
        sut.SelectTool(Items.Letter.Value);
        try
        {
            strings["item.letter.name"] = "Letter-2";
            TestUiFactory.RaiseLanguageChanged(localization);

            quickItem.ShouldNotBeNull();
            quickItem!.Name.ShouldBe("Letter-2");
            quickItem.ToolTip.ShouldBe("Letter-2");

            game.Session.State.Inventory.Remove(Items.Letter);
            game.Toolbar.RefreshFromSession();

            quickItem.ShouldBe(new QuickItemVisualState(
                null,
                string.Empty,
                null,
                false,
                false,
                "Quick-1"));
        }
        finally
        {
            game.Toolbar.DetachHandlers();
        }
    }

    [Fact]
    public void Detach_StopsQuickItemClicksFromRecallingItem()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        game.Toolbar.SelectTool(Items.Letter);
        game.Toolbar.SelectVerb(Verbs.Look);
        var visual = Substitute.For<IToolbarVisual>();
        using var sut = new ToolbarBinder(game, visual);
        sut.Attach();
        sut.Detach();

        visual.QuickItemClicked += Raise.Event<Action>();

        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Toolbar.ActiveVerbId.ShouldBe(Verbs.Look);
    }

    [Fact]
    public void Detach_StopsVisualInputAndLabelUpdates()
    {
        var strings = new Dictionary<string, string>
        {
            ["ui.toolbar.inventory"] = "Inventory-1"
        };
        var localization = TestUiFactory.CreateLocalization(strings);
        var game = TestUiFactory.CreateGame(localization);
        var visual = Substitute.For<IToolbarVisual>();
        using var sut = new ToolbarBinder(game, visual);
        game.Toolbar.AttachHandlers();
        try
        {
            sut.Attach();

            strings["ui.toolbar.inventory"] = "Inventory-2";
            TestUiFactory.RaiseLanguageChanged(localization);
            visual.Received().SetLabels(new ToolbarLabels(
                "Inventory-2",
                "ui.toolbar.menu",
                "ui.toolbar.save",
                "ui.toolbar.quick-item"));

            sut.Detach();
            visual.ClearReceivedCalls();
            strings["ui.toolbar.inventory"] = "Inventory-3";
            TestUiFactory.RaiseLanguageChanged(localization);
            visual.InventoryClicked += Raise.Event<Action>();

            visual.DidNotReceive().SetLabels(Arg.Any<ToolbarLabels>());
            game.Inventory.IsOpen.ShouldBeFalse();
        }
        finally
        {
            game.Toolbar.DetachHandlers();
        }
    }
}
