using Sanet.Localization;
using Sanet.MVVM.Core.Services;
using Sanet.Quest.Persistence;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.Localization;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class MainMenuViewModelTests
{
    [Fact]
    public void Constructor_ProjectsLocalizedLabelsAndEmptyStatus()
    {
        var menu = CreateMenu();

        menu.MainMenuTitle.ShouldBe("loc:ui.mainmenu.title");
        menu.NewGameLabel.ShouldBe("loc:ui.mainmenu.new-game");
        menu.ContinueLabel.ShouldBe("loc:ui.mainmenu.continue");
        menu.StatusMessageKey.ShouldBeNull();
        menu.StatusMessage.ShouldBeNull();
        menu.HasStatus.ShouldBeFalse();
        menu.IsBusy.ShouldBeFalse();
        menu.NewGameCommand.CanExecute(null).ShouldBeTrue();
        menu.ContinueCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void Constructor_WithChildFactory_DelegatesSettingsCreation()
    {
        var localization = TestGameFactory.CreateLocalization();
        var factory = Substitute.For<IMainMenuViewModelChildFactory>();
        Func<bool>? canOpen = null;
        SettingsViewModel? createdSettings = null;
        factory.CreateSettings(localization, Arg.Any<Func<bool>>())
            .Returns(call =>
            {
                canOpen = call.Arg<Func<bool>>();
                createdSettings = new SettingsViewModel(localization, canOpen: canOpen);
                return createdSettings;
            });

        var menu = new MainMenuViewModel(CreateQuest(), localization, factory);

        factory.Received(1).CreateSettings(localization, Arg.Any<Func<bool>>());
        menu.Settings.ShouldBeSameAs(createdSettings);
        canOpen.ShouldNotBeNull();
        canOpen().ShouldBeTrue();
        menu.Settings.Open();
        menu.Settings.IsOpen.ShouldBeTrue();
    }

    [Fact]
    public async Task AttachHandlers_WhenLanguageChanges_RefreshesLabelsAndStatus()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.mainmenu.title"] = "Title-1",
            ["ui.mainmenu.new-game"] = "New-1",
            ["ui.mainmenu.continue"] = "Continue-1",
            ["ui.continue.no-save"] = "None-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var menu = CreateMenu(localization: localization);
        menu.AttachHandlers();
        await menu.ContinueLatestAsync();

        translations["ui.mainmenu.title"] = "Title-2";
        translations["ui.mainmenu.new-game"] = "New-2";
        translations["ui.mainmenu.continue"] = "Continue-2";
        translations["ui.continue.no-save"] = "None-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        menu.MainMenuTitle.ShouldBe("Title-2");
        menu.NewGameLabel.ShouldBe("New-2");
        menu.ContinueLabel.ShouldBe("Continue-2");
        menu.StatusMessage.ShouldBe("None-2");
    }

    [Fact]
    public async Task DetachHandlers_WhenLanguageChanges_StopsRefreshingLocalizedState()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.mainmenu.new-game"] = "New-1",
            ["ui.continue.no-save"] = "None-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var menu = CreateMenu(localization: localization);
        menu.AttachHandlers();
        await menu.ContinueLatestAsync();

        menu.DetachHandlers();
        translations["ui.mainmenu.new-game"] = "New-2";
        translations["ui.continue.no-save"] = "None-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        menu.NewGameLabel.ShouldBe("New-1");
        menu.StatusMessage.ShouldBe("None-1");
    }

    [Fact]
    public async Task NewGameCommand_WhenExecuted_StartsFreshSessionAndNavigatesToGame()
    {
        var localization = TestGameFactory.CreateLocalization();
        var quest = CreateQuest();
        var existing = new GameViewModel(quest, localization);
        existing.Toolbar.SelectVerb(PresentationTestWorld.Use);
        existing.Scene.ClickHotspot(PresentationTestWorld.Door);
        existing.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Yard);
        var navigation = Substitute.For<INavigationService>();
        GameViewModel? navigated = null;
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ =>
            {
                navigated = new GameViewModel(quest, localization);
                return Task.FromResult<GameViewModel?>(navigated);
            });
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(quest, localization);
        menu.SetNavigationService(navigation);

        await menu.NewGameCommand.ExecuteAsync();

        navigated.ShouldNotBeNull();
        navigated.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
        navigated.Inventory.Items.ShouldBeEmpty();
        quest.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Hall);
        menu.StatusMessage.ShouldBeNull();
        await navigation.Received(1).NavigateToViewModelAsync(navigated);
    }

    [Fact]
    public async Task NewGameAsync_WithoutNavigationService_ReportsActionFailed()
    {
        var menu = CreateMenu();

        var succeeded = await menu.NewGameAsync();

        succeeded.ShouldBeFalse();
        menu.StatusMessageKey.ShouldBe(PresentationTexts.ActionFailed);
        menu.StatusMessage.ShouldBe("loc:ui.action.failed");
        menu.HasStatus.ShouldBeTrue();
    }

    [Fact]
    public async Task NewGameAsync_WhenNavigationReturnsNull_ReportsActionFailed()
    {
        var navigation = Substitute.For<INavigationService>();
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(Task.FromResult<GameViewModel?>(null));
        var menu = CreateMenu(navigation: navigation);

        var succeeded = await menu.NewGameAsync();

        succeeded.ShouldBeFalse();
        menu.StatusMessageKey.ShouldBe(PresentationTexts.ActionFailed);
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public async Task NewGameAsync_WhenNavigationThrowsInvalidOperation_ReportsActionFailed()
    {
        var localization = TestGameFactory.CreateLocalization();
        var quest = CreateQuest();
        var navigation = Substitute.For<INavigationService>();
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ => Task.FromResult<GameViewModel?>(new GameViewModel(quest, localization)));
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.FromException(new InvalidOperationException("View is not registered")));
        var menu = new MainMenuViewModel(quest, localization);
        menu.SetNavigationService(navigation);

        var succeeded = await menu.NewGameAsync();

        succeeded.ShouldBeFalse();
        menu.StatusMessageKey.ShouldBe(PresentationTexts.ActionFailed);
        menu.IsBusy.ShouldBeFalse();
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenSavesExist_LoadsLatestSaveAndNavigatesToGame()
    {
        var time = new ManualTimeProvider(TestGameFactory.FixedNow);
        var store = new InMemorySaveStore();
        var localization = TestGameFactory.CreateLocalization();
        var quest = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(),
            store.Store,
            TestGameFactory.FixedNow,
            time);
        var writer = new GameViewModel(quest, localization);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-old");
        quest.NewGame();
        writer.OnSessionReplaced();
        time.Advance(TimeSpan.FromMinutes(1));
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        await writer.SaveLoad.SaveAsync("slot-new");
        store.GetMetadata("slot-new")!.WrittenAtUtc
            .ShouldBeGreaterThan(store.GetMetadata("slot-old")!.WrittenAtUtc);
        var navigation = Substitute.For<INavigationService>();
        GameViewModel? navigated = null;
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ =>
            {
                navigated = new GameViewModel(quest, localization);
                return Task.FromResult<GameViewModel?>(navigated);
            });
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(quest, localization);
        menu.SetNavigationService(navigation);

        var succeeded = await menu.ContinueLatestAsync();

        succeeded.ShouldBeTrue();
        navigated.ShouldNotBeNull();
        navigated.Inventory.Items.ShouldContain(item => item.Id == PresentationTestWorld.Coin);
        navigated.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
        menu.StatusMessage.ShouldBeNull();
        menu.HasStatus.ShouldBeFalse();
        await navigation.Received(1).NavigateToViewModelAsync(navigated);
    }

    [Fact]
    public async Task ContinueCommand_WhenSavesHaveSameWriteTimestamp_LoadsLatestWrittenSlot()
    {
        var time = new ManualTimeProvider(TestGameFactory.FixedNow);
        var store = new InMemorySaveStore();
        var localization = TestGameFactory.CreateLocalization();
        var quest = CreateQuest(store: store.Store, timeProvider: time);
        var writer = new GameViewModel(quest, localization);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-a");
        quest.NewGame();
        writer.OnSessionReplaced();
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        await writer.SaveLoad.SaveAsync("slot-b");
        store.GetMetadata("slot-b")!.WrittenAtUtc
            .ShouldBeGreaterThan(store.GetMetadata("slot-a")!.WrittenAtUtc);
        quest.NewGame();
        writer.OnSessionReplaced();
        quest.NewGame();
        writer.OnSessionReplaced();
        var navigation = Substitute.For<INavigationService>();
        GameViewModel? navigated = null;
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ =>
            {
                navigated = new GameViewModel(quest, localization);
                return Task.FromResult<GameViewModel?>(navigated);
            });
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(quest, localization);
        menu.SetNavigationService(navigation);

        await menu.ContinueCommand.ExecuteAsync();

        navigated.ShouldNotBeNull();
        navigated.Inventory.Items.ShouldContain(item => item.Id == PresentationTestWorld.Coin);
        navigated.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenNoSaves_SetsContinueNoSaveStatusAndDoesNotNavigate()
    {
        var navigation = Substitute.For<INavigationService>();
        var menu = CreateMenu(navigation: navigation);

        var succeeded = await menu.ContinueLatestAsync();

        succeeded.ShouldBeFalse();
        menu.StatusMessageKey.ShouldBe(PresentationTexts.ContinueNoSave);
        menu.StatusMessage.ShouldBe("loc:ui.continue.no-save");
        menu.HasStatus.ShouldBeTrue();
        menu.IsBusy.ShouldBeFalse();
        await navigation.DidNotReceive().GetNewViewModelAsync<GameViewModel>();
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenLoadFails_SetsLoadFailedStatusAndDoesNotNavigate()
    {
        var store = new DeferredLoadStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var quest = writer.Quest;
        var navigation = Substitute.For<INavigationService>();
        var menu = new MainMenuViewModel(quest, TestGameFactory.CreateLocalization());
        menu.SetNavigationService(navigation);

        var continueTask = menu.ContinueLatestAsync();
        await store.LoadStarted("slot-1");
        store.CompleteLoad("slot-1", null);
        var succeeded = await continueTask;

        succeeded.ShouldBeFalse();
        menu.StatusMessageKey.ShouldBe(PresentationTexts.LoadFailed);
        menu.StatusMessage.ShouldBe("loc:ui.load.failed");
        menu.IsBusy.ShouldBeFalse();
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenStoreThrows_SetsLoadFailedStatusAndDoesNotNavigate()
    {
        var store = Substitute.For<Sanet.Vovachka.Game.Persistence.ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<IReadOnlyList<Sanet.Vovachka.Game.Persistence.SaveSlotMetadata>>(
                new InvalidOperationException("storage unavailable")));
        var navigation = Substitute.For<INavigationService>();
        var menu = CreateMenu(store: store, navigation: navigation);

        var succeeded = await menu.ContinueLatestAsync();

        succeeded.ShouldBeFalse();
        menu.StatusMessageKey.ShouldBe(PresentationTexts.LoadFailed);
        menu.StatusMessage.ShouldBe("loc:ui.load.failed");
        menu.IsBusy.ShouldBeFalse();
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenCanceled_SetsOperationCancelledStatusAndDoesNotNavigate()
    {
        var store = new DeferredLoadStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var navigation = Substitute.For<INavigationService>();
        var menu = new MainMenuViewModel(writer.Quest, TestGameFactory.CreateLocalization());
        menu.SetNavigationService(navigation);
        using var cancellation = new CancellationTokenSource();

        var continueTask = menu.ContinueLatestAsync(cancellation.Token);
        await store.LoadStarted("slot-1");
        cancellation.Cancel();
        var succeeded = await continueTask;

        succeeded.ShouldBeFalse();
        menu.StatusMessageKey.ShouldBe(PresentationTexts.OperationCancelled);
        menu.StatusMessage.ShouldBe("loc:ui.operation.cancelled");
        menu.IsBusy.ShouldBeFalse();
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenDetached_CancelsPendingLoadAndDoesNotNavigate()
    {
        var store = new DeferredLoadStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var snapshot = store.Saves["slot-1"];
        var navigation = Substitute.For<INavigationService>();
        var menu = new MainMenuViewModel(writer.Quest, TestGameFactory.CreateLocalization());
        menu.SetNavigationService(navigation);
        menu.AttachHandlers();

        var continueTask = menu.ContinueLatestAsync();
        await store.LoadStarted("slot-1");
        menu.DetachHandlers();
        store.CompleteLoad("slot-1", snapshot);
        var succeeded = await continueTask;

        succeeded.ShouldBeFalse();
        menu.IsBusy.ShouldBeFalse();
        menu.StatusMessage.ShouldBeNull();
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenLoadPending_KeepsBusyAndDisablesContinueCommand()
    {
        var store = new DeferredLoadStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var snapshot = store.Saves["slot-1"];
        var localization = TestGameFactory.CreateLocalization();
        var navigation = Substitute.For<INavigationService>();
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ => Task.FromResult<GameViewModel?>(
                new GameViewModel(writer.Quest, localization)));
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(writer.Quest, localization);
        menu.SetNavigationService(navigation);

        var continueTask = menu.ContinueLatestAsync();
        await store.LoadStarted("slot-1");

        menu.IsBusy.ShouldBeTrue();
        menu.ContinueCommand.CanExecute(null).ShouldBeFalse();
        menu.NewGameCommand.CanExecute(null).ShouldBeTrue();

        store.CompleteLoad("slot-1", snapshot);
        (await continueTask).ShouldBeTrue();

        menu.IsBusy.ShouldBeFalse();
        menu.ContinueCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenNewGameStartsWhileLoadPending_SupersedesContinue()
    {
        var store = new DeferredLoadStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var snapshot = store.Saves["slot-1"];
        var localization = TestGameFactory.CreateLocalization();
        var navigation = Substitute.For<INavigationService>();
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ => Task.FromResult<GameViewModel?>(
                new GameViewModel(writer.Quest, localization)));
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(writer.Quest, localization);
        menu.SetNavigationService(navigation);

        var continueTask = menu.ContinueLatestAsync();
        await store.LoadStarted("slot-1");
        var newGameSucceeded = await menu.NewGameAsync();
        store.CompleteLoad("slot-1", snapshot);
        var continueSucceeded = await continueTask;

        newGameSucceeded.ShouldBeTrue();
        continueSucceeded.ShouldBeFalse();
        writer.Quest.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Hall);
        await navigation.Received(1).NavigateToViewModelAsync(Arg.Any<GameViewModel>());
        await navigation.Received(1).GetNewViewModelAsync<GameViewModel>();
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenNewGameStartsWhileListingSaves_DoesNotNavigate()
    {
        var listStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var listGate = new TaskCompletionSource<IReadOnlyList<SaveSlotMetadata>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                listStarted.TrySetResult();
                return listGate.Task;
            });
        var navigation = Substitute.For<INavigationService>();
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ => Task.FromResult<GameViewModel?>(
                new GameViewModel(CreateQuest(), TestGameFactory.CreateLocalization())));
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = CreateMenu(store: store, navigation: navigation);

        var continueTask = menu.ContinueLatestAsync();
        await listStarted.Task;
        var newGameSucceeded = await menu.NewGameAsync();
        listGate.SetResult([]);
        var continueSucceeded = await continueTask;

        newGameSucceeded.ShouldBeTrue();
        continueSucceeded.ShouldBeFalse();
        await store.DidNotReceive().LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await navigation.Received(1).NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenQuestSupersedesPendingLoad_DoesNotNavigate()
    {
        var store = new DeferredLoadStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var snapshot = store.Saves["slot-1"];
        var quest = CreateQuest(store.Store);
        var navigation = Substitute.For<INavigationService>();
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ => Task.FromResult<GameViewModel?>(
                new GameViewModel(quest, TestGameFactory.CreateLocalization())));
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(quest, TestGameFactory.CreateLocalization());
        menu.SetNavigationService(navigation);

        var continueTask = menu.ContinueLatestAsync();
        await store.LoadStarted("slot-1");
        var newSession = quest.NewGame();
        store.CompleteLoad("slot-1", snapshot);
        var continueSucceeded = await continueTask;

        continueSucceeded.ShouldBeFalse();
        quest.Session.ShouldBeSameAs(newSession);
        menu.IsBusy.ShouldBeFalse();
        menu.StatusMessage.ShouldBeNull();
        await navigation.DidNotReceive().GetNewViewModelAsync<GameViewModel>();
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenSupersededAfterCommit_DoesNotNavigate()
    {
        var store = new DeferredLoadStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var snapshot = store.Saves["slot-1"];
        var localization = TestGameFactory.CreateLocalization();
        var navigation = Substitute.For<INavigationService>();
        GameViewModel? navigated = null;
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ =>
            {
                navigated = new GameViewModel(writer.Quest, localization);
                return Task.FromResult<GameViewModel?>(navigated);
            });
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(writer.Quest, localization);
        menu.SetNavigationService(navigation);
        var previousContext = SynchronizationContext.Current;
        var context = new QueueingSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(context);
        var continueTask = Task.FromResult(false);
        try
        {
            continueTask = menu.ContinueLatestAsync();
            store.LoadStarted("slot-1").IsCompleted.ShouldBeTrue();
            store.CompleteLoad("slot-1", snapshot);
            context.WaitForPost();
            writer.Quest.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Yard);

            var newGameTask = menu.NewGameAsync();
            newGameTask.IsCompleted.ShouldBeTrue();
            context.RunAll();

            (await continueTask).ShouldBeFalse();
            (await newGameTask).ShouldBeTrue();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previousContext);
        }

        navigated.ShouldNotBeNull();
        navigated.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
        await navigation.Received(1).NavigateToViewModelAsync(navigated);
    }

    [Fact]
    public async Task Act1ContinueAsync_WithRealLocalization_LoadsLatestSaveAndNavigates()
    {
        var provider = new VovachkaLocalizationResourcesProvider(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName);
        var localization = new LocalizationService(provider);
        var store = new InMemorySaveStore();
        var quest = new VovachkaQuest(
            store.Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var writer = new GameViewModel(quest, localization);
        writer.AttachHandlers();
        TestGameFactory.DismissIntroDialogue(writer);
        writer.Toolbar.SelectVerb(Verbs.Use);
        writer.Scene.ClickHotspot(Hotspots.HallWardrobe);
        writer.Update(TimeSpan.FromSeconds(5));
        await writer.SaveLoad.SaveAsync("slot-1");
        quest.NewGame();
        writer.OnSessionReplaced();
        var navigation = Substitute.For<INavigationService>();
        GameViewModel? navigated = null;
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ =>
            {
                navigated = new GameViewModel(quest, localization);
                return Task.FromResult<GameViewModel?>(navigated);
            });
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(quest, localization);
        menu.SetNavigationService(navigation);

        var succeeded = await menu.ContinueLatestAsync();

        succeeded.ShouldBeTrue();
        navigated.ShouldNotBeNull();
        navigated.Session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);
        menu.MainMenuTitle.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task NewGameAsync_WhenNavigationResolutionPending_KeepsBusyAndDisablesContinueCommand()
    {
        var localization = TestGameFactory.CreateLocalization();
        var quest = CreateQuest();
        var navigation = Substitute.For<INavigationService>();
        var pending = new TaskCompletionSource<GameViewModel?>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(pending.Task);
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(quest, localization);
        menu.SetNavigationService(navigation);

        var newGameTask = menu.NewGameAsync();

        menu.IsBusy.ShouldBeTrue();
        menu.ContinueCommand.CanExecute(null).ShouldBeFalse();

        pending.SetResult(new GameViewModel(quest, localization));
        (await newGameTask).ShouldBeTrue();

        menu.IsBusy.ShouldBeFalse();
        menu.ContinueCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public async Task NewGameAsync_WhilePending_BlocksSettingsUntilCompleted()
    {
        var localization = TestGameFactory.CreateLocalization();
        var quest = CreateQuest();
        var navigation = Substitute.For<INavigationService>();
        var pending = new TaskCompletionSource<GameViewModel?>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(pending.Task);
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(quest, localization);
        menu.SetNavigationService(navigation);
        var observations = new List<bool>();
        menu.Settings.OpenCommand.CanExecuteChanged += (_, _) =>
            observations.Add(menu.Settings.OpenCommand.CanExecute(null));

        var newGameTask = menu.NewGameAsync();

        menu.IsBusy.ShouldBeTrue();
        menu.Settings.OpenCommand.CanExecute(null).ShouldBeFalse();
        observations.ShouldContain(false);
        menu.Settings.Open();
        menu.Settings.IsOpen.ShouldBeFalse();

        pending.SetResult(new GameViewModel(quest, localization));
        (await newGameTask).ShouldBeTrue();

        menu.IsBusy.ShouldBeFalse();
        menu.Settings.OpenCommand.CanExecute(null).ShouldBeTrue();
        observations.ShouldContain(true);
        menu.Settings.Open();
        menu.Settings.IsOpen.ShouldBeTrue();
    }

    [Fact]
    public async Task NewGameAsync_WhenDetachedWhileNavigationResolutionPending_DoesNotNavigate()
    {
        var localization = TestGameFactory.CreateLocalization();
        var quest = CreateQuest();
        var navigation = Substitute.For<INavigationService>();
        var pending = new TaskCompletionSource<GameViewModel?>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(pending.Task);
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(quest, localization);
        menu.SetNavigationService(navigation);
        menu.AttachHandlers();

        var newGameTask = menu.NewGameAsync();
        menu.DetachHandlers();
        pending.SetResult(new GameViewModel(quest, localization));

        (await newGameTask).ShouldBeFalse();
        menu.IsBusy.ShouldBeFalse();
        menu.StatusMessage.ShouldBeNull();
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public async Task NewGameAsync_WhenSupersededWhileNavigationResolutionPending_DoesNotNavigate()
    {
        var localization = TestGameFactory.CreateLocalization();
        var quest = CreateQuest();
        var firstGame = new GameViewModel(quest, localization);
        var secondGame = new GameViewModel(quest, localization);
        var firstPending = new TaskCompletionSource<GameViewModel?>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        var navigation = Substitute.For<INavigationService>();
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ => Interlocked.Increment(ref calls) == 1
                ? firstPending.Task
                : Task.FromResult<GameViewModel?>(secondGame));
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(quest, localization);
        menu.SetNavigationService(navigation);

        var firstTask = menu.NewGameAsync();
        var secondTask = menu.NewGameAsync();
        firstPending.SetResult(firstGame);

        (await firstTask).ShouldBeFalse();
        (await secondTask).ShouldBeTrue();
        menu.IsBusy.ShouldBeFalse();
        await navigation.Received(1).NavigateToViewModelAsync(secondGame);
        await navigation.DidNotReceive().NavigateToViewModelAsync(firstGame);
    }

    [Fact]
    public async Task NewGameAsync_WhenNavigationFails_LeavesActiveSessionUnchanged()
    {
        var localization = TestGameFactory.CreateLocalization();
        var quest = CreateQuest();
        var writer = new GameViewModel(quest, localization);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        quest.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Yard);
        var navigation = Substitute.For<INavigationService>();
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ => Task.FromResult<GameViewModel?>(new GameViewModel(quest, localization)));
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.FromException(new InvalidOperationException("navigation failed")));
        var menu = new MainMenuViewModel(quest, localization);
        menu.SetNavigationService(navigation);

        var succeeded = await menu.NewGameAsync();

        succeeded.ShouldBeFalse();
        menu.StatusMessageKey.ShouldBe(PresentationTexts.ActionFailed);
        menu.IsBusy.ShouldBeFalse();
        quest.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Yard);
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenDetachedWhileNavigationResolutionPending_DoesNotNavigate()
    {
        var store = new InMemorySaveStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var localization = TestGameFactory.CreateLocalization();
        var navigation = Substitute.For<INavigationService>();
        var pending = new TaskCompletionSource<GameViewModel?>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(pending.Task);
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(writer.Quest, localization);
        menu.SetNavigationService(navigation);
        menu.AttachHandlers();

        var continueTask = menu.ContinueLatestAsync();
        await navigation.Received(1).GetNewViewModelAsync<GameViewModel>();
        menu.DetachHandlers();
        pending.SetResult(new GameViewModel(writer.Quest, localization));

        (await continueTask).ShouldBeFalse();
        menu.IsBusy.ShouldBeFalse();
        menu.StatusMessage.ShouldBeNull();
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenSupersededWhileNavigationResolutionPending_DoesNotNavigate()
    {
        var store = new InMemorySaveStore();
        var writer = TestGameFactory.CreateCustomGame(store: store.Store);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-1");
        var localization = TestGameFactory.CreateLocalization();
        var firstGame = new GameViewModel(writer.Quest, localization);
        var secondGame = new GameViewModel(writer.Quest, localization);
        var firstPending = new TaskCompletionSource<GameViewModel?>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        var navigation = Substitute.For<INavigationService>();
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ => Interlocked.Increment(ref calls) == 1
                ? firstPending.Task
                : Task.FromResult<GameViewModel?>(secondGame));
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(writer.Quest, localization);
        menu.SetNavigationService(navigation);

        var continueTask = menu.ContinueLatestAsync();
        await navigation.Received(1).GetNewViewModelAsync<GameViewModel>();
        var newGameTask = menu.NewGameAsync();
        firstPending.SetResult(firstGame);

        (await continueTask).ShouldBeFalse();
        (await newGameTask).ShouldBeTrue();
        await navigation.Received(1).NavigateToViewModelAsync(secondGame);
        await navigation.DidNotReceive().NavigateToViewModelAsync(firstGame);
    }

    [Fact]
    public async Task NewGameAsync_WhenNavigationDetachesMenu_StartsFreshSession()
    {
        var localization = TestGameFactory.CreateLocalization();
        var quest = CreateQuest();
        var existing = new GameViewModel(quest, localization);
        existing.Toolbar.SelectVerb(PresentationTestWorld.Use);
        existing.Scene.ClickHotspot(PresentationTestWorld.Door);
        quest.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Yard);
        var navigation = Substitute.For<INavigationService>();
        var navigated = new GameViewModel(quest, localization);
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ => Task.FromResult<GameViewModel?>(navigated));
        var menu = new MainMenuViewModel(quest, localization);
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(_ =>
            {
                menu.DetachHandlers();
                return Task.CompletedTask;
            });
        menu.SetNavigationService(navigation);
        menu.AttachHandlers();

        var succeeded = await menu.NewGameAsync();

        succeeded.ShouldBeTrue();
        quest.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Hall);
        navigated.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
        menu.StatusMessage.ShouldBeNull();
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenNewestSaveFailsValidation_LoadsOlderSave()
    {
        var time = new ManualTimeProvider(TestGameFactory.FixedNow);
        var store = new InMemorySaveStore();
        var localization = TestGameFactory.CreateLocalization();
        var quest = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(),
            store.Store,
            TestGameFactory.FixedNow,
            time);
        var writer = new GameViewModel(quest, localization);
        writer.Toolbar.SelectVerb(PresentationTestWorld.Use);
        writer.Scene.ClickHotspot(PresentationTestWorld.Door);
        await writer.SaveLoad.SaveAsync("slot-old");
        var invalid = quest.Session.CreateSave() with { Hero = null };
        var metadata = SaveSlotMetadata.FromSaveGame(
            "slot-new",
            invalid,
            TestGameFactory.FixedNow.AddMinutes(1),
            "save-new");
        await store.Store.SaveAsync(metadata, invalid);
        var navigation = Substitute.For<INavigationService>();
        GameViewModel? navigated = null;
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ =>
            {
                navigated = new GameViewModel(quest, localization);
                return Task.FromResult<GameViewModel?>(navigated);
            });
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = new MainMenuViewModel(quest, localization);
        menu.SetNavigationService(navigation);

        var succeeded = await menu.ContinueLatestAsync();

        succeeded.ShouldBeTrue();
        navigated.ShouldNotBeNull();
        navigated.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Yard);
        quest.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Yard);
        menu.StatusMessage.ShouldBeNull();
        await navigation.Received(1).NavigateToViewModelAsync(navigated);
    }

    [Fact]
    public async Task NewGameAsync_WhenCanceled_ReportsOperationCancelled()
    {
        var menu = CreateMenu();

        var succeeded = await menu.NewGameAsync(new CancellationToken(canceled: true));

        succeeded.ShouldBeFalse();
        menu.StatusMessageKey.ShouldBe(PresentationTexts.OperationCancelled);
        menu.StatusMessage.ShouldBe("loc:" + PresentationTexts.OperationCancelled.Value);
        menu.IsBusy.ShouldBeFalse();
        menu.Settings.OpenCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public async Task NewGameAsync_WhenNavigationThrowsUnexpectedException_ReportsActionFailed()
    {
        var navigation = Substitute.For<INavigationService>();
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(Task.FromException<GameViewModel?>(new Exception("boom")));
        var menu = CreateMenu(navigation: navigation);

        var succeeded = await menu.NewGameAsync();

        succeeded.ShouldBeFalse();
        menu.StatusMessageKey.ShouldBe(PresentationTexts.ActionFailed);
        menu.IsBusy.ShouldBeFalse();
        menu.Settings.OpenCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void Dispose_DetachesHandlersAndStopsRefreshingLocalizedState()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.mainmenu.title"] = "Title-1",
            ["ui.mainmenu.new-game"] = "New-1",
            ["ui.mainmenu.continue"] = "Continue-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var menu = CreateMenu(localization: localization);
        menu.AttachHandlers();
        translations["ui.mainmenu.title"] = "Title-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        menu.MainMenuTitle.ShouldBe("Title-2");

        menu.Dispose();
        translations["ui.mainmenu.title"] = "Title-3";
        TestGameFactory.RaiseLanguageChanged(localization);

        menu.MainMenuTitle.ShouldBe("Title-2");
    }

    [Fact]
    public void AttachHandlers_WhenCalledTwice_DetachesLanguageSubscriptionOnce()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.mainmenu.title"] = "Title-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var menu = CreateMenu(localization: localization);
        menu.AttachHandlers();
        translations["ui.mainmenu.title"] = "Title-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        menu.MainMenuTitle.ShouldBe("Title-2");

        menu.AttachHandlers();
        menu.DetachHandlers();
        translations["ui.mainmenu.title"] = "Title-3";
        TestGameFactory.RaiseLanguageChanged(localization);

        menu.MainMenuTitle.ShouldBe("Title-2");
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenSupersededAfterListingSaves_DoesNotLoadOrNavigate()
    {
        var snapshot = CreateQuest().Session.CreateSave();
        var metadata = SaveSlotMetadata.FromSaveGame(
            "slot-1",
            snapshot,
            TestGameFactory.FixedNow,
            "save-1");
        var listGate = new TaskCompletionSource<IReadOnlyList<SaveSlotMetadata>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(listGate.Task);
        var localization = TestGameFactory.CreateLocalization();
        var navigation = Substitute.For<INavigationService>();
        navigation.GetNewViewModelAsync<GameViewModel>()
            .Returns(_ => Task.FromResult<GameViewModel?>(new GameViewModel(CreateQuest(), localization)));
        navigation.NavigateToViewModelAsync(Arg.Any<GameViewModel>())
            .Returns(Task.CompletedTask);
        var menu = CreateMenu(store: store, navigation: navigation);
        var previousContext = SynchronizationContext.Current;
        var context = new QueueingSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(context);
        Task<bool> continueTask;
        Task<bool> newGameTask;
        try
        {
            continueTask = menu.ContinueLatestAsync();
            listGate.SetResult([metadata]);
            context.WaitForPost();
            newGameTask = menu.NewGameAsync();
            context.RunAll();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previousContext);
        }

        (await newGameTask).ShouldBeTrue();
        (await continueTask).ShouldBeFalse();
        await store.DidNotReceive().LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await navigation.Received(1).NavigateToViewModelAsync(Arg.Any<GameViewModel>());
        menu.IsBusy.ShouldBeFalse();
    }

    [Fact]
    public void SettingsLabel_ProjectsLocalizedLabelAndRefreshesOnLanguageChange()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [PresentationTexts.MainMenuSettings.Value] = "Settings-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var menu = CreateMenu(localization: localization);

        menu.SettingsLabel.ShouldBe("Settings-1");

        menu.AttachHandlers();
        translations[PresentationTexts.MainMenuSettings.Value] = "Settings-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        menu.SettingsLabel.ShouldBe("Settings-2");
        menu.DetachHandlers();
    }

    [Fact]
    public void OpenAndCloseSettingsCommands_ToggleSharedSettingsOverlay()
    {
        var menu = CreateMenu();

        menu.OpenSettingsCommand.Execute(null);
        menu.Settings.IsOpen.ShouldBeTrue();

        menu.CloseSettingsCommand.Execute(null);
        menu.Settings.IsOpen.ShouldBeFalse();
    }

    [Fact]
    public async Task NewGameAsync_WhenSettingsOpen_ReturnsFalseWithoutNavigating()
    {
        var navigation = Substitute.For<INavigationService>();
        var menu = CreateMenu(navigation: navigation);
        menu.Settings.Open();

        var succeeded = await menu.NewGameAsync();

        succeeded.ShouldBeFalse();
        menu.IsBusy.ShouldBeFalse();
        menu.StatusMessage.ShouldBeNull();
        await navigation.DidNotReceive().GetNewViewModelAsync<GameViewModel>();
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<GameViewModel>());
    }

    [Fact]
    public async Task ContinueLatestAsync_WhenSettingsOpen_ReturnsFalseWithoutListingSaves()
    {
        var store = Substitute.For<ISaveStore>();
        var navigation = Substitute.For<INavigationService>();
        var menu = CreateMenu(store: store, navigation: navigation);
        menu.Settings.Open();

        var succeeded = await menu.ContinueLatestAsync();

        succeeded.ShouldBeFalse();
        menu.IsBusy.ShouldBeFalse();
        menu.StatusMessage.ShouldBeNull();
        await store.DidNotReceive().ListAsync(Arg.Any<CancellationToken>());
        await navigation.DidNotReceive().GetNewViewModelAsync<GameViewModel>();
    }

    private static MainMenuViewModel CreateMenu(
        ILocalizationService? localization = null,
        ISaveStore? store = null,
        TimeProvider? timeProvider = null,
        INavigationService? navigation = null)
    {
        var menu = new MainMenuViewModel(
            CreateQuest(store, timeProvider),
            localization ?? TestGameFactory.CreateLocalization());
        if (navigation is not null)
        {
            menu.SetNavigationService(navigation);
        }

        return menu;
    }

    private static VovachkaQuest CreateQuest(
        ISaveStore? store = null,
        TimeProvider? timeProvider = null) =>
        new(
            PresentationTestWorld.CreateDefinition(),
            store ?? new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            timeProvider ?? new ManualTimeProvider(TestGameFactory.FixedNow));
}
