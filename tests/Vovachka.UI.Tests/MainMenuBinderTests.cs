using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class MainMenuBinderTests
{
    [Fact]
    public void Attach_ProjectsLabelsAndStatus()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(game, visual);

        sut.Attach();

        visual.Received(1).SetLabels(new MainMenuLabels(
            "loc:ui.mainmenu.title",
            "loc:ui.mainmenu.new-game",
            "loc:ui.mainmenu.continue"));
        visual.Received(1).SetStatus(null, false);
    }

    [Fact]
    public void VisualNewGameClick_InvokesCommandAndRaisesGameStarted()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallBag(game);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(game, visual);
        var started = 0;
        sut.GameStarted += (_, _) => started++;
        sut.Attach();

        visual.NewGameClicked += Raise.Event<Action>();

        started.ShouldBe(1);
        game.Session.State.Flags.ShouldNotContain(Flags.BagAcquired);
    }

    [Fact]
    public async Task ContinueAsync_WhenNoSave_DoesNotRaiseGameStartedAndReportsStatus()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(game, visual);
        var started = 0;
        sut.GameStarted += (_, _) => started++;
        sut.Attach();

        var succeeded = await sut.ContinueAsync();

        succeeded.ShouldBeFalse();
        started.ShouldBe(0);
        sut.IsContinuing.ShouldBeFalse();
        sut.IsAttached.ShouldBeTrue();
        game.StatusMessage.ShouldBe("loc:ui.continue.no-save");
        visual.Received().SetStatus("loc:ui.continue.no-save", true);
    }

    [Fact]
    public async Task VisualContinueClick_WhenSavedGameExists_RaisesGameStartedAfterLoad()
    {
        var store = new InMemorySaveStore();
        var game = TestUiFactory.CreateGame(store: store.Store);
        TestUiFactory.TakeHallBag(game);
        await game.SaveLoad.SaveAsync("slot-1");
        game.NewGameCommand.Execute(null);
        game.Session.State.Flags.ShouldNotContain(Flags.BagAcquired);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(game, visual);
        var started = 0;
        sut.GameStarted += (_, _) => started++;
        sut.Attach();

        visual.ContinueClicked += Raise.Event<Action>();

        started.ShouldBe(1);
        game.Session.State.Flags.ShouldContain(Flags.BagAcquired);
    }

    [Fact]
    public async Task ContinueAsync_WhileLoadIsPending_KeepsMenuAttachedUntilSuccess()
    {
        var store = new DeferredLoadStore();
        var writer = TestUiFactory.CreateGame(store: store.Store);
        TestUiFactory.TakeHallBag(writer);
        await writer.SaveLoad.SaveAsync("slot-1");
        var snapshot = store.Saves["slot-1"];
        var reader = TestUiFactory.CreateGame(store: store.Store);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(reader, visual);
        var started = 0;
        sut.GameStarted += (_, _) => started++;
        sut.Attach();

        var continueTask = sut.ContinueAsync();
        await store.LoadStarted("slot-1");

        started.ShouldBe(0);
        sut.IsAttached.ShouldBeTrue();
        sut.IsContinuing.ShouldBeTrue();
        reader.SaveLoad.IsBusy.ShouldBeTrue();

        store.CompleteLoad("slot-1", snapshot);
        var succeeded = await continueTask;

        succeeded.ShouldBeTrue();
        started.ShouldBe(1);
        sut.IsContinuing.ShouldBeFalse();
        reader.Session.State.Flags.ShouldContain(Flags.BagAcquired);
    }

    [Fact]
    public async Task ContinueAsync_WhenLoadFails_DoesNotRaiseGameStarted()
    {
        var store = new DeferredLoadStore();
        var writer = TestUiFactory.CreateGame(store: store.Store);
        TestUiFactory.TakeHallBag(writer);
        await writer.SaveLoad.SaveAsync("slot-1");
        var reader = TestUiFactory.CreateGame(store: store.Store);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(reader, visual);
        var started = 0;
        sut.GameStarted += (_, _) => started++;
        sut.Attach();

        var continueTask = sut.ContinueAsync();
        await store.LoadStarted("slot-1");
        store.CompleteLoad("slot-1", null);
        var succeeded = await continueTask;

        succeeded.ShouldBeFalse();
        started.ShouldBe(0);
        sut.IsAttached.ShouldBeTrue();
        reader.StatusMessage.ShouldBe("loc:ui.load.failed");
    }

    [Fact]
    public async Task ContinueAsync_WhenCancelled_DoesNotRaiseGameStarted()
    {
        var store = new DeferredLoadStore();
        var writer = TestUiFactory.CreateGame(store: store.Store);
        TestUiFactory.TakeHallBag(writer);
        await writer.SaveLoad.SaveAsync("slot-1");
        var reader = TestUiFactory.CreateGame(store: store.Store);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(reader, visual);
        var started = 0;
        sut.GameStarted += (_, _) => started++;
        sut.Attach();

        var continueTask = sut.ContinueAsync();
        await store.LoadStarted("slot-1");
        reader.SaveLoad.CancelPendingOperation();
        var succeeded = await continueTask;

        succeeded.ShouldBeFalse();
        started.ShouldBe(0);
        sut.IsContinuing.ShouldBeFalse();
    }

    [Fact]
    public async Task ContinueAsync_WhenAttachmentChangesBeforeCompletion_DoesNotRaiseGameStarted()
    {
        var store = new DeferredLoadStore();
        var writer = TestUiFactory.CreateGame(store: store.Store);
        TestUiFactory.TakeHallBag(writer);
        await writer.SaveLoad.SaveAsync("slot-1");
        var snapshot = store.Saves["slot-1"];
        var reader = TestUiFactory.CreateGame(store: store.Store);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuBinder(reader, visual);
        var started = 0;
        sut.GameStarted += (_, _) => started++;
        sut.Attach();

        var continueTask = sut.ContinueAsync();
        await store.LoadStarted("slot-1");
        sut.Detach();
        sut.Attach();
        store.CompleteLoad("slot-1", snapshot);

        var succeeded = await continueTask;

        succeeded.ShouldBeFalse();
        started.ShouldBe(0);
        sut.IsAttached.ShouldBeTrue();
        reader.Session.State.Flags.ShouldContain(Flags.BagAcquired);
    }
}
