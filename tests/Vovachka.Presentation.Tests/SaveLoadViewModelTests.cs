using Sanet.Quest;
using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.Presentation.Tests.Fixtures;

namespace Sanet.Vovachka.Presentation.Tests;

public class SaveLoadViewModelTests
{
    [Fact]
    public async Task SaveCommand_WhenExecuted_SavesSlotAndProjectsLocalizedMetadata()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store);

        await game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");

        store.Saves.ShouldContainKey("slot-1");
        game.SaveLoad.IsBusy.ShouldBeFalse();
        game.SaveLoad.HasError.ShouldBeFalse();
        game.SaveLoad.StatusMessage.ShouldBe("loc:ui.save.completed");
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.SaveCompleted);
        var slot = game.SaveLoad.Slots.ShouldHaveSingleItem();
        slot.SlotId.ShouldBe("slot-1");
        slot.Title.ShouldBe("loc:text.test.scene.hall");
        slot.SceneName.ShouldBe("loc:text.test.scene.hall");
        slot.ChapterName.ShouldBe("loc:save.slot.unknown");
        slot.SavedAtUtc.ShouldBe(TestGameFactory.FixedNow);
        slot.SavedAtDisplay.ShouldBe("2026-02-03 04:05");
    }

    [Fact]
    public async Task LoadCommand_WhenSlotExists_RestoresSessionAndResetsPresentation()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store);
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.Door);
        await game.SaveLoad.SaveAsync("slot-1");
        game.NewGameCommand.Execute(null);
        game.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);

        await game.SaveLoad.LoadCommand.ExecuteAsync("slot-1");

        game.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Yard);
        game.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Yard);
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.LoadCompleted);
        game.SaveLoad.StatusMessage.ShouldBe("loc:ui.load.completed");
        game.IsPaused.ShouldBeFalse();
        game.Dialogue.IsActive.ShouldBeFalse();
    }

    [Fact]
    public async Task LoadCommand_WhenSlotMissing_SetsLoadMissingError()
    {
        var game = TestGameFactory.CreateCustomGame();

        await game.SaveLoad.LoadCommand.ExecuteAsync("missing");

        game.SaveLoad.HasError.ShouldBeTrue();
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.LoadMissing);
        game.SaveLoad.ErrorMessage.ShouldBe("loc:ui.load.missing");
        game.SaveLoad.HasStatus.ShouldBeFalse();
        game.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
    }

    [Fact]
    public async Task SaveCommand_WhenStoreThrows_SurfacesSaveFailedError()
    {
        var store = Substitute.For<ISaveStore>();
        store.SaveAsync(Arg.Any<string>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("disk full")));
        var game = TestGameFactory.CreateCustomGame(store: store);

        await game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");

        game.SaveLoad.HasError.ShouldBeTrue();
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.SaveFailed);
        game.SaveLoad.ErrorMessage.ShouldBe("loc:ui.save.failed");
        game.SaveLoad.IsBusy.ShouldBeFalse();
        await store.Received(1).SaveAsync(
            "slot-1",
            Arg.Any<SaveGame>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LoadCommand_WhenStoreThrows_SurfacesLoadFailedError()
    {
        var store = Substitute.For<ISaveStore>();
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<SaveGame?>(new InvalidOperationException("corrupt store")));
        var game = TestGameFactory.CreateCustomGame(store: store);

        await game.SaveLoad.LoadCommand.ExecuteAsync("slot-1");

        game.SaveLoad.HasError.ShouldBeTrue();
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.LoadFailed);
        game.SaveLoad.ErrorMessage.ShouldBe("loc:ui.load.failed");
        game.SaveLoad.IsBusy.ShouldBeFalse();
    }

    [Fact]
    public async Task DeleteCommands_RequestAndCancel_ManageConfirmationState()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store);
        await game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");

        game.SaveLoad.RequestDeleteCommand.Execute("slot-1");
        game.SaveLoad.PendingDeleteSlotId.ShouldBe("slot-1");
        game.SaveLoad.IsDeleteConfirmationOpen.ShouldBeTrue();
        game.SaveLoad.ConfirmationMessage.ShouldBe("loc:ui.delete.confirm");
        game.SaveLoad.ConfirmDeleteCommand.CanExecute(null).ShouldBeTrue();
        game.SaveLoad.CancelDeleteCommand.Execute(null);

        game.SaveLoad.PendingDeleteSlotId.ShouldBeNull();
        game.SaveLoad.IsDeleteConfirmationOpen.ShouldBeFalse();
        game.SaveLoad.ConfirmationMessage.ShouldBeNull();
        game.SaveLoad.ConfirmDeleteCommand.CanExecute(null).ShouldBeFalse();
        store.Saves.ShouldContainKey("slot-1");
    }

    [Fact]
    public async Task ConfirmDeleteCommand_WhenPending_DeletesSlotAndUpdatesStatus()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store);
        await game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");
        game.SaveLoad.RequestDelete("slot-1");

        await game.SaveLoad.ConfirmDeleteCommand.ExecuteAsync();

        store.Saves.ShouldBeEmpty();
        game.SaveLoad.Slots.ShouldBeEmpty();
        game.SaveLoad.IsDeleteConfirmationOpen.ShouldBeFalse();
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.DeleteCompleted);
        game.SaveLoad.StatusMessage.ShouldBe("loc:ui.delete.completed");
        game.SaveLoad.HasError.ShouldBeFalse();
    }

    [Fact]
    public async Task ConfirmDeleteCommand_WhenSlotMissing_SurfacesDeleteFailedError()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store);
        game.SaveLoad.RequestDelete("missing");

        await game.SaveLoad.ConfirmDeleteCommand.ExecuteAsync();

        game.SaveLoad.HasError.ShouldBeTrue();
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.DeleteFailed);
        game.SaveLoad.ErrorMessage.ShouldBe("loc:ui.delete.failed");
    }

    [Fact]
    public async Task RefreshCommand_WhenExecuted_ListsSavesFromStore()
    {
        var store = new InMemorySaveStore();
        var writer = TestGameFactory.CreateCustomGame(store: store);
        await writer.SaveLoad.SaveAsync("slot-1");
        var reader = TestGameFactory.CreateCustomGame(store: store);

        await reader.SaveLoad.RefreshCommand.ExecuteAsync();

        reader.SaveLoad.HasSlots.ShouldBeTrue();
        reader.SaveLoad.IsEmpty.ShouldBeFalse();
        reader.SaveLoad.EmptyMessage.ShouldBe("loc:ui.saves.empty");
        reader.SaveLoad.Slots.ShouldHaveSingleItem().SlotId.ShouldBe("slot-1");
    }

    [Fact]
    public async Task CancelCommand_WhenSaveInProgress_CancelsOperationAndSetsCancelledStatus()
    {
        var store = new DeferredSaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store);

        var saveTask = game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");
        await store.SaveStarted;
        game.SaveLoad.IsBusy.ShouldBeTrue();
        game.SaveLoad.CancelCommand.Execute(null);
        await saveTask;

        game.SaveLoad.IsBusy.ShouldBeFalse();
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.OperationCancelled);
        game.SaveLoad.StatusMessage.ShouldBe("loc:ui.operation.cancelled");
        game.SaveLoad.HasError.ShouldBeFalse();
    }

    [Fact]
    public async Task Commands_ForwardSlotIdsAndTokensToSaveStore()
    {
        var store = Substitute.For<ISaveStore>();
        store.SaveAsync(Arg.Any<string>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<SaveGame?>(null));
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(true));
        var game = TestGameFactory.CreateCustomGame(store: store);
        using var source = new CancellationTokenSource();
        var token = source.Token;

        await game.SaveLoad.SaveAsync("slot-7", token);
        await game.SaveLoad.LoadAsync("slot-7", token);
        await game.SaveLoad.DeleteAsync("slot-7", token);

        await store.Received(1).SaveAsync(
            "slot-7",
            Arg.Any<SaveGame>(),
            Arg.Is<CancellationToken>(forwarded => forwarded.CanBeCanceled));
        await store.Received(1).LoadAsync(
            "slot-7",
            Arg.Is<CancellationToken>(forwarded => forwarded.CanBeCanceled));
        await store.Received(1).DeleteAsync(
            "slot-7",
            Arg.Is<CancellationToken>(forwarded => forwarded.CanBeCanceled));
    }

    [Fact]
    public async Task LoadCommand_WhenSavedMidDialogue_RestoresDialogueAndPausesDialogue()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store);
        game.StartLetterDialogue();
        game.Dialogue.Continue();
        await game.SaveLoad.SaveAsync("slot-1");
        game.NewGameCommand.Execute(null);
        game.Dialogue.IsActive.ShouldBeFalse();

        await game.SaveLoad.LoadCommand.ExecuteAsync("slot-1");

        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.DialogueId.ShouldBe(PresentationTestWorld.LetterDialogue);
        game.Dialogue.Options.ShouldHaveSingleItem().Id.ShouldBe("close");
        game.Session.IsPaused.ShouldBeTrue();
        game.IsPaused.ShouldBeTrue();
    }

    [Fact]
    public async Task AttachHandlers_WhenLanguageChanges_ReResolvesSlotsStatusAndText()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.scene.hall"] = "Hall-1",
            ["ui.save.completed"] = "Saved-1",
            ["ui.delete.confirm"] = "Confirm-1",
            ["ui.saves.empty"] = "Empty-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(localization, store);
        game.SaveLoad.AttachHandlers();
        await game.SaveLoad.RefreshAsync();
        await game.SaveLoad.SaveAsync("slot-1");
        game.SaveLoad.RequestDelete("slot-1");

        translations["text.test.scene.hall"] = "Hall-2";
        translations["ui.save.completed"] = "Saved-2";
        translations["ui.delete.confirm"] = "Confirm-2";
        translations["ui.saves.empty"] = "Empty-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.SaveLoad.Slots.Single().Title.ShouldBe("Hall-2");
        game.SaveLoad.StatusMessage.ShouldBe("Saved-2");
        game.SaveLoad.ConfirmationMessage.ShouldBe("Confirm-2");
        game.SaveLoad.EmptyMessage.ShouldBe("Empty-2");
        game.SaveLoad.DetachHandlers();
        translations["text.test.scene.hall"] = "Hall-3";
        translations["ui.save.completed"] = "Saved-3";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.SaveLoad.Slots.Single().Title.ShouldBe("Hall-2");
        game.SaveLoad.StatusMessage.ShouldBe("Saved-2");
    }

    [Fact]
    public async Task AttachHandlers_WhenDetached_CancelsPendingSaveOperation()
    {
        var store = new DeferredSaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store);
        game.SaveLoad.AttachHandlers();
        var saveTask = game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");
        await store.SaveStarted;

        game.SaveLoad.DetachHandlers();
        await saveTask;

        game.SaveLoad.IsBusy.ShouldBeFalse();
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.OperationCancelled);
    }
}
