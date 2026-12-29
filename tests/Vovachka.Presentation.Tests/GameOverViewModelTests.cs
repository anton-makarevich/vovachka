using AsyncAwaitBestPractices.MVVM;
using Sanet.MVVM.Core.Services;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class GameOverViewModelTests
{
    [Fact]
    public void Constructor_ProjectsClosedLocalizedLabelsAndCommands()
    {
        var game = TestGameFactory.CreateAct1Game();

        var gameOver = game.GameOver;

        gameOver.IsOpen.ShouldBeFalse();
        gameOver.EndingId.ShouldBeNull();
        gameOver.Title.ShouldBe("loc:ui.gameover.title");
        gameOver.Reason.ShouldBe(string.Empty);
        gameOver.LoadLabel.ShouldBe("loc:ui.gameover.load");
        gameOver.MainMenuLabel.ShouldBe("loc:ui.gameover.main-menu");
        gameOver.ExitLabel.ShouldBe("loc:ui.gameover.exit");
        gameOver.LoadCommand.CanExecute(null).ShouldBeFalse();
        gameOver.MainMenuCommand.CanExecute(null).ShouldBeFalse();
        gameOver.ExitCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void SelfHammerFailureEnding_OpensGameOverWithTitleReasonAndLockedInput()
    {
        var game = TestGameFactory.CreateAct1Game();

        EndWithSuicide(game);

        game.IsEnded.ShouldBeTrue();
        game.EndingId.ShouldBe(Endings.Suicide);
        game.GameOver.IsOpen.ShouldBeTrue();
        game.GameOver.EndingId.ShouldBe(Endings.Suicide);
        game.GameOver.Title.ShouldBe("loc:ui.gameover.title");
        game.GameOver.Reason.ShouldBe("loc:self.hammer.death");
        game.HasBlockingOverlay.ShouldBeTrue();
        game.CanAcceptGameplayInput.ShouldBeFalse();
        game.Scene.ClickHotspotCommand.CanExecute(Hotspots.HallWardrobe).ShouldBeFalse();
        game.GameOver.LoadCommand.CanExecute(null).ShouldBeTrue();
        game.GameOver.MainMenuCommand.CanExecute(null).ShouldBeTrue();
        game.GameOver.ExitCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void ToiletAccidentFailureEnding_OpensGameOverWithExistingReasonText()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Update(TimeSpan.Zero);
        game.Session.State.Inventory.Add(Items.Key);
        game.Toolbar.SelectTool(Items.Key);
        game.Scene.ClickHotspot(Hotspots.HallExitStreet);

        game.Update(TimeSpan.FromSeconds(5));

        game.IsEnded.ShouldBeTrue();
        game.EndingId.ShouldBe(Endings.ToiletAccident);
        game.GameOver.IsOpen.ShouldBeTrue();
        game.GameOver.Reason.ShouldBe("loc:street.toilet-accident");
    }

    [Fact]
    public void SuccessEnding_DoesNotOpenGameOver()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);

        game.Scene.ClickHotspot(PresentationTestWorld.EndingChest);

        game.IsEnded.ShouldBeTrue();
        game.EndingId.ShouldBe(PresentationTestWorld.EndingWin);
        game.GameOver.IsOpen.ShouldBeFalse();
        game.GameOver.Reason.ShouldBe(string.Empty);
    }

    [Fact]
    public async Task LoadCommand_OpensSaveLoadAndLoadingSlotClearsGameOverAndResumes()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateAct1Game(store: store.Store);
        await game.SaveLoad.SaveAsync("slot-1");
        EndWithSuicide(game);
        game.GameOver.IsOpen.ShouldBeTrue();

        game.GameOver.LoadCommand.Execute(null);

        game.SaveLoad.IsOpen.ShouldBeTrue();
        game.CanAcceptGameplayInput.ShouldBeFalse();

        await game.SaveLoad.LoadCommand.ExecuteAsync("slot-1");

        game.GameOver.IsOpen.ShouldBeFalse();
        game.GameOver.EndingId.ShouldBeNull();
        game.GameOver.Reason.ShouldBe(string.Empty);
        game.EndingId.ShouldBeNull();
        game.Status.ShouldBe(QuestStatus.Running);
        game.SaveLoad.IsOpen.ShouldBeFalse();
        game.CanAcceptGameplayInput.ShouldBeTrue();
    }

    [Fact]
    public async Task LoadCommand_OpensLoadOnlyAndBlocksSavingEndedSession()
    {
        var store = new InMemorySaveStore();
        var game = TestGameFactory.CreateAct1Game(store: store.Store);
        await game.SaveLoad.SaveAsync("slot-1");
        var savedId = store.GetMetadata("slot-1")!.SaveId;
        EndWithSuicide(game);

        game.SaveLoad.SaveCommand.CanExecute("slot-1").ShouldBeFalse();
        game.SaveLoad.SaveNewCommand.CanExecute(null).ShouldBeFalse();

        game.GameOver.LoadCommand.Execute(null);

        game.SaveLoad.IsOpen.ShouldBeTrue();
        game.SaveLoad.IsLoadOnly.ShouldBeTrue();
        game.SaveLoad.SaveCommand.CanExecute("slot-1").ShouldBeFalse();
        game.SaveLoad.SaveNewCommand.CanExecute(null).ShouldBeFalse();

        await game.SaveLoad.SaveAsync("slot-1");
        await game.SaveLoad.SaveNewAsync();

        store.Saves.Count.ShouldBe(1);
        store.GetMetadata("slot-1")!.SaveId.ShouldBe(savedId);
    }

    [Fact]
    public void OnSessionReplaced_ClearsGameOverState()
    {
        var game = TestGameFactory.CreateAct1Game();
        EndWithSuicide(game);
        game.GameOver.IsOpen.ShouldBeTrue();

        game.Quest.NewGame();
        game.OnSessionReplaced();
        TestGameFactory.DismissIntroDialogue(game);

        game.IsEnded.ShouldBeFalse();
        game.EndingId.ShouldBeNull();
        game.GameOver.IsOpen.ShouldBeFalse();
        game.GameOver.EndingId.ShouldBeNull();
        game.GameOver.Reason.ShouldBe(string.Empty);
        game.CanAcceptGameplayInput.ShouldBeTrue();
    }

    [Fact]
    public async Task MainMenuCommand_WhenMainMenuRootExists_NavigatesToRoot()
    {
        var game = TestGameFactory.CreateAct1Game();
        var navigation = Substitute.For<INavigationService>();
        navigation.HasViewModel<MainMenuViewModel>().Returns(true);
        navigation.NavigateToRootAsync().Returns(Task.CompletedTask);
        game.SetNavigationService(navigation);
        EndWithSuicide(game);

        await game.GameOver.MainMenuCommand.ExecuteAsync();

        await navigation.Received(1).NavigateToRootAsync();
        await navigation.DidNotReceive().GetNewViewModelAsync<MainMenuViewModel>();
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<MainMenuViewModel>());
    }

    [Fact]
    public async Task MainMenuCommand_WhenMainMenuRootMissing_CreatesAndNavigatesToMainMenu()
    {
        var localization = TestGameFactory.CreateLocalization();
        var game = TestGameFactory.CreateAct1Game(localization: localization);
        var navigation = Substitute.For<INavigationService>();
        var mainMenu = new MainMenuViewModel(game.Quest, localization);
        navigation.GetNewViewModelAsync<MainMenuViewModel>()
            .Returns(Task.FromResult<MainMenuViewModel?>(mainMenu));
        navigation.NavigateToViewModelAsync(Arg.Any<MainMenuViewModel>())
            .Returns(Task.CompletedTask);
        game.SetNavigationService(navigation);
        EndWithSuicide(game);

        await game.GameOver.MainMenuCommand.ExecuteAsync();

        await navigation.DidNotReceive().NavigateToRootAsync();
        await navigation.Received(1).NavigateToViewModelAsync(mainMenu);
    }

    [Fact]
    public async Task MainMenuCommand_WhileNavigationInFlight_BlocksReentryAndRestoresAvailability()
    {
        var game = TestGameFactory.CreateAct1Game();
        var navigation = Substitute.For<INavigationService>();
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        navigation.HasViewModel<MainMenuViewModel>().Returns(true);
        navigation.NavigateToRootAsync().Returns(pending.Task);
        game.SetNavigationService(navigation);
        EndWithSuicide(game);

        var first = game.GameOver.MainMenuCommand.ExecuteAsync();

        game.GameOver.MainMenuCommand.CanExecute(null).ShouldBeFalse();
        await game.GameOver.MainMenuCommand.ExecuteAsync();
        await navigation.Received(1).NavigateToRootAsync();

        pending.SetResult();
        await first;

        game.GameOver.MainMenuCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void ExitCommand_RequestsApplicationExitThroughHostAbstraction()
    {
        var exit = Substitute.For<IApplicationExitService>();
        var game = TestGameFactory.CreateAct1Game(applicationExit: exit);
        EndWithSuicide(game);

        game.GameOver.ExitCommand.Execute(null);

        exit.Received(1).RequestExit();
    }

    [Fact]
    public void LanguageChanged_WhenAttached_RefreshesGameOverLabelsAndReason()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.gameover.title"] = "Over-1",
            ["ui.gameover.load"] = "Load-1",
            ["ui.gameover.main-menu"] = "Menu-1",
            ["ui.gameover.exit"] = "Exit-1",
            ["self.hammer.death"] = "Reason-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateAct1Game(localization: localization);
        EndWithSuicide(game);

        translations["ui.gameover.title"] = "Over-2";
        translations["ui.gameover.load"] = "Load-2";
        translations["ui.gameover.main-menu"] = "Menu-2";
        translations["ui.gameover.exit"] = "Exit-2";
        translations["self.hammer.death"] = "Reason-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.GameOver.Title.ShouldBe("Over-2");
        game.GameOver.Reason.ShouldBe("Reason-2");
        game.GameOver.LoadLabel.ShouldBe("Load-2");
        game.GameOver.MainMenuLabel.ShouldBe("Menu-2");
        game.GameOver.ExitLabel.ShouldBe("Exit-2");
    }

    [Fact]
    public void AttachHandlers_WhenAlreadyAttached_SubscribesToLanguageChangedOnce()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.gameover.title"] = "Over-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateAct1Game(localization: localization);

        game.GameOver.AttachHandlers();
        localization.ClearReceivedCalls();
        translations["ui.gameover.title"] = "Over-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.GameOver.Title.ShouldBe("Over-2");
        localization.Received(1).GetString("ui.gameover.title");
    }

    [Fact]
    public void Load_WhenGameOverClosed_DoesNotOpenSaveLoad()
    {
        var game = TestGameFactory.CreateAct1Game();

        game.GameOver.Load();

        game.SaveLoad.IsOpen.ShouldBeFalse();
        game.CanAcceptGameplayInput.ShouldBeTrue();
    }

    [Fact]
    public void Exit_WhenGameOverClosed_DoesNotRequestApplicationExit()
    {
        var exit = Substitute.For<IApplicationExitService>();
        var game = TestGameFactory.CreateAct1Game(applicationExit: exit);

        game.GameOver.Exit();

        exit.DidNotReceive().RequestExit();
    }

    [Fact]
    public void FailureEnding_WithMultipleReasonKeys_JoinsLocalizedLines()
    {
        var first = new TextKey("ui.gameover.reason.first");
        var second = new TextKey("ui.gameover.reason.second");
        var third = new TextKey("ui.gameover.reason.third");
        var endingId = new EndingId("ending.test.multiline-failure");
        var definition = PresentationTestWorld.CreateDefinition() with
        {
            Endings =
            [
                new EndingDefinition(endingId, EndingKind.Failure, [first, second, third])
            ],
            Rules =
            [
                new QuestRule(
                    new RuleId("rule.test.multiline-failure"),
                    RuleMatch.ForHotspot(PresentationTestWorld.Lever, PresentationTestWorld.Use),
                    Effects: [new EndGame(endingId)],
                    Approach: InteractionApproach.Immediate)
            ]
        };
        var quest = new VovachkaQuest(
            definition,
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);

        game.Scene.ClickHotspot(PresentationTestWorld.Lever);

        game.GameOver.IsOpen.ShouldBeTrue();
        game.GameOver.EndingId.ShouldBe(endingId);
        game.GameOver.Reason.ShouldBe(
            "loc:ui.gameover.reason.first" + Environment.NewLine +
            "loc:ui.gameover.reason.second" + Environment.NewLine +
            "loc:ui.gameover.reason.third");
    }

    [Fact]
    public void ExitCommand_WhenNoExitServiceInjected_LeavesGameOverStateUnchanged()
    {
        var game = TestGameFactory.CreateAct1Game();
        EndWithSuicide(game);

        game.GameOver.ExitCommand.Execute(null);

        game.GameOver.IsOpen.ShouldBeTrue();
        game.IsEnded.ShouldBeTrue();
    }

    [Fact]
    public async Task MainMenuCommand_WhenNavigationServiceNotSet_KeepsGameOverOpen()
    {
        var game = TestGameFactory.CreateAct1Game();
        EndWithSuicide(game);

        await game.GameOver.MainMenuCommand.ExecuteAsync();

        game.GameOver.IsOpen.ShouldBeTrue();
        game.CanAcceptGameplayInput.ShouldBeFalse();
    }

    [Fact]
    public async Task MainMenuCommand_WhenNavigationReturnsNull_DoesNotNavigateAndKeepsGameOverOpen()
    {
        var localization = TestGameFactory.CreateLocalization();
        var game = TestGameFactory.CreateAct1Game(localization: localization);
        var navigation = Substitute.For<INavigationService>();
        navigation.GetNewViewModelAsync<MainMenuViewModel>()
            .Returns(Task.FromResult<MainMenuViewModel?>(null));
        game.SetNavigationService(navigation);
        EndWithSuicide(game);

        await game.GameOver.MainMenuCommand.ExecuteAsync();

        await navigation.DidNotReceive().NavigateToRootAsync();
        await navigation.DidNotReceive().NavigateToViewModelAsync(Arg.Any<MainMenuViewModel>());
        game.GameOver.IsOpen.ShouldBeTrue();
    }

    [Fact]
    public async Task MainMenuCommand_WhenNavigationThrowsInvalidOperation_KeepsGameOverOpenForRetry()
    {
        var game = TestGameFactory.CreateAct1Game();
        var navigation = Substitute.For<INavigationService>();
        navigation.HasViewModel<MainMenuViewModel>().Returns(true);
        navigation.NavigateToRootAsync()
            .Returns(_ => Task.FromException(new InvalidOperationException("Screen set failed")),
                _ => Task.CompletedTask);
        game.SetNavigationService(navigation);
        EndWithSuicide(game);

        await game.GameOver.MainMenuCommand.ExecuteAsync();

        game.GameOver.IsOpen.ShouldBeTrue();
        await navigation.Received(1).NavigateToRootAsync();

        await game.GameOver.MainMenuCommand.ExecuteAsync();

        await navigation.Received(2).NavigateToRootAsync();
    }

    [Fact]
    public async Task MainMenuCommand_WhenNavigationThrowsUnexpectedException_KeepsGameOverOpenForRetry()
    {
        var game = TestGameFactory.CreateAct1Game();
        var navigation = Substitute.For<INavigationService>();
        var navigated = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        navigation.HasViewModel<MainMenuViewModel>().Returns(true);
        navigation.NavigateToRootAsync()
            .Returns(_ => Task.FromException(new NotSupportedException("unregistered")));
        game.SetNavigationService(navigation);
        EndWithSuicide(game);

        game.GameOver.MainMenuCommand.Execute(null);

        game.GameOver.IsOpen.ShouldBeTrue();
        navigation.NavigateToRootAsync()
            .Returns(_ =>
            {
                navigated.TrySetResult();
                return Task.CompletedTask;
            });

        game.GameOver.MainMenuCommand.Execute(null);
        await navigated.Task;

        await navigation.Received(2).NavigateToRootAsync();
    }

    private static void EndWithSuicide(GameViewModel game)
    {
        game.Update(TimeSpan.Zero);
        game.Session.State.Inventory.Add(Items.Hammer);
        game.Session.State.Variables[Variables.HammerHits] = 2;
        game.Execute(session => session.Interact(new InteractionRequest(
            Verbs.Use,
            Items.Hammer,
            new InteractionTarget.Actor(Actors.Hero))));
    }
}
