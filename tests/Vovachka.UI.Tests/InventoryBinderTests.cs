using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class InventoryBinderTests
{
    [Fact]
    public void Attach_ProjectsHiddenEmptyInventoryAndLabels()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IInventoryVisual>();
        using var sut = new InventoryBinder(game, new InventoryUiCommands(game.Inventory), visual);

        sut.Attach();

        visual.Received(1).SetVisible(false);
        visual.Received(1).SetHasItems(false);
        visual.Received(1).SetItems(Arg.Is<IReadOnlyList<InventoryItemVisualState>>(items => items.Count == 0));
        visual.Received(1).SetLabels(new InventoryLabels(
            "loc:ui.inventory.title",
            "loc:ui.inventory.close",
            "loc:ui.inventory.clear-tool",
            "loc:ui.inventory.select-tool"));
    }

    [Fact]
    public void OpenAndClose_UpdateOverlayVisibility()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IInventoryVisual>();
        using var sut = new InventoryBinder(game, new InventoryUiCommands(game.Inventory), visual);
        sut.Attach();
        visual.ClearReceivedCalls();

        game.Inventory.OpenCommand.Execute(null);
        game.Inventory.CloseCommand.Execute(null);

        visual.Received(1).SetVisible(true);
        visual.Received(1).SetVisible(false);
    }

    [Fact]
    public void ItemsCollectionChange_ProjectsLocalizedItemAndActiveToolState()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IInventoryVisual>();
        IReadOnlyList<InventoryItemVisualState>? items = null;
        visual.When(target => target.SetItems(Arg.Any<IReadOnlyList<InventoryItemVisualState>>()))
            .Do(call => items = call.Arg<IReadOnlyList<InventoryItemVisualState>>());
        using var sut = new InventoryBinder(game, new InventoryUiCommands(game.Inventory), visual);
        sut.Attach();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);

        items.ShouldNotBeNull();
        var letter = items.ShouldHaveSingleItem();
        letter.Id.ShouldBe(Items.Letter.Value);
        letter.Name.ShouldBe("loc:item.letter.name");
        letter.Description.ShouldBe("loc:item.letter.description");
        letter.IconKey.ShouldBe(Assets.LetterIcon);
        letter.IsActiveTool.ShouldBeFalse();

        visual.ItemClicked += Raise.Event<Action<string>>(Items.Letter.Value);

        game.Toolbar.ActiveToolId.ShouldBe(Items.Letter);
        items.ShouldNotBeNull();
        items.ShouldHaveSingleItem().IsActiveTool.ShouldBeTrue();
    }

    [Fact]
    public void VisualItemInteraction_WithLookVerb_OpensDialogueInsteadOfSelectingTool()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        game.Toolbar.SelectVerb(Verbs.Look);
        game.Inventory.OpenCommand.Execute(null);
        var visual = Substitute.For<IInventoryVisual>();
        using var sut = new InventoryBinder(game, new InventoryUiCommands(game.Inventory), visual);
        sut.Attach();

        visual.ItemInteracted += Raise.Event<Action<string>>(Items.Letter.Value);

        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.Text.ShouldBe("loc:document.grandfather-letter");
        game.Toolbar.ActiveVerbId.ShouldBe(Verbs.Look);
        game.Toolbar.ActiveToolId.ShouldBeNull();
    }

    [Fact]
    public void VisualItemSelection_WithOwnedItem_SelectsTool()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        game.Inventory.OpenCommand.Execute(null);
        var visual = Substitute.For<IInventoryVisual>();
        using var sut = new InventoryBinder(game, new InventoryUiCommands(game.Inventory), visual);
        sut.Attach();

        visual.ItemClicked += Raise.Event<Action<string>>(Items.Letter.Value);

        game.Toolbar.ActiveToolId.ShouldBe(Items.Letter);
        game.Dialogue.IsActive.ShouldBeFalse();
    }

    [Fact]
    public void VisualClearAndClose_InvokeToolbarAndCloseCommands()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        game.Inventory.OpenCommand.Execute(null);
        game.Inventory.SelectItem(Items.Letter);
        var visual = Substitute.For<IInventoryVisual>();
        using var sut = new InventoryBinder(game, new InventoryUiCommands(game.Inventory), visual);
        sut.Attach();

        visual.ClearToolClicked += Raise.Event<Action>();
        visual.CloseClicked += Raise.Event<Action>();

        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Inventory.IsOpen.ShouldBeFalse();
    }

    [Fact]
    public void Detach_StopsInventorySubscriptionsAndVisualInput()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IInventoryVisual>();
        using var sut = new InventoryBinder(game, new InventoryUiCommands(game.Inventory), visual);
        sut.Attach();
        sut.Detach();
        visual.ClearReceivedCalls();

        game.Inventory.Open();
        visual.CloseClicked += Raise.Event<Action>();

        visual.DidNotReceive().SetVisible(Arg.Any<bool>());
        game.Inventory.IsOpen.ShouldBeTrue();
    }
}
