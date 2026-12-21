using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class SaveLoadBinderTests
{
    [Fact]
    public void Attach_ProjectsHiddenEmptyStateAndLabels()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISaveLoadVisual>();
        using var sut = new SaveLoadBinder(game.SaveLoad, visual);

        sut.Attach();

        visual.Received(1).SetVisible(false);
        visual.Received(1).SetSlots(Arg.Is<IReadOnlyList<SaveSlotVisualState>>(slots => slots.Count == 0));
        visual.Received(1).SetEmptyState(true, "loc:ui.saves.empty");
        visual.Received(1).SetStatus(null);
        visual.Received(1).SetError(null);
        visual.Received(1).SetDeleteConfirmation(false, null);
        visual.Received(1).SetBusy(false);
        visual.Received(1).SetLabels(new SaveLoadLabels(
            "loc:ui.saveload.title",
            "loc:ui.saveload.save",
            "loc:ui.saveload.load",
            "loc:ui.saveload.delete",
            "loc:ui.saveload.refresh",
            "loc:ui.saveload.confirm-delete",
            "loc:ui.saveload.cancel-delete",
            "loc:ui.saveload.close"));
    }

    [Fact]
    public async Task SaveAndLoad_ProjectSlotsMetadataStatusAndErrors()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISaveLoadVisual>();
        IReadOnlyList<SaveSlotVisualState>? slots = null;
        visual.When(target => target.SetSlots(Arg.Any<IReadOnlyList<SaveSlotVisualState>>()))
            .Do(call => slots = call.Arg<IReadOnlyList<SaveSlotVisualState>>());
        using var sut = new SaveLoadBinder(game.SaveLoad, visual);
        sut.Attach();

        await game.SaveLoad.SaveAsync("slot-1");

        slots.ShouldNotBeNull();
        var slot = slots.ShouldHaveSingleItem();
        slot.SlotId.ShouldBe("slot-1");
        slot.Title.ShouldBe("loc:scene.home.hall.name");
        slot.ChapterName.ShouldBe("loc:chapter.act1.name");
        slot.SceneName.ShouldBe("loc:scene.home.hall.name");
        slot.SavedAtDisplay.ShouldBe("2026-02-03 04:05");
        visual.Received().SetEmptyState(false, "loc:ui.saves.empty");
        visual.Received().SetStatus("loc:ui.save.completed");

        await game.SaveLoad.LoadAsync("missing");

        visual.Received().SetError("loc:ui.load.missing");
    }

    [Fact]
    public async Task NewSlotClicked_SavesNewSlotThroughPresentationCommand()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISaveLoadVisual>();
        var savedNewSlot = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        visual.When(target => target.SetSlots(Arg.Any<IReadOnlyList<SaveSlotVisualState>>()))
            .Do(call =>
            {
                if (call.Arg<IReadOnlyList<SaveSlotVisualState>>().Count >= 2)
                {
                    savedNewSlot.TrySetResult();
                }
            });
        using var sut = new SaveLoadBinder(game.SaveLoad, visual);
        sut.Attach();
        await game.SaveLoad.SaveAsync("slot-1");

        visual.NewSlotClicked += Raise.Event<Action>();
        await savedNewSlot.Task;

        game.SaveLoad.Slots.Count.ShouldBe(2);
        game.SaveLoad.Slots[1].SlotId.ShouldBe("slot-2");
    }

    [Fact]
    public async Task VisualEvents_OpenCloseDeleteAndCancel()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISaveLoadVisual>();
        using var sut = new SaveLoadBinder(game.SaveLoad, visual);
        sut.Attach();
        await game.SaveLoad.SaveAsync("slot-1");

        game.SaveLoad.OpenCommand.Execute(null);
        visual.Received().SetVisible(true);

        visual.DeleteClicked += Raise.Event<Action<string>>("slot-1");

        game.SaveLoad.PendingDeleteSlotId.ShouldBe("slot-1");
        visual.Received().SetDeleteConfirmation(true, "loc:ui.delete.confirm");

        visual.CancelDeleteClicked += Raise.Event<Action>();

        game.SaveLoad.IsDeleteConfirmationOpen.ShouldBeFalse();
        visual.Received().SetDeleteConfirmation(false, null);

        visual.DeleteClicked += Raise.Event<Action<string>>("slot-1");
        visual.ConfirmDeleteClicked += Raise.Event<Action>();
        visual.CloseClicked += Raise.Event<Action>();

        game.SaveLoad.IsOpen.ShouldBeFalse();
        visual.Received().SetVisible(false);
    }

    [Fact]
    public async Task NewSlotClicked_SavesNewSlotThroughPresentationCommand()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISaveLoadVisual>();
        var savedNewSlot = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        visual.When(target => target.SetSlots(Arg.Any<IReadOnlyList<SaveSlotVisualState>>()))
            .Do(call =>
            {
                if (call.Arg<IReadOnlyList<SaveSlotVisualState>>().Count >= 2)
                {
                    savedNewSlot.TrySetResult();
                }
            });
        using var sut = new SaveLoadBinder(game.SaveLoad, visual);
        sut.Attach();
        await game.SaveLoad.SaveAsync("slot-1");

        visual.NewSlotClicked += Raise.Event<Action>();
        await savedNewSlot.Task;

        game.SaveLoad.Slots.Count.ShouldBe(2);
        game.SaveLoad.Slots[1].SlotId.ShouldBe("slot-2");
    }

    [Fact]
    public async Task NewSlotClicked_WhenStorageHasHiddenSlot_DoesNotReplaceIt()
    {
        var store = new InMemorySaveStore();
        var game = TestUiFactory.CreateGame(store: store.Store);
        var snapshot = game.Session.CreateSave();
        var hiddenMetadata = SaveSlotMetadata.FromSaveGame(
            "slot-1",
            snapshot,
            TestUiFactory.FixedNow,
            "hidden-save") with
        {
            WorldVersion = 999
        };
        await store.Store.SaveAsync(hiddenMetadata, snapshot);
        await game.SaveLoad.RefreshAsync();
        game.SaveLoad.Slots.ShouldBeEmpty();
        var visual = Substitute.For<ISaveLoadVisual>();
        var savedNewSlot = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        visual.When(target => target.SetSlots(Arg.Any<IReadOnlyList<SaveSlotVisualState>>()))
            .Do(call =>
            {
                if (call.Arg<IReadOnlyList<SaveSlotVisualState>>()
                    .Any(slot => slot.SlotId == "slot-2"))
                {
                    savedNewSlot.TrySetResult();
                }
            });
        using var sut = new SaveLoadBinder(game.SaveLoad, visual);
        sut.Attach();

        visual.NewSlotClicked += Raise.Event<Action>();
        await savedNewSlot.Task;

        store.GetMetadata("slot-1")!.SaveId.ShouldBe("hidden-save");
        store.Saves.ShouldContainKey("slot-2");
    }

    [Fact]
    public void Detach_StopsSaveLoadSubscriptionsAndVisualInput()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISaveLoadVisual>();
        using var sut = new SaveLoadBinder(game.SaveLoad, visual);
        sut.Attach();
        sut.Detach();
        visual.ClearReceivedCalls();

        game.SaveLoad.Open();
        visual.CloseClicked += Raise.Event<Action>();

        visual.DidNotReceive().SetVisible(Arg.Any<bool>());
        game.SaveLoad.IsOpen.ShouldBeTrue();
    }
}
