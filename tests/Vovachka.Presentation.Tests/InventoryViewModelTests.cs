using Sanet.Quest.Core;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class InventoryViewModelTests
{
    [Fact]
    public void RefreshFromState_ProjectsItemsCountsIconsAndLocalizedText()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);

        var coin = game.Inventory.Items.ShouldHaveSingleItem();

        coin.Id.ShouldBe(PresentationTestWorld.Coin);
        coin.Count.ShouldBe(3);
        coin.IconKey.ShouldBe("icon.test.coin");
        coin.Name.ShouldBe("loc:text.test.coin.name");
        coin.Description.ShouldBe("loc:text.test.coin.description");
        game.Inventory.HasItems.ShouldBeTrue();
        game.Inventory.InfoItemName.ShouldBe(string.Empty);
        game.Inventory.InfoItemDescription.ShouldBe(string.Empty);
    }

    [Fact]
    public void RefreshFromState_GiveCountRemoveTransformEffects_UpdateInventoryItems()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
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
        var game = TestGameFactory.CreateCustomGameWithBag();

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
        var game = TestGameFactory.CreateCustomGameWithBag();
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
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Inventory.Open();

        var secondOpen = game.Inventory.Open();
        game.Inventory.Close();

        secondOpen.Accepted.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void OpenCloseCommands_WhenExecuted_ToggleInventoryAndPauseState()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();

        game.Inventory.OpenCommand.Execute(null);
        game.Inventory.IsOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
        game.Inventory.CloseCommand.Execute(null);
        game.Inventory.IsOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void Open_ResetsModeToSelectAndShowsActiveToolInfo()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Inventory.SelectItem(PresentationTestWorld.Coin);
        game.Inventory.LookMode();

        game.Inventory.Open();

        game.Inventory.Mode.ShouldBe(InventoryActionMode.Select);
        game.Inventory.IsLookMode.ShouldBeFalse();
        game.Inventory.InfoItemName.ShouldBe("loc:text.test.coin.name");
        game.Inventory.InfoItemDescription.ShouldBe("loc:text.test.coin.description");
    }

    [Fact]
    public void SelectItem_WhenOwned_SetsToolMarksItemActiveAndShowsDescription()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);

        game.Inventory.SelectItem(PresentationTestWorld.Coin);

        game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Inventory.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Inventory.Items.Single().IsActiveTool.ShouldBeTrue();
        game.Inventory.InfoItemName.ShouldBe("loc:text.test.coin.name");
        game.Inventory.InfoItemDescription.ShouldBe("loc:text.test.coin.description");
        game.Inventory.ClearTool();
        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Inventory.InfoItemName.ShouldBe(string.Empty);
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
    }

    [Fact]
    public void SelectItem_WhenNotOwned_KeepsCurrentToolAndInfo()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Inventory.SelectItem(PresentationTestWorld.Coin);

        game.Inventory.SelectItem(PresentationTestWorld.Key);

        game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Inventory.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Inventory.InfoItemName.ShouldBe("loc:text.test.coin.name");
        game.Inventory.InfoItemDescription.ShouldBe("loc:text.test.coin.description");
    }

    [Fact]
    public void ToolbarSelectVerb_WhenToolActive_ClearsInventoryInfo()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Inventory.Open();
        game.Inventory.SelectItem(PresentationTestWorld.Coin);

        game.Toolbar.SelectVerb(PresentationTestWorld.Walk);

        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Inventory.ActiveToolId.ShouldBeNull();
        game.Inventory.InfoItemName.ShouldBe(string.Empty);
        game.Inventory.InfoItemDescription.ShouldBe(string.Empty);
    }

    [Fact]
    public void LookAtItem_WhenNotOwned_IsRejectedWithoutShowingInfo()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();

        var outcome = game.Inventory.LookAtItem(PresentationTestWorld.Coin);

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("item is not owned");
        game.Inventory.InfoItemName.ShouldBe(string.Empty);
        game.Inventory.InfoItemDescription.ShouldBe(string.Empty);
        game.MessageLog.Entries.ShouldBeEmpty();
    }

    [Fact]
    public void ActivateItem_InSelectModeWithNoTool_SelectsItemAndShowsDescription()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Inventory.Open();

        var outcome = game.Inventory.ActivateItem(PresentationTestWorld.Coin);

        outcome.Accepted.ShouldBeTrue();
        game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Inventory.Items.Single().IsActiveTool.ShouldBeTrue();
        game.Inventory.InfoItemName.ShouldBe("loc:text.test.coin.name");
        game.Inventory.InfoItemDescription.ShouldBe("loc:text.test.coin.description");
        game.Inventory.IsOpen.ShouldBeTrue();
        game.MessageLog.Entries.ShouldBeEmpty();
    }

    [Fact]
    public void CombineItems_WhenInventoryOpen_ExecutesInteractionAndKeepsInventoryOpen()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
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
        game.MessageLog.Entries[0].Text.ShouldBe("loc:text.test.combined");
        game.Inventory.InfoItemName.ShouldBe("loc:text.test.pills.name");
    }

    [Fact]
    public void CombineItems_WhenInventoryClosed_ExecutesInteraction()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);

        var outcome = game.Inventory.CombineItems(PresentationTestWorld.Coin, PresentationTestWorld.Pills);

        outcome.Accepted.ShouldBeTrue();
        game.Inventory.IsOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
        game.Inventory.Items.ShouldNotContain(item => item.Id == PresentationTestWorld.Coin);
        game.MessageLog.Entries[0].Text.ShouldBe("loc:text.test.combined");
    }

    [Fact]
    public void ActivateItem_InLookMode_ShowsLookMessageDescriptionAndReopensInventory()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Inventory.Open();
        game.Inventory.LookMode();

        var outcome = game.Inventory.ActivateItem(PresentationTestWorld.Coin);

        outcome.Accepted.ShouldBeTrue();
        game.MessageLog.Entries[0].Text.ShouldBe("loc:text.test.coin.look");
        game.Inventory.InfoItemName.ShouldBe("loc:text.test.coin.name");
        game.Inventory.InfoItemDescription.ShouldBe("loc:text.test.coin.description");
        game.Inventory.IsOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
    }

    [Fact]
    public void ActivateItem_InLookMode_WhenDialogueCloses_ReturnsToInventory()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);
        game.Inventory.Open();
        game.Inventory.LookMode();

        game.Inventory.ActivateItem(PresentationTestWorld.Pills);
        game.Inventory.IsOpen.ShouldBeFalse();
        game.Dialogue.IsActive.ShouldBeTrue();

        game.Dialogue.ContinueCommand.Execute(null);
        game.Dialogue.ChooseOptionCommand.Execute("close");

        game.Dialogue.IsActive.ShouldBeFalse();
        game.Inventory.IsOpen.ShouldBeTrue();
        game.Inventory.IsLookMode.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
    }

    [Fact]
    public void CombineItems_WhenCombinationStartsDialogue_ReturnsToInventoryAfterDialogueCloses()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);
        game.Inventory.Open();

        game.Inventory.CombineItems(PresentationTestWorld.Pills, PresentationTestWorld.Coin);
        game.Inventory.IsOpen.ShouldBeFalse();
        game.Dialogue.IsActive.ShouldBeTrue();

        game.Dialogue.Continue();
        game.Dialogue.ChooseOption("close");

        game.Dialogue.IsActive.ShouldBeFalse();
        game.Inventory.IsOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
    }

    [Fact]
    public void ActivateItem_InLookMode_WhenOtherPauseActiveAtDialogueEnd_DefersInventoryReopen()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);
        game.Inventory.Open();
        game.Inventory.LookMode();
        game.Inventory.ActivateItem(PresentationTestWorld.Pills);
        game.Session.Pause(PauseReason.Menu);

        game.Dialogue.Continue();
        game.Dialogue.ChooseOption("close");
        game.Inventory.IsOpen.ShouldBeFalse();

        game.Session.Resume(PauseReason.Menu);
        game.Update(TimeSpan.Zero);

        game.Inventory.IsOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
    }

    [Fact]
    public void ActivateItem_WhenLookDialogueEndsGame_DoesNotReopenInventory()
    {
        // Arrange
        var baseDefinition = PresentationTestWorld.CreateDefinition();
        var rules = baseDefinition.Rules
            .Select(rule => rule.Match.InventoryItem == PresentationTestWorld.Pills &&
                            rule.Match.Verb == PresentationTestWorld.Look
                ? rule with { Effects = [new StartDialogue(PresentationTestWorld.EndingDialogue)] }
                : rule)
            .ToList();
        var definition = baseDefinition with { Rules = rules };
        var quest = new VovachkaQuest(
            definition,
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        game.Session.State.Flags.Add(Flags.BagAcquired);
        game.Session.State.Inventory.Add(PresentationTestWorld.Pills);
        game.Inventory.Open();
        game.Inventory.LookMode();

        // Act
        var lookOutcome = game.Inventory.ActivateItem(PresentationTestWorld.Pills);
        var awaitingDialogueWithInventoryClosed = game.Dialogue.IsActive && !game.Inventory.IsOpen;
        game.Dialogue.Continue();
        var finishOutcome = game.Dialogue.ChooseOption("finish");
        game.Update(TimeSpan.Zero);

        // Assert
        lookOutcome.Accepted.ShouldBeTrue();
        awaitingDialogueWithInventoryClosed.ShouldBeTrue();
        finishOutcome.Accepted.ShouldBeTrue();
        game.Status.ShouldBe(QuestStatus.Ended);
        game.Dialogue.IsActive.ShouldBeFalse();
        game.Inventory.IsOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
        game.Inventory.OpenCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void ActivateItem_WhenToolSelected_CombinesItems()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);
        game.Inventory.Open();
        game.Inventory.SelectItem(PresentationTestWorld.Coin);

        var outcome = game.Inventory.ActivateItem(PresentationTestWorld.Pills);

        outcome.Accepted.ShouldBeTrue();
        game.Inventory.Items.ShouldNotContain(item => item.Id == PresentationTestWorld.Coin);
        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
        game.MessageLog.Entries[0].Text.ShouldBe("loc:text.test.combined");
        game.Inventory.IsOpen.ShouldBeTrue();
        game.Inventory.InfoItemName.ShouldBe("loc:text.test.pills.name");
    }

    [Fact]
    public void ActivateItem_WhenTargetIsActiveTool_KeepsSelectionAndShowsDescription()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Inventory.SelectItem(PresentationTestWorld.Coin);

        var outcome = game.Inventory.ActivateItem(PresentationTestWorld.Coin);

        outcome.Accepted.ShouldBeTrue();
        game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Inventory.InfoItemDescription.ShouldBe("loc:text.test.coin.description");
        game.MessageLog.Entries.ShouldBeEmpty();
    }

    [Fact]
    public void ActivateItem_WhenTargetIsNotOwned_IsRejected()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();

        var outcome = game.Inventory.ActivateItem(PresentationTestWorld.Coin);

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("item is not owned");
    }

    [Fact]
    public void CombineItems_WhenTargetIsNotOwned_IsRejectedWithoutChangingInventory()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);

        var outcome = game.Inventory.CombineItems(PresentationTestWorld.Coin, PresentationTestWorld.Pills);

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("item is not owned");
        game.Inventory.Items.ShouldHaveSingleItem().Id.ShouldBe(PresentationTestWorld.Coin);
        game.MessageLog.Entries.ShouldBeEmpty();
    }

    [Fact]
    public void LookAtItem_WhenGameEnded_IsRejectedWithGameEndedReason()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.EndingChest);
        var logCount = game.MessageLog.Entries.Count;

        var outcome = game.Inventory.LookAtItem(PresentationTestWorld.Coin);

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("game ended");
        game.MessageLog.Entries.Count.ShouldBe(logCount);
    }

    [Fact]
    public void LookAtItem_WhenInputLocked_IsRejectedWithInputLockedReason()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.OpenMenu();

        var outcome = game.Inventory.LookAtItem(PresentationTestWorld.Coin);

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("input locked");
        game.MessageLog.Entries.ShouldBeEmpty();
    }

    [Fact]
    public void Info_WhenShownItemLeavesInventory_IsCleared()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Inventory.LookAtItem(PresentationTestWorld.Coin);

        game.Scene.ClickHotspot(PresentationTestWorld.RemoveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.RemoveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.RemoveChest);

        game.Inventory.Items.ShouldBeEmpty();
        game.Inventory.InfoItemName.ShouldBe(string.Empty);
        game.Inventory.InfoItemDescription.ShouldBe(string.Empty);
    }

    [Fact]
    public void StateChanges_SelectToolOpenCloseAndCombine_OnlyMutateThroughSessionCommands()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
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

    [Fact]
    public void Open_WhenMenuOpen_IsRejectedAndCommandDisabled()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.OpenMenu();

        var outcome = game.Inventory.Open();

        outcome.Accepted.ShouldBeFalse();
        game.Inventory.IsOpen.ShouldBeFalse();
        game.Inventory.OpenCommand.CanExecute(null).ShouldBeFalse();
        game.CloseMenu();
        game.Inventory.OpenCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void Open_WhenDialogueActive_IsRejectedAndCommandDisabled()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.StartLetterDialogue();

        var outcome = game.Inventory.Open();

        outcome.Accepted.ShouldBeFalse();
        game.Inventory.IsOpen.ShouldBeFalse();
        game.Inventory.OpenCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void Open_WhenInventoryOpens_NotifiesCommandAvailabilityAfterIsOpenChanges()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        var observations = new List<(bool IsOpen, bool CanExecute)>();
        game.Inventory.ActivateItemCommand.CanExecuteChanged += (_, _) =>
            observations.Add((
                game.Inventory.IsOpen,
                game.Inventory.ActivateItemCommand.CanExecute(PresentationTestWorld.Coin)));

        game.Inventory.Open();

        observations.ShouldContain(observation => observation.IsOpen && observation.CanExecute);
    }

    [Fact]
    public void CombineItems_WhenInventoryOpen_ReopenNotifiesCommandAvailability()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);
        game.Inventory.Open();
        var observations = new List<(bool IsOpen, bool CanExecute)>();
        game.Inventory.ActivateItemCommand.CanExecuteChanged += (_, _) =>
            observations.Add((
                game.Inventory.IsOpen,
                game.Inventory.ActivateItemCommand.CanExecute(PresentationTestWorld.Pills)));

        game.Inventory.CombineItems(PresentationTestWorld.Coin, PresentationTestWorld.Pills);

        observations.ShouldContain(observation => observation.IsOpen && observation.CanExecute);
        game.Inventory.IsOpen.ShouldBeTrue();
    }

    [Fact]
    public void ActivateItem_WhenLookStartsDialogue_NotifiesRootAvailabilityAfterDialogueStarts()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);
        game.Inventory.Open();
        game.Inventory.LookMode();
        var observations = new List<(string? PropertyName, bool CanInteract, bool CanOpenInventory, bool CanOpenMenu)>();
        game.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(GameViewModel.CanInteractWithInventory) ||
                args.PropertyName == nameof(GameViewModel.CanOpenInventory) ||
                args.PropertyName == nameof(GameViewModel.CanOpenMenu))
            {
                observations.Add((
                    args.PropertyName,
                    game.CanInteractWithInventory,
                    game.CanOpenInventory,
                    game.CanOpenMenu));
            }
        };

        game.Inventory.ActivateItem(PresentationTestWorld.Pills);

        game.Inventory.IsOpen.ShouldBeFalse();
        game.Dialogue.IsActive.ShouldBeTrue();
        game.CanInteractWithInventory.ShouldBeFalse();
        game.CanOpenInventory.ShouldBeFalse();
        game.CanOpenMenu.ShouldBeFalse();
        observations.Where(observation => observation.PropertyName == nameof(GameViewModel.CanInteractWithInventory))
            .Last().CanInteract.ShouldBeFalse();
        observations.Where(observation => observation.PropertyName == nameof(GameViewModel.CanOpenInventory))
            .Last().CanOpenInventory.ShouldBeFalse();
        observations.Where(observation => observation.PropertyName == nameof(GameViewModel.CanOpenMenu))
            .Last().CanOpenMenu.ShouldBeFalse();
    }

    [Fact]
    public void AttachHandlers_WhenLanguageChangedWhileDetached_RefreshesItemTextAndInfo()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.coin.name"] = "Coin-1",
            ["text.test.coin.description"] = "Desc-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGameWithBag(localization);
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Inventory.SelectItem(PresentationTestWorld.Coin);
        translations["text.test.coin.name"] = "Coin-2";
        translations["text.test.coin.description"] = "Desc-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Inventory.Items.Single().Name.ShouldBe("Coin-1");
        game.Inventory.InfoItemName.ShouldBe("Coin-1");

        game.Inventory.AttachHandlers();

        game.Inventory.Items.Single().Name.ShouldBe("Coin-2");
        game.Inventory.Items.Single().Description.ShouldBe("Desc-2");
        game.Inventory.InfoItemName.ShouldBe("Coin-2");
        game.Inventory.InfoItemDescription.ShouldBe("Desc-2");
        game.Inventory.DetachHandlers();
        translations["text.test.coin.name"] = "Coin-3";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Inventory.Items.Single().Name.ShouldBe("Coin-2");
    }

    [Fact]
    public void AttachHandlers_WhenCalledTwice_DetachesLanguageSubscriptionOnce()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.coin.name"] = "Coin-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGameWithBag(localization);
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Inventory.AttachHandlers();
        translations["text.test.coin.name"] = "Coin-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Inventory.Items.Single().Name.ShouldBe("Coin-2");

        game.Inventory.AttachHandlers();
        game.Inventory.DetachHandlers();
        translations["text.test.coin.name"] = "Coin-3";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.Inventory.Items.Single().Name.ShouldBe("Coin-2");
    }

    [Fact]
    public void Commands_ToggleSelectLookClearAndActivate_UpdateInventoryAndToolbarState()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);

        game.Inventory.ActivateItemCommand.Execute(PresentationTestWorld.Coin);
        game.Inventory.ActiveToolKey.ShouldBe(PresentationTestWorld.Coin.Value);
        game.Inventory.ClearToolCommand.Execute(null);
        game.Inventory.ActiveToolId.ShouldBeNull();
        game.Inventory.ToggleCommand.Execute(null);
        game.Inventory.IsOpen.ShouldBeTrue();
        game.Inventory.LookModeCommand.Execute(null);
        game.Inventory.IsLookMode.ShouldBeTrue();
        game.Inventory.SelectModeCommand.Execute(null);
        game.Inventory.IsLookMode.ShouldBeFalse();
        game.Inventory.ToggleCommand.Execute(null);
        game.Inventory.IsOpen.ShouldBeFalse();
    }

    [Fact]
    public void ActivateItemCommand_WithActiveTool_CombinesItems()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);

        game.Inventory.ActivateItemCommand.Execute(PresentationTestWorld.Coin);
        game.Inventory.ActivateItemCommand.Execute(PresentationTestWorld.Pills);

        game.Inventory.Items.ShouldNotContain(item => item.Id == PresentationTestWorld.Coin);
        game.MessageLog.Entries.ShouldContain(entry => entry.Text == "loc:text.test.combined");
    }

    [Fact]
    public void Open_AfterGameEndedAndCloseWhenNotOpen_AreRejected()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        var closeOutcome = game.Inventory.Close();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.EndingChest);

        var openOutcome = game.Inventory.Open();

        closeOutcome.Accepted.ShouldBeFalse();
        closeOutcome.RejectionReason.ShouldBe("inventory is not open");
        openOutcome.Accepted.ShouldBeFalse();
        openOutcome.RejectionReason.ShouldBe("game ended");
        game.Inventory.IsOpen.ShouldBeFalse();
    }

    [Fact]
    public void ActivateItem_WhenGameEndedOrInputLocked_IsRejected()
    {
        var endedGame = TestGameFactory.CreateCustomGameWithBag();
        endedGame.Toolbar.SelectVerb(PresentationTestWorld.Use);
        endedGame.Scene.ClickHotspot(PresentationTestWorld.EndingChest);
        var lockedGame = TestGameFactory.CreateCustomGameWithBag();
        lockedGame.OpenMenu();

        var endedOutcome = endedGame.Inventory.ActivateItem(PresentationTestWorld.Coin);
        var lockedOutcome = lockedGame.Inventory.ActivateItem(PresentationTestWorld.Coin);

        endedOutcome.Accepted.ShouldBeFalse();
        endedOutcome.RejectionReason.ShouldBe("game ended");
        lockedOutcome.Accepted.ShouldBeFalse();
        lockedOutcome.RejectionReason.ShouldBe("input locked");
    }

    [Fact]
    public void ActivateItem_WhenWorldHasNoVerbs_StillSelectsOwnedTool()
    {
        var definition = PresentationTestWorld.CreateDefinition() with { Verbs = [] };
        var quest = new VovachkaQuest(
            definition,
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        game.Session.State.Inventory.Add(PresentationTestWorld.Coin);

        var outcome = game.Inventory.ActivateItem(PresentationTestWorld.Coin);

        outcome.Accepted.ShouldBeTrue();
        game.Inventory.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Inventory.InfoItemDescription.ShouldBe("loc:text.test.coin.description");
    }

    [Fact]
    public void Wallet_MoneyDisplay_ReflectsCurrentMoneyInDescriptionAndLookMessage()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["item.wallet.description"] = "A wallet with {0} rubles inside.",
            ["item.wallet.look"] = "I have {0} rubles."
        };
        var game = TestGameFactory.CreateAct1Game(TestGameFactory.CreateLocalization(translations));
        game.Session.State.Inventory.Add(Items.Wallet);
        game.Session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 150);
        game.Inventory.RefreshFromSession();

        game.Inventory.SelectItem(Items.Wallet);

        game.Inventory.Items.Single(item => item.Id == Items.Wallet).Description
            .ShouldBe("A wallet with 150 rubles inside.");
        game.Inventory.InfoItemDescription.ShouldBe("A wallet with 150 rubles inside.");

        var outcome = game.Inventory.LookAtItem(Items.Wallet);

        outcome.Accepted.ShouldBeTrue();
        game.MessageLog.Entries[0].Text.ShouldBe("I have 150 rubles.");

        game.Session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 90);
        game.Inventory.RefreshFromSession();

        game.Inventory.Items.Single(item => item.Id == Items.Wallet).Description
            .ShouldBe("A wallet with 90 rubles inside.");
        game.Inventory.InfoItemDescription.ShouldBe("A wallet with 90 rubles inside.");
    }
}
