using Sanet.Vovachka.Game.Ids;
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
            "loc:ui.toolbar.save"));
        visual.Received(1).SetOverlayState(false, false, false);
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
                "ui.toolbar.save"));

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
