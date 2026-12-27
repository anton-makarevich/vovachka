using Sanet.Localization;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game;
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
}
