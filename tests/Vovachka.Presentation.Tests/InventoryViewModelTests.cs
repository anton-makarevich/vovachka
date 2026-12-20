using Sanet.Quest;
using Sanet.Vovachka.Presentation.Tests.Fixtures;

namespace Sanet.Vovachka.Presentation.Tests;

public class InventoryViewModelTests
{
    [Fact]
    public void RefreshFromState_ProjectsItemsCountsIconsAndLocalizedText()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);

        var coin = game.Inventory.Items.ShouldHaveSingleItem();

        coin.Id.ShouldBe(PresentationTestWorld.Coin);
        coin.Count.ShouldBe(3);
        coin.IconKey.ShouldBe("icon.test.coin");
        coin.Name.ShouldBe("loc:text.test.coin.name");
        coin.Description.ShouldBe("loc:text.test.coin.description");
        coin.LookText.ShouldBe("loc:text.test.coin.look");
        game.Inventory.HasItems.ShouldBeTrue();
    }

    [Fact]
    public void RefreshFromState_GiveCountRemoveTransformEffects_UpdateInventoryItems()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.CountChest);
        game.Inventory.Items.Single().Count.ShouldBe(5);
        game.Scene.ClickHotspot(PresentationTestWorld.RemoveChest);
        game.Inventory.Items.Single().Count.ShouldBe(4);

        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);

        game.Inventory.Items.ShouldNotContain(item => item.Id == PresentationTestWorld.Sausage);
        var pills = game.Inventory.Items.Single(item => item.Id == PresentationTestWorld.Pills);
        pills.Count.ShouldBe(2);
        pills.Name.ShouldBe("loc:text.test.pills.name");
        game.Inventory.Items.Single(item => item.Id == PresentationTestWorld.Coin).Count.ShouldBe(4);
    }

    [Fact]
    public void Open_WhenClosed_PausesWithInventoryReason()
    {
        var game = TestGameFactory.CreateCustomGame();

        var outcome = game.Inventory.Open();

        outcome.Accepted.ShouldBeTrue();
        game.Inventory.IsOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
        game.IsPaused.ShouldBeTrue();
        game.InputLocked.ShouldBeTrue();
    }

    [Fact]
    public void Close_WhenOpen_ResumesInventoryPause()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Inventory.Open();

        var outcome = game.Inventory.Close();

        outcome.Accepted.ShouldBeTrue();
        game.Inventory.IsOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
        game.IsPaused.ShouldBeFalse();
        game.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void Open_WhenAlreadyOpen_DoesNotStackPauseReason()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Inventory.Open();

        var secondOpen = game.Inventory.Open();
        game.Inventory.Close();

        secondOpen.Accepted.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void OpenCloseCommands_WhenExecuted_ToggleInventoryAndPauseState()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.Inventory.OpenCommand.Execute(null);
        game.Inventory.IsOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
        game.Inventory.CloseCommand.Execute(null);
        game.Inventory.IsOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void SelectItem_WhenOwned_SetsToolAndMarksItemActive()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);

        game.Inventory.SelectItem(PresentationTestWorld.Coin);

        game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Inventory.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Inventory.Items.Single().IsActiveTool.ShouldBeTrue();
        game.Inventory.ClearTool();
        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
    }

    [Fact]
    public void CombineItems_WhenInventoryOpen_ExecutesInteractionAndKeepsInventoryOpen()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);
        game.Inventory.Open();

        var outcome = game.Inventory.CombineItems(PresentationTestWorld.Coin, PresentationTestWorld.Pills);

        outcome.Accepted.ShouldBeTrue();
        game.Inventory.IsOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
        game.Inventory.Items.ShouldNotContain(item => item.Id == PresentationTestWorld.Coin);
        game.Inventory.Items.Single().Id.ShouldBe(PresentationTestWorld.Pills);
        game.Inventory.Items.Single().Count.ShouldBe(2);
        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.MessageLog.CurrentText.ShouldBe("loc:text.test.combined");
    }

    [Fact]
    public void CombineItems_WhenInventoryClosed_ExecutesInteraction()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);

        var outcome = game.Inventory.CombineItems(PresentationTestWorld.Coin, PresentationTestWorld.Pills);

        outcome.Accepted.ShouldBeTrue();
        game.Inventory.IsOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
        game.Inventory.Items.ShouldNotContain(item => item.Id == PresentationTestWorld.Coin);
        game.MessageLog.CurrentText.ShouldBe("loc:text.test.combined");
    }

    [Fact]
    public void InteractWithItem_WithActiveLookVerbWhileOpen_ShowsMessageAndReopensInventory()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);
        game.Inventory.Open();

        var outcome = game.Inventory.InteractWithItem(PresentationTestWorld.Coin);

        outcome.Accepted.ShouldBeTrue();
        game.MessageLog.CurrentText.ShouldBe("loc:text.test.coin.look");
        game.Inventory.IsOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
    }

    [Fact]
    public void InteractWithItem_WhenToolSelected_CombinesItems()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);
        game.Inventory.SelectItem(PresentationTestWorld.Coin);

        var outcome = game.Inventory.InteractWithItem(PresentationTestWorld.Pills);

        outcome.Accepted.ShouldBeTrue();
        game.Inventory.Items.ShouldNotContain(item => item.Id == PresentationTestWorld.Coin);
        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
        game.MessageLog.CurrentText.ShouldBe("loc:text.test.combined");
    }

    [Fact]
    public void StateChanges_SelectToolOpenCloseAndCombine_OnlyMutateThroughSessionCommands()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        var snapshotBefore = game.Session.CreateSave();

        game.Inventory.Open();
        game.Inventory.SelectItem(PresentationTestWorld.Coin);
        game.Inventory.ClearTool();
        game.Inventory.Close();

        game.Session.State.Inventory.Count(PresentationTestWorld.Coin).ShouldBe(3);
        game.Session.State.CurrentScene.ShouldBe(snapshotBefore.Scene);
        game.Session.State.Chapter.ShouldBe(snapshotBefore.Chapter);
        game.Session.Clock.UtcNow.ShouldBe(TestGameFactory.FixedNow);
        game.IsPaused.ShouldBeFalse();
    }
}
