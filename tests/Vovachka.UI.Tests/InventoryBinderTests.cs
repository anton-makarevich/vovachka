using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class InventoryBinderTests
{
    [Fact]
    public void Attach_ProjectsHiddenEmptyInventoryLabelsModeAndInfo()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IInventoryVisual>();
        using var sut = new InventoryBinder(game, new InventoryUiCommands(game.Inventory), visual);

        sut.Attach();

        visual.Received(1).SetVisible(false);
        visual.Received(1).SetHasItems(false);
        visual.Received(1).SetMode(InventoryActionMode.Select);
        visual.Received(1).SetInfo(string.Empty, string.Empty);
        visual.Received(1).SetItems(Arg.Is<IReadOnlyList<InventoryItemVisualState>>(items => items.Count == 0));
        visual.Received(1).SetLabels(new InventoryLabels(
            "loc:ui.inventory.title",
            "loc:ui.inventory.close",
            "loc:ui.inventory.clear-tool",
            "loc:ui.inventory.select-tool",
            "loc:ui.inventory.look"));
        visual.Received(1).SetModeIcons(Assets.UseCursor, Assets.LookCursor);
    }

    [Fact]
    public void OpenAndClose_UpdateOverlayVisibility()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallBag(game);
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
    public void ItemsCollectionChange_ProjectsGridItemsAndActivationSelectsToolAndShowsInfo()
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
        letter.IconKey.ShouldBe(Assets.LetterIcon);
        letter.Count.ShouldBe(1);
        letter.IsActiveTool.ShouldBeFalse();

        visual.ItemClicked += Raise.Event<Action<string>>(Items.Letter.Value);

        game.Toolbar.ActiveToolId.ShouldBe(Items.Letter);
        items.ShouldNotBeNull();
        items.ShouldHaveSingleItem().IsActiveTool.ShouldBeTrue();
        visual.Received().SetInfo("loc:item.letter.name", "loc:item.letter.description");
    }

    [Fact]
    public void VisualItemAction_InLookMode_OpensDialogueInsteadOfSelectingTool()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        game.Inventory.OpenCommand.Execute(null);
        var visual = Substitute.For<IInventoryVisual>();
        using var sut = new InventoryBinder(game, new InventoryUiCommands(game.Inventory), visual);
        sut.Attach();

        visual.LookModeClicked += Raise.Event<Action>();
        visual.ItemClicked += Raise.Event<Action<string>>(Items.Letter.Value);

        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.Text.ShouldBe("loc:document.grandfather-letter");
        game.Toolbar.ActiveVerbId.ShouldBe(Verbs.Use);
        game.Toolbar.ActiveToolId.ShouldBeNull();
        visual.Received().SetMode(InventoryActionMode.Look);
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
    public void VisualModeButtons_SwitchBetweenSelectAndLookModes()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IInventoryVisual>();
        using var sut = new InventoryBinder(game, new InventoryUiCommands(game.Inventory), visual);
        sut.Attach();

        visual.LookModeClicked += Raise.Event<Action>();
        game.Inventory.Mode.ShouldBe(InventoryActionMode.Look);
        visual.SelectModeClicked += Raise.Event<Action>();
        game.Inventory.Mode.ShouldBe(InventoryActionMode.Select);

        visual.Received().SetMode(InventoryActionMode.Look);
        visual.Received().SetMode(InventoryActionMode.Select);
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
        game.Inventory.InfoItemName.ShouldBe(string.Empty);
        game.Inventory.IsOpen.ShouldBeFalse();
    }

    [Fact]
    public void Detach_StopsInventorySubscriptionsAndVisualInput()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallBag(game);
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
