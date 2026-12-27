using Sanet.Quest.Definitions;
using Sanet.Quest.Persistence;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.State;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class SaveLoadViewModelTests
{
    [Fact]
    public async Task SaveCommand_WhenExecuted_SavesSlotAndProjectsLocalizedMetadata()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);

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
        slot.ChapterName.ShouldBe("loc:chapter.act1.name");
        slot.SavedAtUtc.ShouldBe(TestGameFactory.FixedNow);
        slot.WrittenAtUtc.ShouldBe(TestGameFactory.FixedNow);
        slot.SavedAtDisplay.ShouldBe("2026-02-03 04:05");
        slot.WrittenAtDisplay.ShouldBe("2026-02-03 04:05");
        slot.SaveId.ShouldNotBeNullOrWhiteSpace();
        slot.IsCompatible.ShouldBeTrue();
        store.GetMetadata("slot-1")!.SaveId.ShouldBe(slot.SaveId);
    }

    [Fact]
    public async Task SaveNewCommand_WhenExecuted_AllocatesSlotAndProjectsMetadata()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);
        await game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.Door);

        await game.SaveLoad.SaveNewCommand.ExecuteAsync();

        game.SaveLoad.IsBusy.ShouldBeFalse();
        game.SaveLoad.HasError.ShouldBeFalse();
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.SaveCompleted);
        game.SaveLoad.Slots.Count.ShouldBe(2);
        game.SaveLoad.Slots[0].SlotId.ShouldBe("slot-1");
        game.SaveLoad.Slots[1].SlotId.ShouldBe("slot-2");
        store.Saves.ShouldContainKey("slot-1");
        store.Saves.ShouldContainKey("slot-2");
    }

    [Fact]
    public async Task LoadCommand_WhenSlotExists_RestoresSessionAndResetsPresentation()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.Door);
        await game.SaveLoad.SaveAsync("slot-1");
        game.Quest.NewGame();
        game.OnSessionReplaced();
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
    public async Task LoadCommand_WhenSaveInvalid_SetsLoadFailedError()
    {
        var store = new InMemorySaveStore();
        var invalidBook = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(),
            store.Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var invalid = invalidBook.Session.CreateSave() with { FormatVersion = 99 };
        var metadata = SaveSlotMetadata.FromSaveGame(
            "slot-bad",
            invalid,
            TestGameFactory.FixedNow,
            "save-bad");
        await store.Store.SaveAsync(metadata, invalid);
        var game = TestGameFactory.CreateCustomGame(store: store.Store);

        await game.SaveLoad.LoadCommand.ExecuteAsync("slot-bad");

        game.SaveLoad.HasError.ShouldBeTrue();
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.LoadFailed);
        game.SaveLoad.ErrorMessage.ShouldBe("loc:ui.load.failed");
        game.SaveLoad.HasStatus.ShouldBeFalse();
        game.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
    }

    [Fact]
    public async Task LoadCommand_WhenSuperseded_IgnoresResultWithoutErrorOrStatus()
    {
        var store = new DeferredLoadStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var snapshot = store.Saves["slot-1"];
        var reader = TestGameFactory.CreateCustomGame(store: store.Store);

        var loadTask = reader.SaveLoad.LoadCommand.ExecuteAsync("slot-1");
        await store.LoadStarted("slot-1");
        reader.Quest.NewGame();
        store.CompleteLoad("slot-1", snapshot);
        await loadTask;

        reader.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
        reader.SaveLoad.HasError.ShouldBeFalse();
        reader.SaveLoad.HasStatus.ShouldBeFalse();
        reader.SaveLoad.IsBusy.ShouldBeFalse();
    }

    [Fact]
    public async Task LoadCommand_WhenNewGameStartsWhileLoadPending_DoesNotReplaceNewerSession()
    {
        var store = new DeferredLoadStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var snapshot = store.Saves["slot-1"];
        var reader = TestGameFactory.CreateCustomGame(store: store.Store);

        var loadTask = reader.SaveLoad.LoadCommand.ExecuteAsync("slot-1");
        await store.LoadStarted("slot-1");
        reader.Quest.NewGame();
        reader.OnSessionReplaced();
        store.CompleteLoad("slot-1", snapshot);
        await loadTask;

        reader.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
        reader.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Hall);
        reader.SaveLoad.IsBusy.ShouldBeFalse();
        reader.SaveLoad.HasError.ShouldBeFalse();
    }

    [Fact]
    public async Task SaveCommand_WhenStoreThrows_SurfacesSaveFailedErrorAndLastException()
    {
        var expected = new InvalidOperationException("disk full");
        var store = Substitute.For<ISaveStore>();
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(expected));
        var game = TestGameFactory.CreateCustomGame(store: store);

        await game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");

        game.SaveLoad.HasError.ShouldBeTrue();
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.SaveFailed);
        game.SaveLoad.ErrorMessage.ShouldBe("loc:ui.save.failed");
        game.SaveLoad.LastException.ShouldBeSameAs(expected);
        game.SaveLoad.IsBusy.ShouldBeFalse();
        await store.Received(1).SaveAsync(
            Arg.Is<SaveSlotMetadata>(metadata => metadata.SlotId == "slot-1"),
            Arg.Any<SaveGame>(),
            Arg.Is<CancellationToken>(forwarded => forwarded.CanBeCanceled));
    }

    [Fact]
    public async Task LoadCommand_WhenStoreThrows_SurfacesLoadFailedErrorAndLastException()
    {
        var expected = new InvalidOperationException("corrupt store");
        var store = Substitute.For<ISaveStore>();
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<SaveGame?>(expected));
        var game = TestGameFactory.CreateCustomGame(store: store);

        await game.SaveLoad.LoadCommand.ExecuteAsync("slot-1");

        game.SaveLoad.HasError.ShouldBeTrue();
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.LoadFailed);
        game.SaveLoad.ErrorMessage.ShouldBe("loc:ui.load.failed");
        game.SaveLoad.LastException.ShouldBeSameAs(expected);
        game.SaveLoad.IsBusy.ShouldBeFalse();
    }

    [Fact]
    public async Task DeleteCommands_RequestAndCancel_ManageConfirmationAndIdentity()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);
        await game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");
        var saveId = store.GetMetadata("slot-1")!.SaveId;

        game.SaveLoad.RequestDeleteCommand.Execute("slot-1");
        game.SaveLoad.PendingDeleteSlotId.ShouldBe("slot-1");
        game.SaveLoad.PendingDeleteSaveId.ShouldBe(saveId);
        game.SaveLoad.IsDeleteConfirmationOpen.ShouldBeTrue();
        game.SaveLoad.ConfirmationMessage.ShouldBe("loc:ui.delete.confirm");
        game.SaveLoad.ConfirmDeleteCommand.CanExecute(null).ShouldBeTrue();
        game.SaveLoad.CancelDeleteCommand.Execute(null);

        game.SaveLoad.PendingDeleteSlotId.ShouldBeNull();
        game.SaveLoad.PendingDeleteSaveId.ShouldBeNull();
        game.SaveLoad.IsDeleteConfirmationOpen.ShouldBeFalse();
        game.SaveLoad.ConfirmationMessage.ShouldBeNull();
        game.SaveLoad.ConfirmDeleteCommand.CanExecute(null).ShouldBeFalse();
        store.Saves.ShouldContainKey("slot-1");
    }

    [Fact]
    public async Task ConfirmDeleteCommand_WhenPending_DeletesCapturedIdentityAndUpdatesStatus()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);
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
    public async Task ConfirmDeleteCommand_WhenSlotReplacedWhilePromptOpen_PreservesReplacementAndReportsStale()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);
        await game.SaveLoad.SaveAsync("slot-1");
        var originalSaveId = store.GetMetadata("slot-1")!.SaveId;
        game.SaveLoad.RequestDelete("slot-1");
        var replacement = await game.Quest.SaveAsync("slot-1");
        replacement.SaveId.ShouldNotBe(originalSaveId);

        await game.SaveLoad.ConfirmDeleteCommand.ExecuteAsync();

        store.Saves.ShouldContainKey("slot-1");
        store.GetMetadata("slot-1")!.SaveId.ShouldBe(replacement.SaveId);
        game.SaveLoad.Slots.ShouldHaveSingleItem().SaveId.ShouldBe(replacement.SaveId);
        game.SaveLoad.HasError.ShouldBeTrue();
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.DeleteStale);
        game.SaveLoad.ErrorMessage.ShouldBe("loc:ui.delete.stale");
    }

    [Fact]
    public async Task SaveCommand_WhenSlotChangedDuringConfirmation_InvalidatesPendingDelete()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);
        await game.SaveLoad.SaveAsync("slot-1");
        game.SaveLoad.RequestDelete("slot-1");

        await game.SaveLoad.SaveAsync("slot-1");

        game.SaveLoad.PendingDeleteSlotId.ShouldBeNull();
        game.SaveLoad.PendingDeleteSaveId.ShouldBeNull();
        game.SaveLoad.IsDeleteConfirmationOpen.ShouldBeFalse();
        game.SaveLoad.ConfirmDeleteCommand.CanExecute(null).ShouldBeFalse();
        store.Saves.ShouldContainKey("slot-1");
    }

    [Fact]
    public void RequestDelete_WhenSlotMissing_SetsDeleteFailedAndNoConfirmation()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.SaveLoad.RequestDelete("missing");

        game.SaveLoad.IsDeleteConfirmationOpen.ShouldBeFalse();
        game.SaveLoad.ConfirmDeleteCommand.CanExecute(null).ShouldBeFalse();
        game.SaveLoad.HasError.ShouldBeTrue();
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.DeleteFailed);
    }

    [Fact]
    public async Task RefreshCommand_WhenExecuted_ListsSavesFromStore()
    {
        var store = new InMemorySaveStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        await writer.SaveLoad.SaveAsync("slot-1");
        var reader = TestGameFactory.CreateCustomGame(store: store.Store);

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
        var game = TestGameFactory.CreateCustomGame(store: store.Store);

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
    public async Task OperationOwnership_WhenSupersededSaveCompletes_DoesNotClearBusyOrStatus()
    {
        var saveStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var saveCompletion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var listStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var listCompletion = new TaskCompletionSource<IReadOnlyList<SaveSlotMetadata>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var store = Substitute.For<ISaveStore>();
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                saveStarted.TrySetResult();
                return saveCompletion.Task;
            });
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                listStarted.TrySetResult();
                return listCompletion.Task;
            });
        var game = TestGameFactory.CreateCustomGame(store: store);

        var saveTask = game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");
        await saveStarted.Task;
        var refreshTask = game.SaveLoad.RefreshCommand.ExecuteAsync();
        await listStarted.Task;
        saveCompletion.TrySetResult();
        await saveTask;

        game.SaveLoad.IsBusy.ShouldBeTrue();
        game.SaveLoad.StatusMessage.ShouldBeNull();
        game.SaveLoad.HasError.ShouldBeFalse();
        listCompletion.TrySetResult([]);
        await refreshTask;
        game.SaveLoad.IsBusy.ShouldBeFalse();
    }

    [Fact]
    public async Task OperationOwnership_WhenSupersededSaveCancels_DoesNotOverwriteNewerStatus()
    {
        var saveStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var saveCompletion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var listStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var listCompletion = new TaskCompletionSource<IReadOnlyList<SaveSlotMetadata>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var store = Substitute.For<ISaveStore>();
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(call => DeferredSaveAsync(saveStarted, saveCompletion, call.Arg<CancellationToken>()));
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                listStarted.TrySetResult();
                return listCompletion.Task;
            });
        var game = TestGameFactory.CreateCustomGame(store: store);

        var saveTask = game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");
        await saveStarted.Task;
        var refreshTask = game.SaveLoad.RefreshCommand.ExecuteAsync();
        await listStarted.Task;
        await saveTask;

        game.SaveLoad.IsBusy.ShouldBeTrue();
        game.SaveLoad.StatusMessage.ShouldBeNull();
        game.SaveLoad.HasError.ShouldBeFalse();
        listCompletion.TrySetResult([]);
        await refreshTask;
        game.SaveLoad.IsBusy.ShouldBeFalse();
        game.SaveLoad.StatusMessage.ShouldBeNull();
    }

    [Fact]
    public async Task LoadAsync_WhenSupersededAfterCommit_ReprojectsCommittedSession()
    {
        var store = new DeferredLoadStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var snapshot = store.Saves["slot-1"];
        var reader = TestGameFactory.CreateCustomGame(store: store.Store);
        reader.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
        var previousContext = SynchronizationContext.Current;
        var context = new QueueingSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(context);
        try
        {
            var loadTask = reader.SaveLoad.LoadAsync("slot-1");
            store.LoadStarted("slot-1").IsCompleted.ShouldBeTrue();
            store.CompleteLoad("slot-1", snapshot);
            context.WaitForPost();
            reader.Quest.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Yard);
            reader.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
            var refreshTask = reader.SaveLoad.RefreshAsync();
            refreshTask.IsCompleted.ShouldBeTrue();
            context.RunAll();
            loadTask.IsCompleted.ShouldBeTrue();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previousContext);
        }

        reader.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Yard);
        reader.SaveLoad.StatusMessageKey.ShouldBeNull();
        reader.SaveLoad.HasError.ShouldBeFalse();
        reader.SaveLoad.IsBusy.ShouldBeFalse();
    }

    [Fact]
    public async Task SaveAsync_WhenSupersededAfterStorageCommit_StillAddsSlot()
    {
        var inner = new InMemorySaveStore();
        var committed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.ListAsync(call.Arg<CancellationToken>()));
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.LoadAsync(
                call.ArgAt<string>(0),
                call.ArgAt<CancellationToken>(1)));
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.DeleteAsync(
                call.ArgAt<string>(0),
                call.ArgAt<string>(1),
                call.ArgAt<CancellationToken>(2)));
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await inner.Store.SaveAsync(
                    call.ArgAt<SaveSlotMetadata>(0),
                    call.ArgAt<SaveGame>(1),
                    call.ArgAt<CancellationToken>(2));
                committed.TrySetResult();
                await release.Task;
            });
        var game = TestGameFactory.CreateCustomGame(store: store);

        var saveTask = game.SaveLoad.SaveAsync("slot-1");
        await committed.Task;
        await game.SaveLoad.RefreshAsync();
        release.TrySetResult();
        await saveTask;

        game.SaveLoad.Slots.ShouldContain(slot => slot.SlotId == "slot-1");
        game.SaveLoad.StatusMessageKey.ShouldBeNull();
    }

    [Fact]
    public async Task DeleteAsync_WhenSupersededAfterStorageCommit_StillRemovesSlot()
    {
        var inner = new InMemorySaveStore();
        var committed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.ListAsync(call.Arg<CancellationToken>()));
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.LoadAsync(
                call.ArgAt<string>(0),
                call.ArgAt<CancellationToken>(1)));
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.SaveAsync(
                call.ArgAt<SaveSlotMetadata>(0),
                call.ArgAt<SaveGame>(1),
                call.ArgAt<CancellationToken>(2)));
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                var deleted = await inner.Store.DeleteAsync(
                    call.ArgAt<string>(0),
                    call.ArgAt<string>(1),
                    call.ArgAt<CancellationToken>(2));
                committed.TrySetResult();
                await release.Task;
                return deleted;
            });
        var game = TestGameFactory.CreateCustomGame(store: store);
        await game.SaveLoad.SaveAsync("slot-1");
        var saveId = inner.GetMetadata("slot-1")!.SaveId;
        game.SaveLoad.Slots.ShouldHaveSingleItem();

        var deleteTask = game.SaveLoad.DeleteAsync("slot-1", saveId);
        await committed.Task;
        await game.SaveLoad.RefreshAsync();
        release.TrySetResult();
        await deleteTask;

        game.SaveLoad.Slots.ShouldBeEmpty();
        game.SaveLoad.StatusMessageKey.ShouldBeNull();
    }

    [Fact]
    public async Task DeleteAsync_WhenIncompatibleSlotNotCached_DeletesFromStore()
    {
        var store = new InMemorySaveStore();
        var invalidBook = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(),
            store.Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var invalid = invalidBook.Session.CreateSave() with { FormatVersion = 99 };
        var metadata = SaveSlotMetadata.FromSaveGame(
            "slot-bad",
            invalid,
            TestGameFactory.FixedNow,
            "save-bad");
        await store.Store.SaveAsync(metadata, invalid);
        var game = TestGameFactory.CreateCustomGame(store: store.Store);
        game.SaveLoad.Slots.ShouldBeEmpty();

        await game.SaveLoad.DeleteAsync("slot-bad");

        store.Saves.ShouldBeEmpty();
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.DeleteCompleted);
        game.SaveLoad.HasError.ShouldBeFalse();
    }

    [Fact]
    public async Task Commands_ForwardSlotIdsAndTokensToSaveStore()
    {
        var store = Substitute.For<ISaveStore>();
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<SaveGame?>(null));
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(true));
        var game = TestGameFactory.CreateCustomGame(store: store);
        using var source = new CancellationTokenSource();
        var token = source.Token;

        await game.SaveLoad.SaveAsync("slot-7", token);
        await game.SaveLoad.LoadAsync("slot-7", token);
        await game.SaveLoad.DeleteAsync("slot-7", "save-7", token);

        await store.Received(1).SaveAsync(
            Arg.Is<SaveSlotMetadata>(metadata => metadata.SlotId == "slot-7"),
            Arg.Any<SaveGame>(),
            Arg.Is<CancellationToken>(forwarded => forwarded.CanBeCanceled));
        await store.Received(1).LoadAsync(
            "slot-7",
            Arg.Is<CancellationToken>(forwarded => forwarded.CanBeCanceled));
        await store.Received(1).DeleteAsync(
            "slot-7",
            "save-7",
            Arg.Is<CancellationToken>(forwarded => forwarded.CanBeCanceled));
    }

    [Fact]
    public async Task LoadCommand_WhenSavedMidDialogue_RestoresDialogueAndPausesDialogue()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);
        game.StartLetterDialogue();
        game.Dialogue.Continue();
        await game.SaveLoad.SaveAsync("slot-1");
        game.Quest.NewGame();
        game.OnSessionReplaced();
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
        var game = TestGameFactory.CreateCustomGame(localization, store.Store);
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
    public async Task AttachHandlers_WhenDetached_InvalidatesPendingSaveOperation()
    {
        var store = new DeferredSaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);
        game.SaveLoad.AttachHandlers();
        var saveTask = game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");
        await store.SaveStarted;

        game.SaveLoad.DetachHandlers();
        await saveTask;

        game.SaveLoad.IsBusy.ShouldBeFalse();
        game.SaveLoad.StatusMessage.ShouldBeNull();
        game.SaveLoad.HasError.ShouldBeFalse();
    }

    [Fact]
    public async Task LoadCommand_WhenNewerLoadStarts_SupersedesOlderLoad()
    {
        var store = new DeferredLoadStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-old");
        writer.Quest.NewGame();
        writer.OnSessionReplaced();
        await writer.SaveLoad.SaveAsync("slot-new");
        var oldSnapshot = store.Saves["slot-old"];
        var newSnapshot = store.Saves["slot-new"];
        var reader = TestGameFactory.CreateCustomGame(store: store.Store);
        reader.Toolbar.SelectVerb(PresentationTestWorld.Use);
        reader.Scene.ClickHotspot(PresentationTestWorld.Door);
        reader.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Yard);

        var oldLoadTask = reader.SaveLoad.LoadCommand.ExecuteAsync("slot-old");
        await store.LoadStarted("slot-old");
        var newLoadTask = reader.SaveLoad.LoadCommand.ExecuteAsync("slot-new");
        await store.LoadStarted("slot-new");
        store.CompleteLoad("slot-old", oldSnapshot);
        store.CompleteLoad("slot-new", newSnapshot);
        await Task.WhenAll(oldLoadTask, newLoadTask);

        reader.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
        reader.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.LoadCompleted);
        reader.SaveLoad.IsBusy.ShouldBeFalse();
    }

    [Fact]
    public async Task LoadAsync_WhenNewGameAndMenuOpenBeforeContinuation_PreservesNewerMenuAndPause()
    {
        var store = new DeferredLoadStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var snapshot = store.Saves["slot-1"];
        var reader = TestGameFactory.CreateCustomGame(store: store.Store);
        var previousContext = SynchronizationContext.Current;
        var context = new QueueingSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(context);
        var loadTask = Task.CompletedTask;
        try
        {
            loadTask = reader.SaveLoad.LoadAsync("slot-1");
            store.LoadStarted("slot-1").IsCompleted.ShouldBeTrue();
            store.CompleteLoad("slot-1", snapshot);
            context.WaitForPost();
            reader.Quest.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Yard);
            reader.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);

            reader.SaveLoad.DetachHandlers();
            reader.Quest.NewGame();
            reader.OnSessionReplaced();
            reader.OpenMenu().Accepted.ShouldBeTrue();
            reader.IsMenuOpen.ShouldBeTrue();
            reader.Session.IsPaused.ShouldBeTrue();

            context.RunAll();
            loadTask.IsCompleted.ShouldBeTrue();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previousContext);
        }

        await loadTask;
        reader.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
        reader.IsMenuOpen.ShouldBeTrue();
        reader.Session.IsPaused.ShouldBeTrue();
        reader.SaveLoad.IsBusy.ShouldBeFalse();
        reader.SaveLoad.StatusMessageKey.ShouldBeNull();
        reader.IsBusy.ShouldBeFalse();
        reader.CloseMenu().Accepted.ShouldBeTrue();
        reader.IsMenuOpen.ShouldBeFalse();
        reader.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public async Task SaveAsync_WhenNewerSaveSupersedesCompletion_KeepsNewerSlotAndPendingDelete()
    {
        var inner = new InMemorySaveStore();
        var firstCommitted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseFirst = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var saveCalls = 0;
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.ListAsync(call.Arg<CancellationToken>()));
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.LoadAsync(
                call.ArgAt<string>(0),
                call.ArgAt<CancellationToken>(1)));
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.DeleteAsync(
                call.ArgAt<string>(0),
                call.ArgAt<string>(1),
                call.ArgAt<CancellationToken>(2)));
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await inner.Store.SaveAsync(
                    call.ArgAt<SaveSlotMetadata>(0),
                    call.ArgAt<SaveGame>(1),
                    call.ArgAt<CancellationToken>(2));
                if (Interlocked.Increment(ref saveCalls) == 1)
                {
                    firstCommitted.TrySetResult();
                    await releaseFirst.Task;
                }
            });
        var game = TestGameFactory.CreateCustomGame(store: store);

        var olderSaveTask = game.SaveLoad.SaveAsync("slot-1");
        await firstCommitted.Task;
        await game.SaveLoad.SaveAsync("slot-1");
        var newerSaveId = inner.GetMetadata("slot-1")!.SaveId;
        game.SaveLoad.Slots.ShouldHaveSingleItem().SaveId.ShouldBe(newerSaveId);
        game.SaveLoad.RequestDelete("slot-1");
        releaseFirst.TrySetResult();
        await olderSaveTask;

        var slot = game.SaveLoad.Slots.ShouldHaveSingleItem();
        slot.SaveId.ShouldBe(newerSaveId);
        game.SaveLoad.PendingDeleteSlotId.ShouldBe("slot-1");
        game.SaveLoad.PendingDeleteSaveId.ShouldBe(newerSaveId);
        game.SaveLoad.IsDeleteConfirmationOpen.ShouldBeTrue();
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.SaveCompleted);
    }

    [Fact]
    public async Task SaveAsync_WhenNewerDeleteSupersedesCompletion_DoesNotRestoreDeletedSlot()
    {
        var inner = new InMemorySaveStore();
        var firstCommitted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseFirst = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var saveCalls = 0;
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.ListAsync(call.Arg<CancellationToken>()));
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.LoadAsync(
                call.ArgAt<string>(0),
                call.ArgAt<CancellationToken>(1)));
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.DeleteAsync(
                call.ArgAt<string>(0),
                call.ArgAt<string>(1),
                call.ArgAt<CancellationToken>(2)));
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await inner.Store.SaveAsync(
                    call.ArgAt<SaveSlotMetadata>(0),
                    call.ArgAt<SaveGame>(1),
                    call.ArgAt<CancellationToken>(2));
                if (Interlocked.Increment(ref saveCalls) == 1)
                {
                    firstCommitted.TrySetResult();
                    await releaseFirst.Task;
                }
            });
        var game = TestGameFactory.CreateCustomGame(store: store);

        var olderSaveTask = game.SaveLoad.SaveAsync("slot-1");
        await firstCommitted.Task;
        await game.SaveLoad.DeleteAsync("slot-1");
        game.SaveLoad.Slots.ShouldBeEmpty();
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.DeleteCompleted);
        releaseFirst.TrySetResult();
        await olderSaveTask;

        inner.Saves.ShouldBeEmpty();
        game.SaveLoad.Slots.ShouldBeEmpty();
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.DeleteCompleted);
    }

    [Fact]
    public async Task DeleteAsync_WhenNewerSaveRecreatesUncachedSlot_StaleCompletionKeepsReplacement()
    {
        var inner = new InMemorySaveStore();
        var invalidBook = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(),
            inner.Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var invalid = invalidBook.Session.CreateSave() with { FormatVersion = 99 };
        var metadata = SaveSlotMetadata.FromSaveGame(
            "slot-bad",
            invalid,
            TestGameFactory.FixedNow,
            "save-bad");
        await inner.Store.SaveAsync(metadata, invalid);
        var committed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.ListAsync(call.Arg<CancellationToken>()));
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.LoadAsync(
                call.ArgAt<string>(0),
                call.ArgAt<CancellationToken>(1)));
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.SaveAsync(
                call.ArgAt<SaveSlotMetadata>(0),
                call.ArgAt<SaveGame>(1),
                call.ArgAt<CancellationToken>(2)));
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                var deleted = await inner.Store.DeleteAsync(
                    call.ArgAt<string>(0),
                    call.ArgAt<string>(1),
                    call.ArgAt<CancellationToken>(2));
                committed.TrySetResult();
                await release.Task;
                return deleted;
            });
        var game = TestGameFactory.CreateCustomGame(store: store);
        game.SaveLoad.Slots.ShouldBeEmpty();

        var deleteTask = game.SaveLoad.DeleteAsync("slot-bad");
        await committed.Task;
        await game.SaveLoad.SaveAsync("slot-bad");
        var replacementSaveId = inner.GetMetadata("slot-bad")!.SaveId;
        game.SaveLoad.Slots.ShouldHaveSingleItem().SaveId.ShouldBe(replacementSaveId);
        release.TrySetResult();
        await deleteTask;

        var slot = game.SaveLoad.Slots.ShouldHaveSingleItem();
        slot.SlotId.ShouldBe("slot-bad");
        slot.SaveId.ShouldBe(replacementSaveId);
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.SaveCompleted);
    }

    [Fact]
    public async Task DeleteAsync_WhenStorageReplacementProjectedBeforeStaleCompletion_KeepsReplacement()
    {
        var inner = new InMemorySaveStore();
        var invalidBook = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(),
            inner.Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var invalid = invalidBook.Session.CreateSave() with { FormatVersion = 99 };
        var metadata = SaveSlotMetadata.FromSaveGame(
            "slot-bad",
            invalid,
            TestGameFactory.FixedNow,
            "save-bad");
        await inner.Store.SaveAsync(metadata, invalid);
        var committed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.ListAsync(call.Arg<CancellationToken>()));
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.LoadAsync(
                call.ArgAt<string>(0),
                call.ArgAt<CancellationToken>(1)));
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(call => inner.Store.SaveAsync(
                call.ArgAt<SaveSlotMetadata>(0),
                call.ArgAt<SaveGame>(1),
                call.ArgAt<CancellationToken>(2)));
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                var deleted = await inner.Store.DeleteAsync(
                    call.ArgAt<string>(0),
                    call.ArgAt<string>(1),
                    call.ArgAt<CancellationToken>(2));
                committed.TrySetResult();
                await release.Task;
                return deleted;
            });
        var game = TestGameFactory.CreateCustomGame(store: store);

        var deleteTask = game.SaveLoad.DeleteAsync("slot-bad");
        await committed.Task;
        await game.Quest.SaveAsync("slot-bad");
        await game.SaveLoad.RefreshAsync();
        var replacementSaveId = inner.GetMetadata("slot-bad")!.SaveId;
        game.SaveLoad.Slots.ShouldHaveSingleItem().SaveId.ShouldBe(replacementSaveId);
        release.TrySetResult();
        await deleteTask;

        var slot = game.SaveLoad.Slots.ShouldHaveSingleItem();
        slot.SaveId.ShouldBe(replacementSaveId);
        game.SaveLoad.StatusMessageKey.ShouldBeNull();
    }

    [Fact]
    public async Task LoadCommand_WhenSavedActiveChoiceHasNoAvailableOptions_ClearsDialogueWithoutPause()
    {
        var baseDefinition = PresentationTestWorld.CreateDefinition();
        var blockedDialogue = new DialogueDefinition(
            PresentationTestWorld.LetterDialogue,
            "choices",
            [
                new ChoiceNode(
                    "choices",
                    [
                        new DialogueChoice(
                            "secret",
                            PresentationTestWorld.TextDialogueSecret,
                            Conditions: [new FlagSet(PresentationTestWorld.Secret)])
                    ])
            ]);
        var definition = baseDefinition with
        {
            Dialogues = baseDefinition.Dialogues
                .Select(dialogue => dialogue.Id == PresentationTestWorld.LetterDialogue ? blockedDialogue : dialogue)
                .ToList()
        };
        var store = new InMemorySaveStore();
        var writer = new VovachkaQuest(
            definition,
            store.Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        writer.Session.State.ActiveDialogue = new ActiveDialogueState
        {
            Dialogue = PresentationTestWorld.LetterDialogue,
            NodeId = "choices"
        };
        var snapshot = writer.Session.CreateSave();
        var metadata = SaveSlotMetadata.FromSaveGame(
            "slot-blocked",
            snapshot,
            TestGameFactory.FixedNow,
            "save-blocked");
        await store.Store.SaveAsync(metadata, snapshot);
        var game = new GameViewModel(
            new VovachkaQuest(
                definition,
                store.Store,
                TestGameFactory.FixedNow,
                new ManualTimeProvider(TestGameFactory.FixedNow)),
            TestGameFactory.CreateLocalization());

        await game.SaveLoad.LoadCommand.ExecuteAsync("slot-blocked");

        game.Session.State.ActiveDialogue.ShouldBeNull();
        game.Dialogue.IsActive.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
        game.IsPaused.ShouldBeFalse();
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.LoadCompleted);
    }

    [Fact]
    public void Constructor_ProjectsLocalizedChromeLabelsAndCommands()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.SaveLoad.Title.ShouldBe("loc:" + PresentationTexts.SaveLoadTitle.Value);
        game.SaveLoad.SaveLabel.ShouldBe("loc:" + PresentationTexts.SaveLoadSave.Value);
        game.SaveLoad.LoadLabel.ShouldBe("loc:" + PresentationTexts.SaveLoadLoad.Value);
        game.SaveLoad.DeleteLabel.ShouldBe("loc:" + PresentationTexts.SaveLoadDelete.Value);
        game.SaveLoad.RefreshLabel.ShouldBe("loc:" + PresentationTexts.SaveLoadRefresh.Value);
        game.SaveLoad.ConfirmDeleteLabel.ShouldBe("loc:" + PresentationTexts.SaveLoadConfirmDelete.Value);
        game.SaveLoad.CancelDeleteLabel.ShouldBe("loc:" + PresentationTexts.SaveLoadCancelDelete.Value);
        game.SaveLoad.CloseLabel.ShouldBe("loc:" + PresentationTexts.SaveLoadClose.Value);
        game.SaveLoad.EmptyMessage.ShouldBe("loc:" + PresentationTexts.SavesEmpty.Value);
        game.SaveLoad.OpenCommand.ShouldNotBeNull();
        game.SaveLoad.CloseCommand.ShouldNotBeNull();
    }

    [Fact]
    public async Task BlankSlotCommands_SetTypedErrorsAndClearMessagesResetsDiagnostics()
    {
        var game = TestGameFactory.CreateCustomGame();

        await game.SaveLoad.SaveCommand.ExecuteAsync(" ");
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.SaveFailed);
        await game.SaveLoad.LoadCommand.ExecuteAsync(" ");
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.LoadFailed);

        game.SaveLoad.ClearMessages();

        game.SaveLoad.HasError.ShouldBeFalse();
        game.SaveLoad.HasStatus.ShouldBeFalse();
        game.SaveLoad.ErrorMessageKey.ShouldBeNull();
        game.SaveLoad.StatusMessageKey.ShouldBeNull();
        game.SaveLoad.LastException.ShouldBeNull();
    }

    [Fact]
    public async Task ConfirmDeleteAsync_WhenNoPendingDelete_DoesNothing()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);

        await game.SaveLoad.ConfirmDeleteAsync();

        game.SaveLoad.IsDeleteConfirmationOpen.ShouldBeFalse();
        game.SaveLoad.HasError.ShouldBeFalse();
        store.Saves.ShouldBeEmpty();
    }

    [Fact]
    public async Task DeleteAsync_WhenMissingAndUncached_SetsDeleteFailed()
    {
        var game = TestGameFactory.CreateCustomGame();

        await game.SaveLoad.DeleteAsync("missing-slot");

        game.SaveLoad.HasError.ShouldBeTrue();
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.DeleteFailed);
    }

    [Fact]
    public void Close_WhenNotOpen_RemainsClosed()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.SaveLoad.Close();

        game.SaveLoad.IsOpen.ShouldBeFalse();
        game.SaveLoad.IsDeleteConfirmationOpen.ShouldBeFalse();
    }

    [Fact]
    public async Task AttachHandlers_WhenLanguageChangesWithActiveError_ReResolvesErrorMessage()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.save.failed"] = "Save failed-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var store = Substitute.For<ISaveStore>();
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("disk full")));
        var game = TestGameFactory.CreateCustomGame(localization, store);
        game.SaveLoad.AttachHandlers();

        await game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");
        game.SaveLoad.ErrorMessage.ShouldBe("Save failed-1");

        translations["ui.save.failed"] = "Save failed-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.SaveLoad.ErrorMessage.ShouldBe("Save failed-2");
        game.SaveLoad.DetachHandlers();
    }

    [Fact]
    public async Task DeleteAsync_WhenCachedSlotIdentityIsStale_ReportsStaleDeleteAndRefreshesSlots()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateCustomGame(store: store.Store);
        await game.SaveLoad.SaveAsync("slot-1");
        var staleSaveId = store.GetMetadata("slot-1")!.SaveId;
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        await writer.SaveLoad.SaveAsync("slot-1");
        var currentSaveId = store.GetMetadata("slot-1")!.SaveId;
        currentSaveId.ShouldNotBe(staleSaveId);

        await game.SaveLoad.DeleteAsync("slot-1");

        store.Saves.ShouldContainKey("slot-1");
        game.SaveLoad.Slots.ShouldHaveSingleItem().SaveId.ShouldBe(currentSaveId);
        game.SaveLoad.ErrorMessageKey.ShouldBe(PresentationTexts.DeleteStale);
        game.SaveLoad.StatusMessageKey.ShouldBeNull();
        game.SaveLoad.HasError.ShouldBeTrue();
    }

    [Fact]
    public void Dispose_DetachesHandlersAndStopsRefreshingLocalizedState()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.saveload.save"] = "Save-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGame(localization);
        game.SaveLoad.AttachHandlers();
        game.SaveLoad.SaveLabel.ShouldBe("Save-1");

        game.SaveLoad.Dispose();

        translations["ui.saveload.save"] = "Save-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.SaveLoad.SaveLabel.ShouldBe("Save-1");
    }

    [Fact]
    public async Task AttachHandlers_WhenCalledTwice_RefreshesSlotsOnceAndDetachesCleanly()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.saveload.save"] = "Save-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<SaveSlotMetadata>>([]));
        var game = TestGameFactory.CreateCustomGame(localization, store);

        game.SaveLoad.AttachHandlers();
        game.SaveLoad.AttachHandlers();
        game.SaveLoad.DetachHandlers();
        translations["ui.saveload.save"] = "Save-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.SaveLoad.SaveLabel.ShouldBe("Save-1");
        await store.Received(1).ListAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Commands_WhenNoSlotProvided_RemainExecutable()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.SaveLoad.SaveCommand.CanExecute(null).ShouldBeTrue();
        game.SaveLoad.SaveCommand.CanExecute("slot-1").ShouldBeTrue();
        game.SaveLoad.SaveNewCommand.CanExecute(null).ShouldBeTrue();
        game.SaveLoad.LoadCommand.CanExecute(null).ShouldBeTrue();
        game.SaveLoad.LoadCommand.CanExecute("slot-1").ShouldBeTrue();
        game.SaveLoad.RefreshCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void CancelCommand_WhenNoOperationIsPending_DoesNotChangeState()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.SaveLoad.AttachHandlers();

        game.SaveLoad.CancelCommand.Execute(null);

        game.SaveLoad.IsBusy.ShouldBeFalse();
        game.SaveLoad.HasStatus.ShouldBeFalse();
        game.SaveLoad.HasError.ShouldBeFalse();
    }

    [Fact]
    public async Task RefreshAsync_WhenSupersededWhileListingSaves_DoesNotOverwriteNewerOperation()
    {
        var listStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var listCompletion = new TaskCompletionSource<IReadOnlyList<SaveSlotMetadata>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var saveCompletion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                listStarted.TrySetResult();
                return listCompletion.Task;
            });
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(_ => saveCompletion.Task);
        var game = TestGameFactory.CreateCustomGame(store: store);
        var snapshot = TestGameFactory.CreateCustomGame().Session.CreateSave();
        var metadata = SaveSlotMetadata.FromSaveGame(
            "slot-1",
            snapshot,
            TestGameFactory.FixedNow,
            "save-1");

        var refreshTask = game.SaveLoad.RefreshCommand.ExecuteAsync();
        await listStarted.Task;
        var saveTask = game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");
        listCompletion.TrySetResult([metadata]);
        await refreshTask;

        game.SaveLoad.Slots.ShouldBeEmpty();
        game.SaveLoad.IsBusy.ShouldBeTrue();
        game.SaveLoad.StatusMessage.ShouldBeNull();

        saveCompletion.TrySetResult();
        await saveTask;
    }

    [Fact]
    public async Task RefreshAsync_WhenSupersededBeforeListingCompletes_IgnoresStaleSlots()
    {
        var listStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var listCompletion = new TaskCompletionSource<IReadOnlyList<SaveSlotMetadata>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var saveStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var saveCompletion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                listStarted.TrySetResult();
                return listCompletion.Task;
            });
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                saveStarted.TrySetResult();
                return saveCompletion.Task;
            });
        var game = TestGameFactory.CreateCustomGame(store: store);
        var snapshot = TestGameFactory.CreateCustomGame().Session.CreateSave();
        var staleMetadata = SaveSlotMetadata.FromSaveGame(
            "stale-slot",
            snapshot,
            TestGameFactory.FixedNow,
            "stale-save");

        var refreshTask = game.SaveLoad.RefreshAsync();
        await listStarted.Task;
        var saveTask = game.SaveLoad.SaveAsync("slot-1");
        await saveStarted.Task;
        listCompletion.TrySetResult([staleMetadata]);
        await refreshTask;

        game.SaveLoad.Slots.ShouldBeEmpty();
        game.SaveLoad.IsBusy.ShouldBeTrue();
        game.SaveLoad.HasStatus.ShouldBeFalse();
        game.SaveLoad.HasError.ShouldBeFalse();

        saveCompletion.TrySetResult();
        await saveTask;

        var slot = game.SaveLoad.Slots.ShouldHaveSingleItem();
        slot.SlotId.ShouldBe("slot-1");
        game.SaveLoad.IsBusy.ShouldBeFalse();
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.SaveCompleted);
    }

    [Fact]
    public async Task RefreshAsync_WhenSupersededAfterListingSaves_DoesNotOverwriteNewerSlots()
    {
        var listGate = new TaskCompletionSource<IReadOnlyList<SaveSlotMetadata>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(listGate.Task);
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var game = TestGameFactory.CreateCustomGame(store: store);
        var snapshot = TestGameFactory.CreateCustomGame().Session.CreateSave();
        var staleMetadata = SaveSlotMetadata.FromSaveGame(
            "stale-slot",
            snapshot,
            TestGameFactory.FixedNow,
            "stale-save");
        var previousContext = SynchronizationContext.Current;
        var context = new QueueingSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(context);
        Task refreshTask;
        Task saveTask;
        try
        {
            refreshTask = game.SaveLoad.RefreshAsync();
            listGate.SetResult([staleMetadata]);
            context.WaitForPost();
            saveTask = game.SaveLoad.SaveAsync("slot-1");
            context.RunAll();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previousContext);
        }

        await saveTask;
        await refreshTask;
        var slot = game.SaveLoad.Slots.ShouldHaveSingleItem();
        slot.SlotId.ShouldBe("slot-1");
        game.SaveLoad.IsBusy.ShouldBeFalse();
        game.SaveLoad.HasError.ShouldBeFalse();
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.SaveCompleted);
    }

    [Fact]
    public async Task DeleteAsync_WhenSlotsChangeDuringStaleReconciliation_DoesNotOverwriteNewerSlots()
    {
        var inner = new InMemorySaveStore();
        var invalidBook = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(),
            inner.Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var invalid = invalidBook.Session.CreateSave() with { FormatVersion = 99 };
        var invalidMetadata = SaveSlotMetadata.FromSaveGame(
            "slot-bad",
            invalid,
            TestGameFactory.FixedNow,
            "save-bad");
        await inner.Store.SaveAsync(invalidMetadata, invalid);
        var valid = TestGameFactory.CreateCustomGame().Session.CreateSave();
        var validMetadata = SaveSlotMetadata.FromSaveGame(
            "slot-1",
            valid,
            TestGameFactory.FixedNow,
            "save-1");
        var deleteStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var deleteGate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var refreshListStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var refreshListGate = new TaskCompletionSource<IReadOnlyList<SaveSlotMetadata>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var reconcileStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var reconcileGate = new TaskCompletionSource<IReadOnlyList<SaveSlotMetadata>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var listCalls = 0;
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(async _ =>
            {
                var call = Interlocked.Increment(ref listCalls);
                if (call == 1)
                {
                    return [invalidMetadata];
                }

                if (call == 2)
                {
                    refreshListStarted.TrySetResult();
                    return await refreshListGate.Task;
                }

                reconcileStarted.TrySetResult();
                return await reconcileGate.Task;
            });
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                deleteStarted.TrySetResult();
                return deleteGate.Task;
            });
        var game = TestGameFactory.CreateCustomGame(store: store);

        var deleteTask = game.SaveLoad.DeleteAsync("slot-bad");
        await deleteStarted.Task;
        var refreshTask = game.SaveLoad.RefreshAsync();
        await refreshListStarted.Task;
        deleteGate.SetResult(true);
        await reconcileStarted.Task;
        refreshListGate.SetResult([validMetadata]);
        await refreshTask;
        reconcileGate.SetResult([]);
        await deleteTask;

        var slot = game.SaveLoad.Slots.ShouldHaveSingleItem();
        slot.SlotId.ShouldBe("slot-1");
        slot.SaveId.ShouldBe("save-1");
    }

    [Fact]
    public async Task DeleteAsync_WhenSupersededAfterStaleDeleteRefresh_DoesNotReportStaleError()
    {
        var snapshot = TestGameFactory.CreateCustomGame().Session.CreateSave();
        var metadata = SaveSlotMetadata.FromSaveGame(
            "slot-1",
            snapshot,
            TestGameFactory.FixedNow,
            "save-1");
        var initialList = new TaskCompletionSource<IReadOnlyList<SaveSlotMetadata>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var staleListGate = new TaskCompletionSource<IReadOnlyList<SaveSlotMetadata>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var listCalls = 0;
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(_ => Interlocked.Increment(ref listCalls) == 1
                ? initialList.Task
                : staleListGate.Task);
        store.DeleteAsync("slot-1", "save-1", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(false));
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var game = TestGameFactory.CreateCustomGame(store: store);

        var refreshTask = game.SaveLoad.RefreshAsync();
        initialList.SetResult([metadata]);
        await refreshTask;
        game.SaveLoad.Slots.ShouldHaveSingleItem().SaveId.ShouldBe("save-1");

        var previousContext = SynchronizationContext.Current;
        var context = new QueueingSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(context);
        Task deleteTask;
        Task saveTask;
        try
        {
            deleteTask = game.SaveLoad.DeleteAsync("slot-1");
            staleListGate.SetResult([metadata]);
            context.WaitForPost();
            saveTask = game.SaveLoad.SaveAsync("slot-1");
            context.RunAll();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previousContext);
        }

        await saveTask;
        await deleteTask;
        var slot = game.SaveLoad.Slots.ShouldHaveSingleItem();
        slot.SlotId.ShouldBe("slot-1");
        slot.SaveId.ShouldNotBe("save-1");
        game.SaveLoad.HasError.ShouldBeFalse();
        game.SaveLoad.IsBusy.ShouldBeFalse();
        game.SaveLoad.StatusMessageKey.ShouldBe(PresentationTexts.SaveCompleted);
    }

    private static async Task DeferredSaveAsync(
        TaskCompletionSource started,
        TaskCompletionSource completion,
        CancellationToken cancellationToken)
    {
        started.TrySetResult();
        using var registration = cancellationToken.Register(() => completion.TrySetCanceled(cancellationToken));
        await completion.Task;
    }

    private sealed class QueueingSynchronizationContext : SynchronizationContext
    {
        private readonly Queue<(SendOrPostCallback Callback, object? State)> _queue = new();
        private readonly ManualResetEventSlim _posted = new(false);

        public override void Post(SendOrPostCallback d, object? state)
        {
            lock (_queue)
            {
                _queue.Enqueue((d, state));
                _posted.Set();
            }
        }

        internal void WaitForPost() =>
            _posted.Wait(TimeSpan.FromSeconds(5)).ShouldBeTrue();

        internal void RunAll()
        {
            while (true)
            {
                (SendOrPostCallback Callback, object? State) item;
                lock (_queue)
                {
                    if (_queue.Count == 0)
                    {
                        return;
                    }

                    item = _queue.Dequeue();
                }

                item.Callback(item.State);
            }
        }
    }
}
