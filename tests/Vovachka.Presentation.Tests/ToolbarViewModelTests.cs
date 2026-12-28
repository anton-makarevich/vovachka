using Sanet.Localization;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.Presentation.Tests.Fixtures;

namespace Sanet.Vovachka.Presentation.Tests;

public class ToolbarViewModelTests
{
    [Fact]
    public void Constructor_LoadsDefinitionVerbs_WithWalkSelected()
    {
        var game = TestGameFactory.CreateCustomGame();

        var toolbar = game.Toolbar;

        toolbar.Verbs.Count.ShouldBe(3);
        toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
        toolbar.ActiveToolId.ShouldBeNull();
        toolbar.ActiveVerbName.ShouldBe("loc:verb.test.walk.name");
        toolbar.CursorKey.ShouldBe("cursor.test.walk");
        toolbar.Verbs.Single(verb => verb.IsSelected).Id.ShouldBe(PresentationTestWorld.Walk);
    }

    [Fact]
    public void SelectVerb_WhenToolActive_ClearsToolAndUpdatesCursor()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Toolbar.SelectTool(PresentationTestWorld.Coin);
        game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);

        game.Toolbar.SelectVerb(PresentationTestWorld.Look);

        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Look);
        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Toolbar.ActiveVerbName.ShouldBe("loc:verb.test.look.name");
        game.Toolbar.CursorKey.ShouldBe("cursor.test.look");
        game.Inventory.Items.Single().IsActiveTool.ShouldBeFalse();
    }

    [Fact]
    public void SelectTool_WhenItemOwned_SetsToolNameCursorAndClearsActiveVerb()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);

        game.Toolbar.SelectTool(PresentationTestWorld.Coin);

        game.Toolbar.ActiveVerbId.ShouldBeNull();
        game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Toolbar.ActiveToolName.ShouldBe("loc:text.test.coin.name");
        game.Toolbar.CursorKey.ShouldBe("icon.test.coin");
        game.Toolbar.HasActiveTool.ShouldBeTrue();
        game.Inventory.Items.Single().IsActiveTool.ShouldBeTrue();
        game.Toolbar.Verbs.ShouldAllBe(verb => !verb.IsSelected);
    }

    [Fact]
    public void SelectTool_WhenItemNotOwned_DoesNotChangeSelection()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.Toolbar.SelectTool(PresentationTestWorld.Coin);

        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
        game.Toolbar.CursorKey.ShouldBe("cursor.test.walk");
    }

    [Fact]
    public void ClearTool_WhenToolSelected_RestoresDefaultVerbAndCursor()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Toolbar.SelectTool(PresentationTestWorld.Coin);

        game.Toolbar.ClearTool();

        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
        game.Toolbar.ActiveVerbName.ShouldBe("loc:verb.test.walk.name");
        game.Toolbar.CursorKey.ShouldBe("cursor.test.walk");
        game.Inventory.Items.Single().IsActiveTool.ShouldBeFalse();
    }

    [Fact]
    public void HotkeyCommands_WhenExecuted_SelectExpectedVerb()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.Toolbar.SelectUseCommand.Execute(null);
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Use);
        game.Toolbar.SelectLookCommand.Execute(null);
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Look);
        game.Toolbar.SelectWalkCommand.Execute(null);
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
    }

    [Fact]
    public void SelectVerbCommand_WithVerbId_SelectsRequestedVerb()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.Toolbar.SelectVerbCommand.Execute(PresentationTestWorld.Look);

        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Look);
        game.Toolbar.ActiveVerbName.ShouldBe("loc:verb.test.look.name");
    }

    [Fact]
    public void LanguageChanged_WhenAttached_ReResolvesVerbAndToolNames()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["verb.test.walk.name"] = "Walk-1",
            ["verb.test.use.name"] = "Use-1",
            ["verb.test.look.name"] = "Look-1",
            ["text.test.coin.name"] = "Coin-1"
        };
        var localization = Substitute.For<ILocalizationService>();
        localization.GetString(Arg.Any<string>())
            .Returns(call => translations.TryGetValue(call.Arg<string>(), out var value)
                ? value
                : call.Arg<string>());
        var game = TestGameFactory.CreateCustomGame(localization);
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Toolbar.SelectTool(PresentationTestWorld.Coin);
        var changed = new List<string?>();
        game.Toolbar.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        game.Toolbar.AttachHandlers();
        translations["text.test.coin.name"] = "Coin-2";
        translations["verb.test.look.name"] = "Look-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.Toolbar.ActiveToolName.ShouldBe("Coin-2");
        game.Toolbar.Verbs.Single(verb => verb.Id == PresentationTestWorld.Look).Name.ShouldBe("Look-2");
        changed.ShouldContain(nameof(game.Toolbar.ActiveToolName));
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);
        translations["verb.test.look.name"] = "Look-3";
        game.Toolbar.DetachHandlers();
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Toolbar.ActiveVerbName.ShouldBe("Look-2");
    }

    [Fact]
    public void AttachHandlers_WhenLanguageChangedWhileDetached_RefreshesVerbNamesAndDependentProperties()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["verb.test.walk.name"] = "Walk-1",
            ["verb.test.use.name"] = "Use-1",
            ["verb.test.look.name"] = "Look-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGame(localization);
        translations["verb.test.walk.name"] = "Walk-2";
        translations["verb.test.look.name"] = "Look-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Toolbar.ActiveVerbName.ShouldBe("Walk-1");
        var changed = new List<string?>();
        game.Toolbar.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        game.Toolbar.AttachHandlers();

        game.Toolbar.ActiveVerbName.ShouldBe("Walk-2");
        game.Toolbar.Verbs.Single(verb => verb.Id == PresentationTestWorld.Walk).Name.ShouldBe("Walk-2");
        game.Toolbar.Verbs.Single(verb => verb.Id == PresentationTestWorld.Look).Name.ShouldBe("Look-2");
        changed.ShouldContain(nameof(game.Toolbar.ActiveVerbName));
        game.Toolbar.DetachHandlers();
        translations["verb.test.walk.name"] = "Walk-3";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Toolbar.ActiveVerbName.ShouldBe("Walk-2");
    }

    [Fact]
    public void SelectByIdCommands_IgnoreBlankIdsAndSelectKnownIds()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.Toolbar.SelectVerbByIdCommand.Execute(" ");
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
        game.Toolbar.SelectVerbByIdCommand.Execute(PresentationTestWorld.Use.Value);
        game.Toolbar.ActiveVerbKey.ShouldBe(PresentationTestWorld.Use.Value);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Toolbar.SelectToolByIdCommand.Execute(" ");
        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Toolbar.SelectToolByIdCommand.Execute(PresentationTestWorld.Coin.Value);

        game.Toolbar.ActiveVerbId.ShouldBeNull();
        game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Toolbar.ActiveToolKey.ShouldBe(PresentationTestWorld.Coin.Value);
    }

    [Fact]
    public void Toolbar_ProjectsLocalizedButtonLabels()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.Toolbar.InventoryLabel.ShouldBe("loc:" + PresentationTexts.ToolbarInventory.Value);
        game.Toolbar.MenuLabel.ShouldBe("loc:" + PresentationTexts.ToolbarMenu.Value);
        game.Toolbar.SaveLabel.ShouldBe("loc:" + PresentationTexts.ToolbarSave.Value);
        game.Toolbar.InventoryIconKey.ShouldBe(Assets.BagIcon);
        game.Toolbar.MenuIconKey.ShouldBe(Assets.MenuIcon);
        game.Toolbar.SaveIconKey.ShouldBe(Assets.SaveIcon);
    }

    [Fact]
    public void ScoreLabel_TracksSessionScoreAndLocalization()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [PresentationTexts.ToolbarScore.Value] = "Score: {0}"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGame(localization);
        game.Toolbar.Score.ShouldBe(0);
        game.Toolbar.ScoreLabel.ShouldBe("Score: 0");
        var changed = new List<string?>();
        game.Toolbar.PropertyChanged += (_, args) => changed.Add(args.PropertyName);
        game.Toolbar.AttachHandlers();
        try
        {
            game.Session.State.Score = 3;
            game.Toolbar.RefreshFromSession();

            game.Toolbar.Score.ShouldBe(3);
            game.Toolbar.ScoreLabel.ShouldBe("Score: 3");
            changed.ShouldContain(nameof(ToolbarViewModel.Score));
            changed.ShouldContain(nameof(ToolbarViewModel.ScoreLabel));

            translations[PresentationTexts.ToolbarScore.Value] = "Points: {0}";
            TestGameFactory.RaiseLanguageChanged(localization);

            game.Toolbar.ScoreLabel.ShouldBe("Points: 3");
        }
        finally
        {
            game.Toolbar.DetachHandlers();
        }
    }

    [Fact]
    public async Task Score_WhenSessionIsReplaced_ReflectsNewGameAndLoadedValue()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);
        game.Session.State.Score = 5;
        game.Toolbar.RefreshFromSession();
        await game.SaveLoad.SaveAsync("slot-1");

        game.Quest.NewGame();
        game.OnSessionReplaced();
        game.Toolbar.Score.ShouldBe(0);

        await game.SaveLoad.LoadCommand.ExecuteAsync("slot-1");

        game.Toolbar.Score.ShouldBe(5);
    }

    [Fact]
    public void HasInventory_TracksBagAcquisitionAndNotifies()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.HasInventory.ShouldBeFalse();
        var changed = new List<string?>();
        game.Toolbar.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        game.Session.State.Flags.Add(Flags.BagAcquired);
        game.Toolbar.RefreshFromSession();

        game.Toolbar.HasInventory.ShouldBeTrue();
        changed.ShouldContain(nameof(ToolbarViewModel.HasInventory));
    }

    [Fact]
    public void InventoryAvailability_WhenBagNotAcquired_BlocksToolbarAndInventoryOpen()
    {
        var game = TestGameFactory.CreateCustomGame();

        var outcome = game.Inventory.Open();

        game.Toolbar.HasInventory.ShouldBeFalse();
        game.CanOpenInventory.ShouldBeFalse();
        game.Inventory.OpenCommand.CanExecute(null).ShouldBeFalse();
        outcome.Accepted.ShouldBeFalse();
        game.Inventory.IsOpen.ShouldBeFalse();
    }

    [Fact]
    public void InventoryAvailability_WhenBagAcquired_AllowsToolbarAndInventoryOpen()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Session.State.Flags.Add(Flags.BagAcquired);
        game.Toolbar.RefreshFromSession();

        game.Toolbar.HasInventory.ShouldBeTrue();
        game.CanOpenInventory.ShouldBeTrue();

        var outcome = game.Inventory.Open();

        outcome.Accepted.ShouldBeTrue();
        game.Inventory.IsOpen.ShouldBeTrue();
    }

    [Fact]
    public void Constructor_WithoutWalkVerb_FallsBackToFirstSceneVerbOrFirstVerb()
    {
        var sceneFallbackDefinition = PresentationTestWorld.CreateDefinition() with
        {
            Verbs =
            [
                new VerbDefinition(
                    new VerbId("verb.test.other"),
                    PresentationTestWorld.TextVerbUse),
                new VerbDefinition(
                    new VerbId("verb.test.move"),
                    PresentationTestWorld.TextVerbWalk,
                    AcceptsScenePosition: true)
            ]
        };
        var firstVerbDefinition = PresentationTestWorld.CreateDefinition() with
        {
            Verbs =
            [
                new VerbDefinition(
                    new VerbId("verb.test.only"),
                    PresentationTestWorld.TextVerbUse)
            ]
        };
        var localization = TestGameFactory.CreateLocalization();
        var sceneFallback = new GameViewModel(
            new VovachkaQuest(
                sceneFallbackDefinition,
                new InMemorySaveStore().Store,
                TestGameFactory.FixedNow,
                new ManualTimeProvider(TestGameFactory.FixedNow)),
            localization);
        var firstVerb = new GameViewModel(
            new VovachkaQuest(
                firstVerbDefinition,
                new InMemorySaveStore().Store,
                TestGameFactory.FixedNow,
                new ManualTimeProvider(TestGameFactory.FixedNow)),
            localization);

        sceneFallback.Toolbar.ActiveVerbId.ShouldBe(new VerbId("verb.test.move"));
        firstVerb.Toolbar.ActiveVerbId.ShouldBe(new VerbId("verb.test.only"));
    }

    [Fact]
    public void SelectVerb_UnknownVerbAndClearWithoutTool_LeaveSelectionUnchanged()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.Toolbar.ActiveToolName.ShouldBeNull();
        game.Toolbar.ClearTool();
        game.Toolbar.SelectVerb(new VerbId("verb.test.missing"));

        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
        game.Toolbar.ActiveToolId.ShouldBeNull();
    }

    [Fact]
    public void SelectToolCommand_WithOwnedItem_SelectsToolAndClearsActiveVerb()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);

        game.Toolbar.SelectToolCommand.Execute(PresentationTestWorld.Coin);

        game.Toolbar.ActiveVerbId.ShouldBeNull();
        game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Toolbar.ActiveToolKey.ShouldBe(PresentationTestWorld.Coin.Value);
        game.Toolbar.CursorKey.ShouldBe("icon.test.coin");
        game.Inventory.Items.Single().IsActiveTool.ShouldBeTrue();
    }

    [Fact]
    public void AttachHandlers_WhenCalledTwice_DetachesLanguageSubscriptionOnce()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [PresentationTexts.ToolbarInventory.Value] = "Inventory-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGame(localization);
        game.Toolbar.AttachHandlers();
        translations[PresentationTexts.ToolbarInventory.Value] = "Inventory-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Toolbar.InventoryLabel.ShouldBe("Inventory-2");

        game.Toolbar.AttachHandlers();
        game.Toolbar.DetachHandlers();
        translations[PresentationTexts.ToolbarInventory.Value] = "Inventory-3";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.Toolbar.InventoryLabel.ShouldBe("Inventory-2");
    }

    [Fact]
    public void Constructor_WhenNoItemWasSelected_ProjectsUnavailableQuickItem()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.Toolbar.QuickItemId.ShouldBeNull();
        game.Toolbar.QuickItemKey.ShouldBeNull();
        game.Toolbar.QuickItemName.ShouldBeNull();
        game.Toolbar.QuickItemIconKey.ShouldBeNull();
        game.Toolbar.HasQuickItem.ShouldBeFalse();
        game.Toolbar.QuickItemLabel.ShouldBe("loc:" + PresentationTexts.ToolbarQuickItem.Value);
        game.Toolbar.SelectQuickItemCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void SelectTool_WhenAlreadyActive_DoesNotRaiseSelectionNotifications()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Toolbar.SelectTool(PresentationTestWorld.Coin);
        var changed = new List<string?>();
        game.Toolbar.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        game.Toolbar.SelectTool(PresentationTestWorld.Coin);

        changed.ShouldBeEmpty();
        game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Session.State.QuickItemId.ShouldBe(PresentationTestWorld.Coin);
    }

    [Fact]
    public void SelectTool_WhenOwned_RecordsAndProjectsQuickItem()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);

        game.Toolbar.SelectTool(PresentationTestWorld.Coin);

        game.Session.State.QuickItemId.ShouldBe(PresentationTestWorld.Coin);
        game.Toolbar.QuickItemId.ShouldBe(PresentationTestWorld.Coin);
        game.Toolbar.QuickItemKey.ShouldBe(PresentationTestWorld.Coin.Value);
        game.Toolbar.QuickItemName.ShouldBe("loc:text.test.coin.name");
        game.Toolbar.QuickItemIconKey.ShouldBe("icon.test.coin");
        game.Toolbar.HasQuickItem.ShouldBeTrue();
        game.Toolbar.SelectQuickItemCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void SelectVerbAndClearTool_PreserveQuickItem()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Toolbar.SelectTool(PresentationTestWorld.Coin);

        game.Toolbar.SelectVerb(PresentationTestWorld.Look);
        game.Toolbar.QuickItemId.ShouldBe(PresentationTestWorld.Coin);
        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Toolbar.ClearTool();
        game.Toolbar.QuickItemId.ShouldBe(PresentationTestWorld.Coin);
        game.Toolbar.HasQuickItem.ShouldBeTrue();
    }

    [Fact]
    public void SelectQuickItem_WhenAvailable_RecallsToolCursorWithoutReplacingQuickItem()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Toolbar.SelectTool(PresentationTestWorld.Coin);
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);

        game.Toolbar.SelectQuickItemCommand.Execute(null);

        game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Toolbar.ActiveVerbId.ShouldBeNull();
        game.Toolbar.CursorKey.ShouldBe("icon.test.coin");
        game.Toolbar.QuickItemId.ShouldBe(PresentationTestWorld.Coin);
        game.Session.State.QuickItemId.ShouldBe(PresentationTestWorld.Coin);
    }

    [Fact]
    public void SelectQuickItem_WhenUnavailable_DoesNotChangeSelection()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);

        game.Toolbar.SelectQuickItem();

        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Use);
        game.Toolbar.QuickItemId.ShouldBeNull();
    }

    [Fact]
    public void ConsumingQuickItem_ClearsActiveToolAndQuickSlot()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Scene.ClickHotspot(PresentationTestWorld.Workbench);
        game.Toolbar.SelectTool(PresentationTestWorld.Coin);
        game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        game.Toolbar.QuickItemId.ShouldBe(PresentationTestWorld.Coin);

        game.Inventory.ActivateItem(PresentationTestWorld.Pills);

        game.Session.State.Inventory.Contains(PresentationTestWorld.Coin).ShouldBeFalse();
        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
        game.Toolbar.QuickItemId.ShouldBeNull();
        game.Toolbar.HasQuickItem.ShouldBeFalse();
        game.Toolbar.SelectQuickItemCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public async Task SessionReplacement_ClearsQuickItemOnNewGameAndRestoresItOnLoad()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Toolbar.SelectTool(PresentationTestWorld.Coin);
        await game.SaveLoad.SaveAsync("slot-1");

        game.Quest.NewGame();
        game.OnSessionReplaced();

        game.Toolbar.QuickItemId.ShouldBeNull();
        game.Toolbar.HasQuickItem.ShouldBeFalse();
        game.Toolbar.SelectQuickItemCommand.CanExecute(null).ShouldBeFalse();

        await game.SaveLoad.LoadCommand.ExecuteAsync("slot-1");

        game.Toolbar.QuickItemId.ShouldBe(PresentationTestWorld.Coin);
        game.Toolbar.QuickItemName.ShouldBe("loc:text.test.coin.name");
        game.Toolbar.QuickItemIconKey.ShouldBe("icon.test.coin");
        game.Toolbar.HasQuickItem.ShouldBeTrue();
        game.Toolbar.SelectQuickItemCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void LanguageChanged_WhenAttached_ReResolvesQuickItemNameAndLabel()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.coin.name"] = "Coin-1",
            [PresentationTexts.ToolbarQuickItem.Value] = "Quick-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGame(localization);
        game.Toolbar.AttachHandlers();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Toolbar.SelectTool(PresentationTestWorld.Coin);
        var changed = new List<string?>();
        game.Toolbar.PropertyChanged += (_, args) => changed.Add(args.PropertyName);
        translations["text.test.coin.name"] = "Coin-2";
        translations[PresentationTexts.ToolbarQuickItem.Value] = "Quick-2";

        TestGameFactory.RaiseLanguageChanged(localization);

        game.Toolbar.QuickItemName.ShouldBe("Coin-2");
        game.Toolbar.QuickItemLabel.ShouldBe("Quick-2");
        changed.ShouldContain(nameof(game.Toolbar.QuickItemName));
        changed.ShouldContain(nameof(game.Toolbar.QuickItemLabel));
        game.Toolbar.DetachHandlers();
        translations["text.test.coin.name"] = "Coin-3";
        translations[PresentationTexts.ToolbarQuickItem.Value] = "Quick-3";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Toolbar.QuickItemName.ShouldBe("Coin-2");
        game.Toolbar.QuickItemLabel.ShouldBe("Quick-2");

        game.Toolbar.AttachHandlers();

        game.Toolbar.QuickItemName.ShouldBe("Coin-3");
        game.Toolbar.QuickItemLabel.ShouldBe("Quick-3");
        game.Toolbar.DetachHandlers();
    }
}
