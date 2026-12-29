using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class GameScreenBindingTests
{
    // Gum Forms controls require an initialized GumService, so screens cannot be constructed
    // headlessly. These tests verify binder lifecycle and simulate BaseView-driven view-model
    // AttachHandlers/DetachHandlers explicitly.
    [Fact]
    public void Attach_AttachesAllBindersWithoutAttachingViewModelHandlers()
    {
        var game = TestUiFactory.CreateGame();
        using var fixture = CreateFixture(game);

        fixture.Binding.Attach();

        fixture.Binding.IsAttached.ShouldBeTrue();
        fixture.Binding.Scene.IsAttached.ShouldBeTrue();
        fixture.Binding.Toolbar.IsAttached.ShouldBeTrue();
        fixture.Binding.Inventory.IsAttached.ShouldBeTrue();
        fixture.Binding.MessageLog.IsAttached.ShouldBeTrue();
        fixture.Binding.Dialogue.IsAttached.ShouldBeTrue();
        fixture.Binding.GameOver.IsAttached.ShouldBeTrue();
        fixture.Binding.SaveLoad.IsAttached.ShouldBeTrue();
        fixture.Binding.Menu.IsAttached.ShouldBeTrue();
        fixture.Binding.Settings.IsAttached.ShouldBeTrue();
    }

    [Fact]
    public void Attach_DoesNotAttachViewModelHandlers()
    {
        var translations = new Dictionary<string, string>
        {
            ["scene.home.hall.name"] = "Hall-1"
        };
        var localization = TestUiFactory.CreateLocalization(translations);
        var game = TestUiFactory.CreateGame(localization);
        using var fixture = CreateFixture(game);

        fixture.Binding.Attach();
        fixture.Visuals.Scene.ClearReceivedCalls();
        translations["scene.home.hall.name"] = "Hall-2";
        TestUiFactory.RaiseLanguageChanged(localization);

        fixture.Visuals.Scene.DidNotReceive().SetSceneHeader(
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<string?>());
        game.Scene.SceneName.ShouldBe("Hall-1");
    }

    [Fact]
    public void LanguageChanged_WhenAttached_UpdatesBoundTexts()
    {
        var translations = new Dictionary<string, string>
        {
            ["scene.home.hall.name"] = "Hall-1",
            ["ui.toolbar.inventory"] = "Inventory-1",
            ["ui.toolbar.menu"] = "Menu-1",
            ["ui.toolbar.save"] = "Save-1"
        };
        var localization = TestUiFactory.CreateLocalization(translations);
        var game = TestUiFactory.CreateGame(localization);
        using var fixture = CreateFixture(game);
        game.AttachHandlers();
        fixture.Binding.Attach();

        translations["scene.home.hall.name"] = "Hall-2";
        translations["ui.toolbar.inventory"] = "Inventory-2";
        TestUiFactory.RaiseLanguageChanged(localization);

        fixture.Visuals.Scene.Received().SetSceneHeader(
            Scenes.HomeHall.Value,
            "Hall-2",
            Assets.HallwayBackground);
        fixture.Visuals.Toolbar.Received().SetLabels(new ToolbarLabels(
            "Inventory-2",
            "Menu-1",
            "Save-1",
            "ui.toolbar.quick-item"));
        game.DetachHandlers();
    }

    [Fact]
    public async Task LanguageChanged_WhenAttached_UpdatesCollectionItemTexts()
    {
        var translations = new Dictionary<string, string>
        {
            ["scene.home.hall.name"] = "Hall-1",
            ["hall.bag.taken"] = "Bag-1",
            ["hall.wardrobe.look"] = "Look-1",
            ["item.letter.name"] = "Letter-1",
            ["document.grandfather-letter.close"] = "Close-1"
        };
        var localization = TestUiFactory.CreateLocalization(translations);
        var game = TestUiFactory.CreateGame(localization);
        using var fixture = CreateFixture(game);
        game.AttachHandlers();
        fixture.Binding.Attach();
        var entries = new List<MessageVisualState>();
        fixture.Visuals.MessageLog.When(target =>
                target.SetEntries(Arg.Any<IReadOnlyList<MessageVisualState>>()))
            .Do(call =>
            {
                entries.Clear();
                entries.AddRange(call.Arg<IReadOnlyList<MessageVisualState>>());
            });
        fixture.Visuals.MessageLog.When(target =>
                target.UpdateEntry(Arg.Any<MessageVisualState>()))
            .Do(call =>
            {
                var updated = call.Arg<MessageVisualState>();
                var index = entries.FindIndex(entry => entry.Id == updated.Id);
                if (index >= 0)
                {
                    entries[index] = updated;
                }
            });
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        game.Toolbar.SelectVerb(Verbs.Look);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        await game.SaveLoad.SaveAsync("slot-1");
        game.Inventory.LookAtItem(Items.Letter);
        game.Dialogue.ContinueLabel.ShouldBe("Close-1");
        IReadOnlyList<InventoryItemVisualState>? items = null;
        IReadOnlyList<SaveSlotVisualState>? slots = null;
        fixture.Visuals.Inventory.When(target =>
                target.SetItems(Arg.Any<IReadOnlyList<InventoryItemVisualState>>()))
            .Do(call => items = call.Arg<IReadOnlyList<InventoryItemVisualState>>());
        fixture.Visuals.SaveLoad.When(target =>
                target.SetSlots(Arg.Any<IReadOnlyList<SaveSlotVisualState>>()))
            .Do(call => slots = call.Arg<IReadOnlyList<SaveSlotVisualState>>());

        translations["scene.home.hall.name"] = "Hall-2";
        translations["hall.bag.taken"] = "Bag-2";
        translations["hall.wardrobe.look"] = "Look-2";
        translations["item.letter.name"] = "Letter-2";
        translations["document.grandfather-letter.close"] = "Close-2";
        TestUiFactory.RaiseLanguageChanged(localization);

        entries.ShouldContain(entry => entry.Text == "Bag-2");
        entries.ShouldContain(entry => entry.Text == "Look-2");
        entries[0].IsNewest.ShouldBeTrue();
        items.ShouldNotBeNull();
        items.ShouldContain(item => item.Name == "Letter-2");
        slots.ShouldNotBeNull();
        slots.ShouldContain(slot => slot.Title == "Hall-2");
        game.Dialogue.ContinueLabel.ShouldBe("Close-2");
        game.DetachHandlers();
    }

    [Fact]
    public void Detach_CleansUpBinderSubscriptionsWithoutDetachingViewModelHandlers()
    {
        var translations = new Dictionary<string, string>
        {
            ["scene.home.hall.name"] = "Hall-1"
        };
        var localization = TestUiFactory.CreateLocalization(translations);
        var game = TestUiFactory.CreateGame(localization);
        using var fixture = CreateFixture(game);
        game.AttachHandlers();
        fixture.Binding.Attach();
        fixture.Binding.Detach();
        fixture.Visuals.Scene.ClearReceivedCalls();

        translations["scene.home.hall.name"] = "Hall-2";
        TestUiFactory.RaiseLanguageChanged(localization);
        var viewport = SceneViewportProjection.Fit(
            UiStyles.SceneViewportWidth,
            UiStyles.SceneViewportHeight,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);
        fixture.Visuals.Scene.SceneClicked += Raise.Event<Action<ScenePointer>>(
            new ScenePointer(viewport.Width / 2, viewport.Height / 2, viewport.Width, viewport.Height));

        fixture.Binding.IsAttached.ShouldBeFalse();
        fixture.Binding.Scene.IsAttached.ShouldBeFalse();
        game.Scene.SceneName.ShouldBe("Hall-2");
        fixture.Visuals.Scene.DidNotReceive().SetSceneHeader(
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<string?>());
        game.Scene.HeroIsMoving.ShouldBeFalse();
        game.DetachHandlers();
    }

    [Fact]
    public void OverlayState_FollowsViewModelState()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallBag(game);
        using var fixture = CreateFixture(game);
        fixture.Binding.Attach();

        fixture.Binding.OverlayState.ShouldBe(new GameOverlayState(false, false, false, false, false, true));

        game.OpenMenuCommand.Execute(null);
        fixture.Binding.OverlayState.MenuVisible.ShouldBeTrue();
        fixture.Binding.OverlayState.AnyOverlayVisible.ShouldBeTrue();
        game.CloseMenuCommand.Execute(null);
        fixture.Binding.OverlayState.MenuVisible.ShouldBeFalse();

        game.Inventory.OpenCommand.Execute(null);
        fixture.Binding.OverlayState.InventoryVisible.ShouldBeTrue();
        fixture.Binding.OverlayState.AnyOverlayVisible.ShouldBeTrue();
        game.Inventory.CloseCommand.Execute(null);
        fixture.Binding.OverlayState.InventoryVisible.ShouldBeFalse();

        game.SaveLoad.OpenCommand.Execute(null);
        fixture.Binding.OverlayState.SaveLoadVisible.ShouldBeTrue();
        fixture.Binding.OverlayState.AnyOverlayVisible.ShouldBeTrue();
        game.SaveLoad.CloseCommand.Execute(null);
        fixture.Binding.OverlayState.SaveLoadVisible.ShouldBeFalse();
        fixture.Binding.OverlayState.AnyOverlayVisible.ShouldBeFalse();

        game.OpenMenuCommand.Execute(null);
        game.OpenSettingsCommand.Execute(null);
        fixture.Binding.OverlayState.SettingsVisible.ShouldBeTrue();
        fixture.Binding.OverlayState.MenuVisible.ShouldBeTrue();
        fixture.Binding.OverlayState.AnyOverlayVisible.ShouldBeTrue();
        fixture.Binding.OverlayState.CanAcceptGameplayInput.ShouldBeFalse();
        fixture.Binding.Settings.Close();
        fixture.Binding.OverlayState.SettingsVisible.ShouldBeFalse();
        fixture.Binding.OverlayState.MenuVisible.ShouldBeTrue();
        game.CloseMenuCommand.Execute(null);
    }

    [Fact]
    public void OverlayState_WhenFailureEndingReached_ShowsGameOverAndLocksInput()
    {
        var game = TestUiFactory.CreateGame();
        using var fixture = CreateFixture(game);
        fixture.Binding.Attach();

        TestUiFactory.EndWithSuicide(game);

        fixture.Binding.OverlayState.GameOverVisible.ShouldBeTrue();
        fixture.Binding.OverlayState.AnyOverlayVisible.ShouldBeTrue();
        fixture.Binding.CanAcceptGameplayInput.ShouldBeFalse();
    }

    [Fact]
    public void OverlayState_WhenEventFeedHasEntries_RemainsNonBlocking()
    {
        var game = TestUiFactory.CreateGame();
        using var fixture = CreateFixture(game);
        fixture.Binding.Attach();
        game.Toolbar.SelectVerb(Verbs.Look);

        game.Scene.ClickHotspot(Hotspots.HallWardrobe);

        game.MessageLog.HasEntries.ShouldBeTrue();
        fixture.Binding.OverlayState.AnyOverlayVisible.ShouldBeFalse();
        fixture.Binding.OverlayState.CanAcceptGameplayInput.ShouldBeTrue();
    }

    private static Fixture CreateFixture(
        Sanet.Vovachka.Presentation.ViewModels.GameViewModel game)
    {
        var visuals = new Visuals();
        var binding = new GameScreenBinding(
            game,
            visuals.Scene,
            visuals.Toolbar,
            visuals.Inventory,
            visuals.MessageLog,
            visuals.Dialogue,
            visuals.GameOver,
            visuals.SaveLoad,
            visuals.Menu,
            visuals.Settings);
        return new Fixture(binding, visuals);
    }

    private sealed class Visuals
    {
        public ISceneVisual Scene { get; } = Substitute.For<ISceneVisual>();

        public IToolbarVisual Toolbar { get; } = Substitute.For<IToolbarVisual>();

        public IInventoryVisual Inventory { get; } = Substitute.For<IInventoryVisual>();

        public IMessageLogVisual MessageLog { get; } = Substitute.For<IMessageLogVisual>();

        public IDialogueVisual Dialogue { get; } = Substitute.For<IDialogueVisual>();

        public IGameOverVisual GameOver { get; } = Substitute.For<IGameOverVisual>();

        public ISaveLoadVisual SaveLoad { get; } = Substitute.For<ISaveLoadVisual>();

        public IMenuVisual Menu { get; } = Substitute.For<IMenuVisual>();

        public ISettingsVisual Settings { get; } = Substitute.For<ISettingsVisual>();
    }

    private sealed class Fixture : IDisposable
    {
        public Fixture(GameScreenBinding binding, Visuals visuals)
        {
            Binding = binding;
            Visuals = visuals;
        }

        public GameScreenBinding Binding { get; }

        public Visuals Visuals { get; }

        public void Dispose() => Binding.Dispose();
    }
}
