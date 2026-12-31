using Sanet.Localization;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Localization;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class GameViewModelTests
{
    [Fact]
    public void Constructor_ProjectsSessionAndChildren()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();

        game.Status.ShouldBe(QuestStatus.Running);
        game.InputLocked.ShouldBeFalse();
        game.IsPaused.ShouldBeFalse();
        game.IsEnded.ShouldBeFalse();
        game.EndingId.ShouldBeNull();
        game.IsMenuOpen.ShouldBeFalse();
        game.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
        game.Inventory.Items.ShouldBeEmpty();
        game.MessageLog.HasEntries.ShouldBeFalse();
        game.Dialogue.IsActive.ShouldBeFalse();
        game.SaveLoad.Slots.ShouldBeEmpty();
        game.Menu.IsOpen.ShouldBeFalse();
        game.Settings.IsOpen.ShouldBeFalse();
        game.IsSettingsOpen.ShouldBeFalse();
        game.CanOpenSettings.ShouldBeFalse();
    }

    [Fact]
    public void GameViewModelFactory_WithInjectedChildFactory_UsesSuppliedChildrenAndCommand()
    {
        var localization = TestGameFactory.CreateLocalization();
        var quest = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(),
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var childFactory = new TestGameViewModelChildFactory();

        var game = new GameViewModelFactory(childFactory).Create(quest, localization);

        childFactory.CreatedToolbar.ShouldBeSameAs(game.Toolbar);
        childFactory.CreatedScene.ShouldBeSameAs(game.Scene);
        childFactory.CreatedInventory.ShouldBeSameAs(game.Inventory);
        childFactory.CreatedMessageLog.ShouldBeSameAs(game.MessageLog);
        childFactory.CreatedDialogue.ShouldBeSameAs(game.Dialogue);
        childFactory.CreatedSaveLoad.ShouldBeSameAs(game.SaveLoad);
        childFactory.CreatedMenu.ShouldBeSameAs(game.Menu);
        childFactory.CreatedSettings.ShouldBeSameAs(game.Settings);
        childFactory.CreatedGameOver.ShouldBeSameAs(game.GameOver);
        childFactory.Host.ShouldNotBeNull();
        childFactory.Localization.ShouldBeSameAs(localization);
        game.Status.ShouldBe(QuestStatus.Running);
    }

    [Fact]
    public void Host_WhenMenuOpensAndCloses_MirrorsGameInputLocked()
    {
        var localization = TestGameFactory.CreateLocalization();
        var quest = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(),
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var childFactory = new TestGameViewModelChildFactory();

        var game = new GameViewModelFactory(childFactory).Create(quest, localization);

        childFactory.Host.ShouldNotBeNull();
        childFactory.Host!.InputLocked.ShouldBeFalse();
        game.OpenMenuCommand.Execute(null);
        childFactory.Host.InputLocked.ShouldBeTrue();
        game.CloseMenuCommand.Execute(null);
        childFactory.Host.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void CloseMenu_WhenMenuCloses_InvalidatesInventoryCommands()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.OpenMenu();
        game.Inventory.OpenCommand.CanExecute(null).ShouldBeFalse();
        var observations = new List<(bool IsMenuOpen, bool CanExecute)>();
        game.Inventory.OpenCommand.CanExecuteChanged += (_, _) =>
            observations.Add((game.IsMenuOpen, game.Inventory.OpenCommand.CanExecute(null)));

        game.CloseMenu();

        game.IsMenuOpen.ShouldBeFalse();
        game.Inventory.OpenCommand.CanExecute(null).ShouldBeTrue();
        observations.ShouldContain(observation => !observation.IsMenuOpen && observation.CanExecute);
    }

    [Fact]
    public void CloseInventory_WhenInventoryCloses_InvalidatesMenuCommands()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Inventory.Open();
        game.OpenMenuCommand.CanExecute(null).ShouldBeFalse();
        var observations = new List<(bool IsInventoryOpen, bool CanExecute)>();
        game.OpenMenuCommand.CanExecuteChanged += (_, _) =>
            observations.Add((game.Inventory.IsOpen, game.OpenMenuCommand.CanExecute(null)));

        game.Inventory.Close();

        game.Inventory.IsOpen.ShouldBeFalse();
        game.OpenMenuCommand.CanExecute(null).ShouldBeTrue();
        observations.ShouldContain(observation => !observation.IsInventoryOpen && observation.CanExecute);
    }

    [Fact]
    public void MenuCommands_WhenExecuted_PauseAndResumeWithMenuReason()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();

        game.OpenMenuCommand.Execute(null);
        game.IsMenuOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
        game.IsPaused.ShouldBeTrue();
        game.InputLocked.ShouldBeTrue();
        game.OpenMenuCommand.CanExecute(null).ShouldBeFalse();
        game.CloseMenuCommand.CanExecute(null).ShouldBeTrue();
        game.CloseMenuCommand.Execute(null);
        game.IsMenuOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
        game.IsPaused.ShouldBeFalse();
        game.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void OpenAndCloseMenu_NotifySettingsCommandAvailability()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        var observations = new List<(bool IsMenuOpen, bool CanExecute)>();
        game.OpenSettingsCommand.CanExecuteChanged += (_, _) =>
            observations.Add((game.IsMenuOpen, game.OpenSettingsCommand.CanExecute(null)));

        game.OpenMenu();

        game.OpenSettingsCommand.CanExecute(null).ShouldBeTrue();
        observations.ShouldContain(observation => observation.IsMenuOpen && observation.CanExecute);

        game.CloseMenu();

        game.OpenSettingsCommand.CanExecute(null).ShouldBeFalse();
        observations.ShouldContain(observation => !observation.IsMenuOpen && !observation.CanExecute);
    }

    [Fact]
    public void OpenSettings_WhenMenuOpen_RetainsMenuPauseAndBlocksInput()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.OpenMenu();

        game.CanOpenSettings.ShouldBeTrue();
        game.OpenSettingsCommand.Execute(null);

        game.IsSettingsOpen.ShouldBeTrue();
        game.IsMenuOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
        game.CanAcceptGameplayInput.ShouldBeFalse();
        game.CanOpenSaveLoad.ShouldBeFalse();
        game.CanOpenMenu.ShouldBeFalse();
        game.OpenMenuCommand.CanExecute(null).ShouldBeFalse();
        game.ToggleMenuCommand.CanExecute(null).ShouldBeFalse();
        game.SaveLoad.OpenCommand.CanExecute(null).ShouldBeFalse();
        var closeOutcome = game.CloseMenu();
        closeOutcome.Accepted.ShouldBeFalse();
        closeOutcome.RejectionReason.ShouldBe("settings is open");
        game.IsMenuOpen.ShouldBeTrue();
    }

    [Fact]
    public void CloseSettings_ReturnsToOpenPauseMenuAndResumesOnlyAfterMenuCloses()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.OpenMenu();
        game.OpenSettingsCommand.Execute(null);

        game.CloseSettingsCommand.Execute(null);

        game.IsSettingsOpen.ShouldBeFalse();
        game.IsMenuOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
        game.CanAcceptGameplayInput.ShouldBeFalse();
        game.CanOpenSettings.ShouldBeTrue();
        game.CloseMenu();
        game.IsMenuOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void OpenSettings_WhenMenuClosed_IsBlocked()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();

        game.CanOpenSettings.ShouldBeFalse();
        game.OpenSettingsCommand.CanExecute(null).ShouldBeFalse();
        game.OpenSettingsCommand.Execute(null);

        game.IsSettingsOpen.ShouldBeFalse();
        game.IsMenuOpen.ShouldBeFalse();
    }

    [Fact]
    public void OnSessionReplaced_WhenSettingsOpen_ClosesSettingsAndMenu()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.OpenMenu();
        game.OpenSettingsCommand.Execute(null);

        game.Quest.NewGame();
        game.OnSessionReplaced();

        game.IsSettingsOpen.ShouldBeFalse();
        game.IsMenuOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void OpenMenu_WhenInventoryOpen_IsRejectedAndDoesNotStackPauseReasons()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Inventory.Open();

        var outcome = game.OpenMenu();

        outcome.Accepted.ShouldBeFalse();
        game.IsMenuOpen.ShouldBeFalse();
        game.OpenMenuCommand.CanExecute(null).ShouldBeFalse();
        game.Inventory.Close();
        game.Session.IsPaused.ShouldBeFalse();
        game.OpenMenuCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void OpenMenu_WhenDialogueActive_IsRejectedAndDoesNotStackPauseReasons()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.StartLetterDialogue();

        var outcome = game.OpenMenu();

        outcome.Accepted.ShouldBeFalse();
        game.IsMenuOpen.ShouldBeFalse();
        game.OpenMenuCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void OpenMenu_WhenSaveLoadOpen_IsRejectedAndOverlaysStayExclusive()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.SaveLoad.Open();

        var outcome = game.OpenMenu();

        outcome.Accepted.ShouldBeFalse();
        game.IsMenuOpen.ShouldBeFalse();
        game.OpenMenuCommand.CanExecute(null).ShouldBeFalse();
        game.SaveLoad.IsOpen.ShouldBeTrue();
        game.SaveLoad.Close();
        game.OpenMenuCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void SaveLoadOpenAndClose_NotifiesMenuCommandAvailability()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.OpenMenuCommand.CanExecute(null).ShouldBeTrue();
        var propertyChanges = new List<string?>();
        game.PropertyChanged += (_, args) => propertyChanges.Add(args.PropertyName);

        game.SaveLoad.Open();
        game.OpenMenuCommand.CanExecute(null).ShouldBeFalse();
        propertyChanges.Count(name => name == nameof(GameViewModel.CanOpenMenu)).ShouldBe(1);
        game.SaveLoad.Open();
        propertyChanges.Count(name => name == nameof(GameViewModel.CanOpenMenu)).ShouldBe(1);

        var observations = new List<(bool SaveLoadOpen, bool CanExecute)>();
        game.OpenMenuCommand.CanExecuteChanged += (_, _) =>
            observations.Add((game.SaveLoad.IsOpen, game.OpenMenuCommand.CanExecute(null)));

        game.SaveLoad.Close();
        game.OpenMenuCommand.CanExecute(null).ShouldBeTrue();
        observations.ShouldContain(observation => !observation.SaveLoadOpen && observation.CanExecute);
    }

    [Fact]
    public void CanOpenSaveLoad_WhenInventoryMenuOrDialogueOpen_IsFalse()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.CanOpenSaveLoad.ShouldBeTrue();

        game.Inventory.Open();
        game.CanOpenSaveLoad.ShouldBeFalse();
        game.SaveLoad.Open();
        game.SaveLoad.IsOpen.ShouldBeFalse();
        game.Inventory.Close();
        game.CanOpenSaveLoad.ShouldBeTrue();

        game.OpenMenu();
        game.CanOpenSaveLoad.ShouldBeFalse();
        game.CloseMenu();
        game.CanOpenSaveLoad.ShouldBeTrue();

        game.StartLetterDialogue();
        game.CanOpenSaveLoad.ShouldBeFalse();
    }

    [Fact]
    public void HasBlockingOverlay_WhenBlockingOverlaysOpen_ReflectsBlockingState()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.HasBlockingOverlay.ShouldBeFalse();

        game.Inventory.Open();
        game.HasBlockingOverlay.ShouldBeTrue();

        game.Inventory.Close();
        game.OpenMenu();
        game.HasBlockingOverlay.ShouldBeTrue();

        game.CloseMenu();
        game.SaveLoad.Open();
        game.HasBlockingOverlay.ShouldBeTrue();

        game.SaveLoad.Close();
        game.StartLetterDialogue();
        game.HasBlockingOverlay.ShouldBeTrue();
    }

    [Fact]
    public void SaveLoadOpen_DisablesGameplayInputAndSceneCommands()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.CanAcceptGameplayInput.ShouldBeTrue();
        game.Scene.ClickHotspotCommand.CanExecute(PresentationTestWorld.Door).ShouldBeTrue();

        game.SaveLoad.Open();

        game.CanAcceptGameplayInput.ShouldBeFalse();
        game.Scene.ClickHotspotCommand.CanExecute(PresentationTestWorld.Door).ShouldBeFalse();
        var outcome = game.Scene.ClickHotspot(PresentationTestWorld.Door);
        outcome.Accepted.ShouldBeFalse();
        game.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);

        game.SaveLoad.Close();

        game.CanAcceptGameplayInput.ShouldBeTrue();
        game.Scene.ClickHotspotCommand.CanExecute(PresentationTestWorld.Door).ShouldBeTrue();
        game.Scene.ClickHotspot(PresentationTestWorld.Door).Accepted.ShouldBeTrue();
        game.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Yard);
    }

    [Fact]
    public void HostCues_FromOutcomeEvents_AreRaisedForHost()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);

        game.Scene.ClickHotspot(PresentationTestWorld.Lever);

        cues.OfType<SoundHostCue>().ShouldContain(cue => cue.Cue == PresentationTestWorld.SoundCue && !cue.Loop);
        cues.OfType<MusicHostCue>().ShouldContain(cue => cue.Cue == PresentationTestWorld.MusicCue);
        cues.OfType<AnimationHostCue>().ShouldContain(cue =>
            cue.Cue == PresentationTestWorld.AnimationCue && cue.Actor == PresentationTestWorld.Hero);
        cues.OfType<ShakeScreenHostCue>().ShouldContain(cue => Math.Abs(cue.DurationSeconds - 0.5) < 0.001);
        cues.OfType<SceneTransitionHostCue>().ShouldBeEmpty();
    }

    [Fact]
    public void HostCue_FromSceneChanged_RaisesSceneTransitionCue()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);

        game.Scene.ClickHotspot(PresentationTestWorld.Door);

        var transition = cues.OfType<SceneTransitionHostCue>().ShouldHaveSingleItem();
        transition.From.ShouldBe(PresentationTestWorld.Hall);
        transition.To.ShouldBe(PresentationTestWorld.Yard);
        transition.Spawn.ShouldBe(PresentationTestWorld.YardGate);
        transition.Style.ShouldBe(SceneTransitionStyle.Fade);
        transition.Cause.ShouldBe(SceneNavigationCause.PlayerExit);
    }

    [Fact]
    public void EndGameEvent_WhenRaised_UpdatesStatusEndingAndMessageLog()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);

        game.Scene.ClickHotspot(PresentationTestWorld.EndingChest);

        game.Status.ShouldBe(QuestStatus.Ended);
        game.IsEnded.ShouldBeTrue();
        game.EndingId.ShouldBe(PresentationTestWorld.EndingWin);
        game.MessageLog.Entries.ShouldContain(entry => entry.Text == "loc:text.test.ending");
        game.Dialogue.IsActive.ShouldBeFalse();
    }

    [Fact]
    public void OnSessionReplaced_WhenSessionStartsNewGame_ResetsPresentationState()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);
        game.Scene.ClickHotspot(PresentationTestWorld.Lever);
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.Door);
        game.Inventory.SelectItem(PresentationTestWorld.Coin);
        game.Inventory.Open();
        game.MessageLog.Entries.ShouldNotBeEmpty();

        game.Quest.NewGame();
        game.OnSessionReplaced();

        game.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
        game.Inventory.Items.ShouldBeEmpty();
        game.Inventory.IsOpen.ShouldBeFalse();
        game.Toolbar.ActiveVerbId.ShouldBe(PresentationTestWorld.Walk);
        game.Toolbar.ActiveToolId.ShouldBeNull();
        game.MessageLog.Entries.ShouldBeEmpty();
        game.Dialogue.IsActive.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
        game.IsPaused.ShouldBeFalse();
        game.IsEnded.ShouldBeFalse();
        game.EndingId.ShouldBeNull();
        game.IsMenuOpen.ShouldBeFalse();
    }

    [Fact]
    public void OnSessionReplaced_WhenNewSessionHasStartEffects_RoutesStartupEvents()
    {
        var definition = PresentationTestWorld.CreateDefinition(
        [
            new PlayMusic(PresentationTestWorld.MusicCue),
            new ShowMessage(PresentationTestWorld.TextWorldDefault)
        ]);
        var quest = new VovachkaQuest(
            definition,
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);

        quest.NewGame();
        game.OnSessionReplaced();

        cues.OfType<MusicHostCue>().ShouldContain(cue => cue.Cue == PresentationTestWorld.MusicCue);
        game.MessageLog.Entries.ShouldContain(entry => entry.Text == "loc:text.test.default");
    }

    [Fact]
    public async Task LoadAsync_WhenLoadedSessionHasStartupEffects_DoesNotReplayStartupEvents()
    {
        var definition = PresentationTestWorld.CreateDefinition(
        [
            new PlayMusic(PresentationTestWorld.MusicCue),
            new ShowMessage(PresentationTestWorld.TextWorldDefault)
        ]);
        var store = new InMemorySaveStore();
        var writer = new GameViewModel(
            new VovachkaQuest(
                definition,
                store.Store,
                TestGameFactory.FixedNow,
                new ManualTimeProvider(TestGameFactory.FixedNow)),
            TestGameFactory.CreateLocalization());
        await writer.SaveLoad.SaveAsync("slot-1");
        var reader = new GameViewModel(
            new VovachkaQuest(
                definition,
                store.Store,
                TestGameFactory.FixedNow,
                new ManualTimeProvider(TestGameFactory.FixedNow)),
            TestGameFactory.CreateLocalization());
        var cues = new List<HostCue>();
        reader.HostCueRequested += (_, cue) => cues.Add(cue);

        await reader.SaveLoad.LoadAsync("slot-1");

        cues.OfType<MusicHostCue>().ShouldBeEmpty();
        reader.MessageLog.Entries.ShouldBeEmpty();
        reader.Quest.Session.StartupEvents.ShouldBeEmpty();
    }

    [Fact]
    public void AttachHandlers_WhenInjectedSessionIsMidDialogue_ActivatesDialogueAndCommands()
    {
        var quest = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(),
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        quest.Session.Interact(new InteractionRequest(
            PresentationTestWorld.Use,
            null,
            new InteractionTarget.Hotspot(PresentationTestWorld.DialogueChest)));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        game.Dialogue.IsActive.ShouldBeFalse();

        game.AttachHandlers();

        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.DialogueId.ShouldBe(PresentationTestWorld.LetterDialogue);
        game.Dialogue.Text.ShouldBe("loc:text.test.dialogue.line");
        game.Dialogue.ContinueCommand.CanExecute(null).ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
    }

    [Fact]
    public void AttachHandlers_WhenRestoringMidDialogueWithoutSubscribers_PreservesChapterMusicForFirstUpdate()
    {
        var quest = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(chapterAmbience: PresentationTestWorld.MusicCue),
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        quest.Session.Interact(new InteractionRequest(
            PresentationTestWorld.Use,
            null,
            new InteractionTarget.Hotspot(PresentationTestWorld.DialogueChest)));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());

        game.AttachHandlers();
        game.Dialogue.IsActive.ShouldBeTrue();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);

        game.Update(TimeSpan.Zero);
        game.Update(TimeSpan.Zero);

        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(PresentationTestWorld.MusicCue);
        cues.OfType<StopMusicHostCue>().ShouldBeEmpty();
    }

    [Fact]
    public void AttachHandlers_WhenSubscribedBeforeAttach_SyncsChapterMusicWithoutDuplicates()
    {
        var quest = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(chapterAmbience: PresentationTestWorld.MusicCue),
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);

        game.AttachHandlers();
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(PresentationTestWorld.MusicCue);
        cues.OfType<StopMusicHostCue>().ShouldBeEmpty();

        game.Update(TimeSpan.Zero);
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(PresentationTestWorld.MusicCue);
        cues.OfType<StopMusicHostCue>().ShouldBeEmpty();
    }

    [Fact]
    public void AttachHandlers_WhenSubscriberResubscribes_EmitsCurrentChapterMusicAgain()
    {
        var quest = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(chapterAmbience: PresentationTestWorld.MusicCue),
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        var firstCues = new List<HostCue>();
        EventHandler<HostCue> firstHandler = (_, cue) => firstCues.Add(cue);
        game.HostCueRequested += firstHandler;
        game.Update(TimeSpan.Zero);

        game.HostCueRequested -= firstHandler;
        var resumedCues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => resumedCues.Add(cue);
        game.Update(TimeSpan.Zero);

        firstCues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(PresentationTestWorld.MusicCue);
        resumedCues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(PresentationTestWorld.MusicCue);
        resumedCues.OfType<StopMusicHostCue>().ShouldBeEmpty();
    }

    [Fact]
    public void Update_WhenLeavingSceneAmbienceForNoAmbienceScene_EmitsStopMusicOnce()
    {
        var quest = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(hallAmbience: PresentationTestWorld.MusicCue),
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Update(TimeSpan.Zero);
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(PresentationTestWorld.MusicCue);

        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.Door);
        game.Update(TimeSpan.Zero);
        game.Update(TimeSpan.Zero);

        game.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Yard);
        cues.OfType<StopMusicHostCue>().ShouldHaveSingleItem();
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(PresentationTestWorld.MusicCue);
    }

    [Fact]
    public void AttachHandlers_WhenInitialSessionHasStartupEffects_RoutesStartupEventsOnce()
    {
        var definition = PresentationTestWorld.CreateDefinition(
        [
            new PlaySound(PresentationTestWorld.SoundCue),
            new ShowMessage(PresentationTestWorld.TextWorldDefault)
        ]);
        var quest = new VovachkaQuest(
            definition,
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.MessageLog.Entries.ShouldBeEmpty();

        game.AttachHandlers();

        cues.OfType<SoundHostCue>().ShouldContain(cue => cue.Cue == PresentationTestWorld.SoundCue);
        game.MessageLog.Entries.ShouldContain(entry => entry.Text == "loc:text.test.default");
        game.DetachHandlers();
        game.AttachHandlers();
        cues.OfType<SoundHostCue>().Count(cue => cue.Cue == PresentationTestWorld.SoundCue).ShouldBe(1);
    }

    [Fact]
    public void Update_InAct1Rooms_KeepsHallMusicContinuousAcrossTransitions()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);

        game.Update(TimeSpan.Zero);
        game.Update(TimeSpan.Zero);
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(AudioCues.MusicHall);
        cues.OfType<StopMusicHostCue>().ShouldBeEmpty();

        var route = new (HotspotId Hotspot, VerbId Verb, SceneId ExpectedScene)[]
        {
            (Hotspots.HallExitBedroom, Verbs.Use, Scenes.HomeBedroom),
            (Hotspots.BedroomExitHall, Verbs.Use, Scenes.HomeHall),
            (Hotspots.HallExitLiving, Verbs.Walk, Scenes.HomeLiving),
            (Hotspots.LivingExitHall, Verbs.Walk, Scenes.HomeHall),
            (Hotspots.HallExitCorridor, Verbs.Walk, Scenes.HomeCorridor),
            (Hotspots.CorridorExitHall, Verbs.Walk, Scenes.HomeHall)
        };
        foreach (var (hotspot, verb, expectedScene) in route)
        {
            game.Toolbar.SelectVerb(verb);
            game.Scene.ClickHotspot(hotspot);
            game.Update(TimeSpan.FromSeconds(5));
            game.Scene.CurrentSceneId.ShouldBe(expectedScene);
        }

        game.Update(TimeSpan.Zero);
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(AudioCues.MusicHall);
        cues.OfType<StopMusicHostCue>().ShouldBeEmpty();
    }

    [Fact]
    public void Update_EnteringStreetFromAct1Hall_SwitchesToStreetMusic()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Update(TimeSpan.Zero);

        game.Session.State.Flags.Add(Flags.ToiletDone);
        game.Session.State.Inventory.Add(Items.Key);
        game.Toolbar.SelectTool(Items.Key);
        game.Scene.ClickHotspot(Hotspots.HallExitStreet);
        game.Update(TimeSpan.FromSeconds(5));

        game.Scene.CurrentSceneId.ShouldBe(Scenes.Street);
        game.Session.State.Chapter.ShouldBe(Chapters.Act2);
        cues.OfType<MusicHostCue>().Select(cue => cue.Cue)
            .ShouldBe([AudioCues.MusicHall, AudioCues.MusicStreet]);
        cues.OfType<StopMusicHostCue>().ShouldBeEmpty();
    }

    [Fact]
    public void Update_EnteringStreetWithoutToilet_EndsWithToiletAccident()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Update(TimeSpan.Zero);
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(AudioCues.MusicHall);
        cues.Clear();
        game.Session.State.Inventory.Add(Items.Key);
        game.Toolbar.SelectTool(Items.Key);
        game.Scene.ClickHotspot(Hotspots.HallExitStreet);

        game.Update(TimeSpan.FromSeconds(5));

        game.Scene.CurrentSceneId.ShouldBe(Scenes.Street);
        game.IsEnded.ShouldBeTrue();
        game.EndingId.ShouldBe(Endings.ToiletAccident);
        game.MessageLog.Entries.ShouldContain(entry =>
            entry.TextKey == Texts.StreetToiletAccident);
        cues.OfType<MusicHostCue>().Select(cue => cue.Cue)
            .ShouldBe([AudioCues.MusicFailure]);
    }

    [Fact]
    public void Update_HallBedroomAndStreetDoors_RaisesDoorSoundCues()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Update(TimeSpan.Zero);
        cues.Clear();

        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallExitBedroom);
        game.Update(TimeSpan.FromSeconds(5));
        cues.OfType<SoundHostCue>().ShouldContain(cue => cue.Cue == AudioCues.Door);

        cues.Clear();
        game.Scene.ClickHotspot(Hotspots.BedroomExitHall);
        game.Update(TimeSpan.FromSeconds(5));
        cues.OfType<SoundHostCue>().ShouldContain(cue => cue.Cue == AudioCues.Door);

        cues.Clear();
        game.Session.State.Flags.Add(Flags.ToiletDone);
        game.Session.State.Inventory.Add(Items.Key);
        game.Toolbar.SelectTool(Items.Key);
        game.Scene.ClickHotspot(Hotspots.HallExitStreet);
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.CurrentSceneId.ShouldBe(Scenes.Street);
        cues.OfType<SoundHostCue>().ShouldContain(cue => cue.Cue == AudioCues.Door);
    }

    [Fact]
    public void Execute_ThirdSelfHammerHit_EndsWithFailureMusic()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Update(TimeSpan.Zero);
        cues.Clear();
        game.Session.State.Inventory.Add(Items.Hammer);
        game.Session.State.Variables[Variables.HammerHits] = 2;

        var outcome = game.Execute(session => session.Interact(new InteractionRequest(
            Verbs.Use,
            Items.Hammer,
            new InteractionTarget.Actor(Actors.Hero))));

        outcome.Accepted.ShouldBeTrue();
        game.IsEnded.ShouldBeTrue();
        game.EndingId.ShouldBe(Endings.Suicide);
        cues.OfType<MusicHostCue>().Select(cue => cue.Cue)
            .ShouldBe([AudioCues.MusicFailure]);
    }

    [Fact]
    public void OnSessionReplaced_AfterFailureEnding_RaisesHallMusic()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Update(TimeSpan.Zero);
        game.Session.State.Inventory.Add(Items.Hammer);
        game.Session.State.Variables[Variables.HammerHits] = 2;
        game.Execute(session => session.Interact(new InteractionRequest(
            Verbs.Use,
            Items.Hammer,
            new InteractionTarget.Actor(Actors.Hero))));
        cues.Clear();

        game.Quest.NewGame();
        game.OnSessionReplaced();

        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(AudioCues.MusicHall);
    }

    [Fact]
    public async Task OnSessionReplaced_WithinAct1_DoesNotStopOrRestartMusic()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);

        game.Update(TimeSpan.Zero);
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(AudioCues.MusicHall);

        game.Session.EnterScene(Scenes.HomeBedroom, Spawns.HomeBedroomFromHall);
        await game.SaveLoad.SaveAsync("bedroom");
        cues.Clear();
        game.Quest.NewGame();
        game.OnSessionReplaced();
        cues.OfType<MusicHostCue>().ShouldBeEmpty();
        cues.OfType<StopMusicHostCue>().ShouldBeEmpty();

        await game.SaveLoad.LoadAsync("bedroom");
        game.Update(TimeSpan.Zero);

        game.Scene.CurrentSceneId.ShouldBe(Scenes.HomeBedroom);
        cues.OfType<MusicHostCue>().ShouldBeEmpty();
        cues.OfType<StopMusicHostCue>().ShouldBeEmpty();
    }

    [Fact]
    public void OnSessionReplaced_FromAct2StreetToNewAct1Game_SwitchesToHallMusic()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Update(TimeSpan.Zero);

        game.Session.State.Flags.Add(Flags.ToiletDone);
        game.Session.State.Chapter = Chapters.Act2;
        game.Session.EnterScene(Scenes.Street, Spawns.StreetFromHall);
        game.Update(TimeSpan.Zero);
        cues.OfType<MusicHostCue>().Last().Cue.ShouldBe(AudioCues.MusicStreet);
        cues.Clear();

        game.Quest.NewGame();
        game.OnSessionReplaced();

        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(AudioCues.MusicHall);
        cues.OfType<StopMusicHostCue>().ShouldBeEmpty();
    }

    [Fact]
    public async Task LoadAsync_WhenLoadingAct2StreetSave_SwitchesToStreetMusicOnce()
    {
        var store = new InMemorySaveStore();
        var writer = TestGameFactory.CreateAct1Game(store: store.Store);
        writer.Update(TimeSpan.Zero);
        writer.Session.State.Flags.Add(Flags.ToiletDone);
        writer.Session.State.Chapter = Chapters.Act2;
        writer.Session.EnterScene(Scenes.Street, Spawns.StreetFromHall);
        await writer.SaveLoad.SaveAsync("street");

        var reader = TestGameFactory.CreateAct1Game(store: store.Store);
        var cues = new List<HostCue>();
        reader.HostCueRequested += (_, cue) => cues.Add(cue);
        reader.Update(TimeSpan.Zero);
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(AudioCues.MusicHall);
        cues.Clear();

        await reader.SaveLoad.LoadAsync("street");
        reader.Scene.CurrentSceneId.ShouldBe(Scenes.Street);
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(AudioCues.MusicStreet);
        cues.OfType<StopMusicHostCue>().ShouldBeEmpty();

        reader.Update(TimeSpan.Zero);
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(AudioCues.MusicStreet);
        cues.OfType<StopMusicHostCue>().ShouldBeEmpty();
    }

    [Fact]
    public void Update_WhileOverlaysAndDialogueAreActive_DoesNotInterruptChapterMusic()
    {
        var definition = PresentationTestWorld.CreateDefinition(chapterAmbience: PresentationTestWorld.MusicCue);
        var quest = new VovachkaQuest(
            definition,
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        quest.Session.State.Flags.Add(Flags.BagAcquired);
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Update(TimeSpan.Zero);
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(PresentationTestWorld.MusicCue);

        var openOutcome = game.Inventory.Open();
        openOutcome.Accepted.ShouldBeTrue();
        game.Inventory.IsOpen.ShouldBeTrue();
        game.Update(TimeSpan.Zero);
        game.Inventory.Close();
        game.OpenMenu();
        game.Update(TimeSpan.Zero);
        game.CloseMenu();
        game.SaveLoad.Open();
        game.Update(TimeSpan.Zero);
        game.SaveLoad.Close();
        game.Update(TimeSpan.Zero);
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.DialogueChest);
        game.Update(TimeSpan.Zero);
        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.ContinueCommand.Execute(null);

        game.Update(TimeSpan.Zero);
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(PresentationTestWorld.MusicCue);
        cues.OfType<StopMusicHostCue>().ShouldBeEmpty();
    }

    [Fact]
    public void Update_WhileHeroMoves_EmitsWalkingStepCue()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Toolbar.SelectVerb(Verbs.Walk);
        game.Scene.ClickHotspot(Hotspots.HallExitLiving);

        game.Update(TimeSpan.FromMilliseconds(300));

        game.Scene.HeroIsMoving.ShouldBeTrue();
        cues.OfType<SoundHostCue>().ShouldContain(cue =>
            cue.Cue == AudioCues.Step &&
            !cue.Loop);
    }

    [Fact]
    public void Update_WhileHeroIdle_DoesNotEmitWalkingStepCue()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);

        game.Update(TimeSpan.FromSeconds(1));

        cues.OfType<SoundHostCue>().ShouldNotContain(cue => cue.Cue == AudioCues.Step);
    }

    [Fact]
    public void Update_WhileHeroMoves_RefreshesHeroWithoutRebuildingHotspots()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.MoveHeroChest);
        var hotspots = game.Scene.Hotspots;

        game.Update(TimeSpan.FromMilliseconds(100));

        game.Scene.HeroPosition.ShouldNotBe(new ScenePoint(100, 100));
        game.Scene.Hotspots.ShouldBeSameAs(hotspots);
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.HeroPosition.ShouldBe(new ScenePoint(300, 300));
        game.Scene.HeroIsMoving.ShouldBeFalse();
    }

    [Fact]
    public void Update_WhileTimedSequenceAdvances_AppliesEffectsAndShowsMessage()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.TimedChest);
        var hotspots = game.Scene.Hotspots;

        game.Update(TimeSpan.FromMilliseconds(500));
        game.Inventory.Items.ShouldBeEmpty();
        game.Scene.Hotspots.ShouldBeSameAs(hotspots);

        game.Update(TimeSpan.FromSeconds(1));
        game.Inventory.Items.ShouldContain(item => item.Id == PresentationTestWorld.Key);
        game.MessageLog.Entries.ShouldContain(entry => entry.Text == "loc:text.test.key.look");
    }

    [Fact]
    public async Task AttachDetachHandlers_WhenLanguageChanges_SubscribeAndUnsubscribeForScene()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.scene.hall"] = "Hall-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGameWithBag(localization);
        await game.SaveLoad.RefreshAsync();
        game.AttachHandlers();

        translations["text.test.scene.hall"] = "Hall-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.Scene.SceneName.ShouldBe("Hall-2");
        game.DetachHandlers();
        translations["text.test.scene.hall"] = "Hall-3";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Scene.SceneName.ShouldBe("Hall-2");
    }

    [Fact]
    public void PresentationOnlyActions_DoNotMutateEngineState()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Inventory.Open();
        game.Inventory.Close();
        game.OpenMenu();
        game.CloseMenu();
        game.MessageLog.Update(TimeSpan.FromSeconds(1));

        game.Session.State.CurrentScene.ShouldBe(PresentationTestWorld.Hall);
        game.Session.State.Flags.Count.ShouldBe(1);
        game.Session.State.Flags.ShouldContain(Flags.BagAcquired);
        game.Session.State.Inventory.Items.ShouldBeEmpty();
        game.Session.State.HeroState.Position.ShouldBe(new ScenePoint(100, 100));
        game.Session.Clock.UtcNow.ShouldBe(TestGameFactory.FixedNow);
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public async Task Act1HeadlessFlow_WithRealLocalization_DrivesSliceThroughViewModels()
    {
        var provider = new VovachkaLocalizationResourcesProvider(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName);
        var localization = new LocalizationService(provider);
        localization.SetActiveLanguage(LocalizationResourcesAnchor.EnglishLanguageCode);
        var store = new InMemorySaveStore();
        var game = new GameViewModel(
            new VovachkaQuest(
                store.Store,
                TestGameFactory.FixedNow,
                new ManualTimeProvider(TestGameFactory.FixedNow)),
            localization);
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.AttachHandlers();
        game.Scene.SceneName.ShouldBe("Hallway");
        game.Scene.BackgroundKey.ShouldBe(Assets.HallwayBackground);
        game.Scene.HeroPosition.ShouldBe(new ScenePoint(588, 646));
        game.Toolbar.Verbs.Select(verb => verb.Name).ShouldBe(["Walk", "Use", "Look"]);
        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.DialogueId.ShouldBe(Dialogues.GrandfatherLetter);
        game.Dialogue.Text.ShouldBe(localization.GetString(Texts.DocumentGrandfatherLetter.Value));
        TestGameFactory.DismissIntroDialogue(game);
        game.Dialogue.IsActive.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();

        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        game.Update(TimeSpan.FromSeconds(5));
        game.Session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);
        cues.OfType<SoundHostCue>().ShouldContain(cue => cue.Cue == AudioCues.Door);
        game.Scene.ClickHotspot(Hotspots.HallWardrobeInterior);
        game.Session.State.Flags.ShouldContain(Flags.BagAcquired);
        cues.OfType<SoundHostCue>().ShouldContain(cue => cue.Cue == AudioCues.Item);
        game.MessageLog.Entries.ShouldContain(entry => entry.Text == "I took the bag.");
        game.Scene.ClickHotspot(Hotspots.HallWardrobeDoor);
        game.Session.State.Flags.ShouldNotContain(Flags.HallWardrobeOpen);

        game.Scene.ClickHotspot(Hotspots.HallExitBedroom);
        game.Scene.HeroIsMoving.ShouldBeTrue();
        game.InputLocked.ShouldBeTrue();
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.CurrentSceneId.ShouldBe(Scenes.HomeBedroom);
        game.Scene.SceneName.ShouldBe("Bedroom");
        game.Scene.BackgroundKey.ShouldBe(Assets.BedroomBackground);
        cues.OfType<SceneTransitionHostCue>().ShouldContain(cue =>
            cue.From == Scenes.HomeHall && cue.To == Scenes.HomeBedroom);

        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.BedroomHammer);
        game.Update(TimeSpan.FromSeconds(5));
        game.Inventory.Items.ShouldContain(item => item.Id == Items.Hammer);
        game.MessageLog.Entries.ShouldContain(entry => entry.Text == "A hammer. It might come in handy.");

        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.BedroomExitHall);
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.CurrentSceneId.ShouldBe(Scenes.HomeHall);
        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallLetter);
        game.Update(TimeSpan.FromSeconds(5));
        game.Inventory.Items.ShouldContain(item => item.Id == Items.Letter);
        game.MessageLog.Entries.ShouldContain(entry => entry.Text == "I picked up the letter.");

        game.Inventory.Open();
        game.Inventory.LookMode();
        game.Inventory.ActivateItem(Items.Letter);
        game.Inventory.IsOpen.ShouldBeFalse();
        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.DialogueId.ShouldBe(Dialogues.GrandfatherLetter);
        game.Dialogue.Text.ShouldBe(localization.GetString(Texts.DocumentGrandfatherLetter.Value));
        game.Session.IsPaused.ShouldBeTrue();
        game.Dialogue.ContinueLabel.ShouldBe("Close");
        game.Dialogue.ContinueCommand.Execute(null);
        game.Dialogue.IsActive.ShouldBeFalse();
        game.Dialogue.Options.ShouldBeEmpty();
        game.Inventory.IsOpen.ShouldBeTrue();
        game.Inventory.IsLookMode.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
        game.Inventory.Close();
        game.Session.IsPaused.ShouldBeFalse();

        game.Update(TimeSpan.FromMinutes(1));
        await game.SaveLoad.SaveCommand.ExecuteAsync("slot-1");
        game.SaveLoad.Slots.Count.ShouldBe(1);
        var slot = game.SaveLoad.Slots[0];
        slot.Title.ShouldBe("Hallway");
        slot.ChapterName.ShouldBe("Act I: Unpleasant News");
        game.SaveLoad.StatusMessage.ShouldBe("The game was saved.");
        game.Quest.NewGame();
        game.OnSessionReplaced();
        game.Inventory.Items.ShouldBeEmpty();
        game.Scene.CurrentSceneId.ShouldBe(Scenes.HomeHall);
        game.Dialogue.IsActive.ShouldBeTrue();
        TestGameFactory.DismissIntroDialogue(game);

        await game.SaveLoad.LoadCommand.ExecuteAsync("slot-1");

        game.Scene.CurrentSceneId.ShouldBe(Scenes.HomeHall);
        game.Inventory.Items.ShouldContain(item => item.Id == Items.Hammer);
        game.Inventory.Items.ShouldContain(item => item.Id == Items.Letter);
        game.SaveLoad.StatusMessage.ShouldBe("The saved game was loaded.");
    }

    [Fact]
    public void AttachHandlers_OnNewAct1Game_ShowsGrandfatherLetterDialogueImmediately()
    {
        var game = TestGameFactory.CreateAct1Game(dismissIntro: false);

        game.AttachHandlers();

        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.DialogueId.ShouldBe(Dialogues.GrandfatherLetter);
        game.Dialogue.TextKey.ShouldBe(Texts.DocumentGrandfatherLetter);
        game.Dialogue.ContinueLabel.ShouldBe("loc:document.grandfather-letter.close");
        game.Dialogue.IsContinueClose.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
        game.Dialogue.Continue();
        game.Dialogue.IsActive.ShouldBeFalse();
        game.Dialogue.Options.ShouldBeEmpty();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void Constructor_ProjectsLocalizedLabelsAndForwardedCommands()
    {
        var localization = TestGameFactory.CreateLocalization();
        var game = TestGameFactory.CreateCustomGameWithBag(localization);

        game.Localization.ShouldBeSameAs(localization);
        game.MenuTitle.ShouldBe("loc:" + PresentationTexts.MenuTitle.Value);
        game.ResumeLabel.ShouldBe("loc:" + PresentationTexts.MenuResume.Value);
        game.SaveLoadLabel.ShouldBe("loc:" + PresentationTexts.MenuSaveLoad.Value);
        game.InventoryTitleLabel.ShouldBe("loc:" + PresentationTexts.InventoryTitle.Value);
        game.InventoryCloseLabel.ShouldBe("loc:" + PresentationTexts.InventoryClose.Value);
        game.InventoryClearToolLabel.ShouldBe("loc:" + PresentationTexts.InventoryClearTool.Value);
        game.InventorySelectToolLabel.ShouldBe("loc:" + PresentationTexts.InventorySelectTool.Value);
        game.InventoryLookLabel.ShouldBe("loc:" + PresentationTexts.InventoryLook.Value);
        game.ToggleMenuCommand.ShouldBeSameAs(game.Menu.ToggleMenuCommand);
        game.PauseCommand.ShouldBeSameAs(game.Menu.PauseCommand);
        game.ResumeCommand.ShouldBeSameAs(game.Menu.ResumeCommand);
        game.SaveCommand.ShouldBeSameAs(game.SaveLoad.SaveCommand);
        game.LoadCommand.ShouldBeSameAs(game.SaveLoad.LoadCommand);
        game.RequestDeleteSaveCommand.ShouldBeSameAs(game.SaveLoad.RequestDeleteCommand);
        game.RefreshSavesCommand.ShouldBeSameAs(game.SaveLoad.RefreshCommand);

        game.ToggleMenu().Accepted.ShouldBeTrue();
        game.IsMenuOpen.ShouldBeTrue();
        game.ToggleMenu().Accepted.ShouldBeTrue();
        game.IsMenuOpen.ShouldBeFalse();
    }

    [Fact]
    public void Execute_SnapshotChangedEvent_RefreshesProjectionFromSession()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.Session.Pause(PauseReason.Inventory);
        game.IsPaused.ShouldBeFalse();
        game.InputLocked.ShouldBeFalse();

        game.Execute(_ => new InteractionOutcome(
            [new SnapshotChangedEvent()],
            game.Session.Status,
            game.Session.InputLocked,
            null));

        game.IsPaused.ShouldBeTrue();
        game.InputLocked.ShouldBeTrue();
    }

    [Fact]
    public void HostCue_FromStopMusicEvent_RaisesStopMusicCue()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);

        game.Execute(_ => new InteractionOutcome(
            [new StopMusicEvent()],
            game.Session.Status,
            game.Session.InputLocked,
            null));

        cues.OfType<StopMusicHostCue>().ShouldHaveSingleItem();
    }

    [Fact]
    public void HostCue_FromStopSoundEvent_RaisesStopSoundCue()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);

        game.Execute(_ => new InteractionOutcome(
            [new StopSoundEvent()],
            game.Session.Status,
            game.Session.InputLocked,
            null));

        cues.OfType<StopSoundHostCue>().ShouldHaveSingleItem();
    }

    [Fact]
    public void HostCue_FromStopSoundEventWithCue_PropagatesCueToStopSoundCue()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);

        game.Execute(_ => new InteractionOutcome(
            [new StopSoundEvent(AudioCues.Alarm)],
            game.Session.Status,
            game.Session.InputLocked,
            null));

        cues.OfType<StopSoundHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(AudioCues.Alarm);
    }

    [Fact]
    public void Update_WhenNonHeroMoveActorEventArrives_RefreshesActorsWithoutRebuildingHotspots()
    {
        var definition = PresentationTestWorld.CreateDefinition();
        var policeman = new ActorDefinition(
            Actors.Policeman,
            new TextKey("text.test.actor.policeman"),
            ActorScope.Scene,
            PresentationTestWorld.Hall,
            DefaultPosition: new ScenePoint(300, 300));
        var sequenceId = new SequenceId("sequence.test.pursuit-move");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new PursueActorStep(
                    Actors.Policeman,
                    PresentationTestWorld.Hero,
                    10,
                    [new SetFlag(PresentationTestWorld.Secret)])
            ]);
        var rule = new QuestRule(
            new RuleId("rule.test.pursuit-move"),
            RuleMatch.ForHotspot(PresentationTestWorld.TimedChest, PresentationTestWorld.Use),
            Effects: [new StartSequence(sequenceId)],
            Approach: InteractionApproach.Immediate);
        var quest = new VovachkaQuest(
            definition with
            {
                Actors = [.. definition.Actors, policeman],
                Rules = [rule],
                Sequences = [.. definition.Sequences, sequence]
            },
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.TimedChest);
        var hotspots = game.Scene.Hotspots;
        var sprites = game.Scene.Sprites;

        game.Update(TimeSpan.FromMilliseconds(16));

        game.Scene.Hotspots.ShouldBeSameAs(hotspots);
        game.Scene.Sprites.ShouldBeSameAs(sprites);
        var actor = game.Scene.Actors.ShouldHaveSingleItem();
        actor.Id.ShouldBe(Actors.Policeman);
        actor.IsMoving.ShouldBeTrue();
    }

    [Fact]
    public void Update_WhenSceneSpriteMovedEventArrives_RefreshesSpritesWithoutRebuildingHotspots()
    {
        var definition = PresentationTestWorld.CreateDefinition();
        var hall = definition.FindScene(PresentationTestWorld.Hall)!;
        const string spriteKey = "sprite.test.moving";
        var hallWithSprite = hall with
        {
            Sprites = [new SceneSpriteDefinition(spriteKey, new ScenePoint(0, 10), 100, 50)]
        };
        var sequenceId = new SequenceId("sequence.test.sprite-move");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Scene,
            [
                new MoveSceneSpriteStep(
                    spriteKey,
                    new ScenePoint(0, 10),
                    new ScenePoint(100, 10),
                    TimeSpan.FromSeconds(1))
            ]);
        var rule = new QuestRule(
            new RuleId("rule.test.sprite-move"),
            RuleMatch.ForHotspot(PresentationTestWorld.TimedChest, PresentationTestWorld.Use),
            Effects: [new StartSequence(sequenceId)],
            Priority: 100,
            Approach: InteractionApproach.Immediate);
        var quest = new VovachkaQuest(
            definition with
            {
                Scenes = definition.Scenes
                    .Select(scene => scene.Id == hall.Id ? hallWithSprite : scene)
                    .ToList(),
                Rules = [.. definition.Rules, rule],
                Sequences = [.. definition.Sequences, sequence]
            },
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.TimedChest);
        var hotspots = game.Scene.Hotspots;
        var labels = game.Scene.Labels;
        var sprites = game.Scene.Sprites;

        game.Update(TimeSpan.FromMilliseconds(500));

        game.Scene.Hotspots.ShouldBeSameAs(hotspots);
        game.Scene.Labels.ShouldBeSameAs(labels);
        game.Scene.Sprites.ShouldNotBeSameAs(sprites);
        game.Scene.Sprites.ShouldHaveSingleItem()
            .Position.ShouldBe(new SceneCoordinate(50, 10));
    }

    [Fact]
    public void Update_WhenSceneSpriteMovedEventArrives_PreservesUnchangedAnimatedSpriteMetadata()
    {
        var definition = PresentationTestWorld.CreateDefinition();
        var hall = definition.FindScene(PresentationTestWorld.Hall)!;
        const string animatedKey = "sprite.test.animated";
        const string movingKey = "sprite.test.moving";
        string?[] animatedFrames = [null, "sprite.test.animated.frame"];
        var animatedDuration = TimeSpan.FromMilliseconds(250);
        var hallWithSprites = hall with
        {
            Sprites =
            [
                new SceneSpriteDefinition(
                    animatedKey,
                    new ScenePoint(10, 20),
                    88,
                    76,
                    FrameKeys: animatedFrames,
                    FrameDuration: animatedDuration),
                new SceneSpriteDefinition(movingKey, new ScenePoint(0, 10), 100, 50)
            ]
        };
        var sequenceId = new SequenceId("sequence.test.sprite-move.multi");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Scene,
            [
                new MoveSceneSpriteStep(
                    movingKey,
                    new ScenePoint(0, 10),
                    new ScenePoint(100, 10),
                    TimeSpan.FromSeconds(1))
            ]);
        var rule = new QuestRule(
            new RuleId("rule.test.sprite-move.multi"),
            RuleMatch.ForHotspot(PresentationTestWorld.TimedChest, PresentationTestWorld.Use),
            Effects: [new StartSequence(sequenceId)],
            Priority: 100,
            Approach: InteractionApproach.Immediate);
        var quest = new VovachkaQuest(
            definition with
            {
                Scenes = definition.Scenes
                    .Select(scene => scene.Id == hall.Id ? hallWithSprites : scene)
                    .ToList(),
                Rules = [.. definition.Rules, rule],
                Sequences = [.. definition.Sequences, sequence]
            },
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.TimedChest);

        game.Update(TimeSpan.FromMilliseconds(500));

        var sprites = game.Scene.Sprites;
        sprites.Count.ShouldBe(2);
        var animated = sprites.Single(sprite => sprite.AssetKey == animatedKey);
        animated.FrameKeys.ShouldBeSameAs(animatedFrames);
        animated.FrameDuration.ShouldBe(animatedDuration);
        sprites.Single(sprite => sprite.AssetKey == movingKey)
            .Position.ShouldBe(new SceneCoordinate(50, 10));
    }

    [Fact]
    public void Execute_WhenNonHeroMoveActorEventArrives_RefreshesActorProjection()
    {
        var game = CreateGameWithPolicemanInHall();
        var policeman = game.Session.State.Actors[Actors.Policeman];
        policeman.Facing = Facing.Right;
        policeman.MovementTarget = new ScenePoint(500, 300);

        game.Execute(_ => new InteractionOutcome(
            [new MoveActorEvent(Actors.Policeman, new ScenePoint(500, 300))],
            game.Session.Status,
            game.Session.InputLocked,
            null));

        var actor = game.Scene.Actors.ShouldHaveSingleItem();
        actor.Id.ShouldBe(Actors.Policeman);
        actor.AnimationKey.ShouldBe("actor.policeman.walk.right");
        actor.IsMoving.ShouldBeTrue();
    }

    [Fact]
    public void Execute_WhenNonHeroPlaceActorEventArrives_RefreshesActorProjection()
    {
        var game = CreateGameWithPolicemanInHall();
        game.Session.State.Actors[Actors.Policeman].Position = new ScenePoint(450, 450);

        game.Execute(_ => new InteractionOutcome(
            [new PlaceActorEvent(Actors.Policeman, PresentationTestWorld.Hall, new ScenePoint(450, 450))],
            game.Session.Status,
            game.Session.InputLocked,
            null));

        var actor = game.Scene.Actors.ShouldHaveSingleItem();
        actor.Position.ShouldBe(new SceneCoordinate(450, 450));
    }

    [Fact]
    public void Execute_WhenNonHeroSetActorVisibleEventArrives_RefreshesActorProjection()
    {
        var game = CreateGameWithPolicemanInHall();
        game.Session.State.Actors[Actors.Policeman].Visible = false;

        game.Execute(_ => new InteractionOutcome(
            [new SetActorVisibleEvent(Actors.Policeman, false)],
            game.Session.Status,
            game.Session.InputLocked,
            null));

        game.Scene.Actors.ShouldBeEmpty();
    }

    [Fact]
    public void Execute_WhenNonHeroActorArrivedEventArrives_RefreshesActorProjection()
    {
        var game = CreateGameWithPolicemanInHall();
        var policeman = game.Session.State.Actors[Actors.Policeman];
        policeman.Position = new ScenePoint(500, 300);
        policeman.MovementTarget = null;

        game.Execute(_ => new InteractionOutcome(
            [new ActorArrivedEvent(Actors.Policeman, new ScenePoint(500, 300))],
            game.Session.Status,
            game.Session.InputLocked,
            null));

        var actor = game.Scene.Actors.ShouldHaveSingleItem();
        actor.Position.ShouldBe(new SceneCoordinate(500, 300));
        actor.AnimationKey.ShouldBe("actor.policeman.walk");
        actor.IsMoving.ShouldBeFalse();
    }

    private static GameViewModel CreateGameWithPolicemanInHall()
    {
        var definition = PresentationTestWorld.CreateDefinition();
        var policeman = new ActorDefinition(
            Actors.Policeman,
            new TextKey("text.test.actor.policeman"),
            ActorScope.Scene,
            PresentationTestWorld.Hall,
            DefaultPosition: new ScenePoint(300, 300));
        var quest = new VovachkaQuest(
            definition with { Actors = [.. definition.Actors, policeman] },
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        return new GameViewModel(quest, TestGameFactory.CreateLocalization());
    }

    [Fact]
    public void AttachHandlers_WhenCalledTwice_DetachesEveryLanguageSubscriptionOnce()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [PresentationTexts.MenuTitle.Value] = "Menu-1",
            [PresentationTexts.ToolbarInventory.Value] = "Inventory-1",
            [PresentationTexts.SaveLoadTitle.Value] = "SaveLoad-1",
            [PresentationTexts.DialogueContinue.Value] = "Continue-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGameWithBag(localization);

        game.AttachHandlers();
        game.AttachHandlers();
        game.DetachHandlers();
        translations[PresentationTexts.MenuTitle.Value] = "Menu-2";
        translations[PresentationTexts.ToolbarInventory.Value] = "Inventory-2";
        translations[PresentationTexts.SaveLoadTitle.Value] = "SaveLoad-2";
        translations[PresentationTexts.DialogueContinue.Value] = "Continue-2";
        localization.ClearReceivedCalls();
        TestGameFactory.RaiseLanguageChanged(localization);

        localization.DidNotReceive().GetString(Arg.Any<string>());
        game.MenuTitle.ShouldBe("Menu-1");
        game.Toolbar.InventoryLabel.ShouldBe("Inventory-1");
        game.SaveLoad.Title.ShouldBe("SaveLoad-1");
        game.Dialogue.ContinueLabel.ShouldBe("Continue-1");
    }

    [Fact]
    public void SettingsLabel_ProjectsLocalizedLabelAndRefreshesOnLanguageChange()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [PresentationTexts.MenuSettings.Value] = "Settings-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGameWithBag(localization);

        game.SettingsLabel.ShouldBe("Settings-1");

        game.AttachHandlers();
        translations[PresentationTexts.MenuSettings.Value] = "Settings-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.SettingsLabel.ShouldBe("Settings-2");
        game.DetachHandlers();
    }

    [Fact]
    public void OpenSettingsAndCloseSettings_DelegateToSharedSettingsOverlay()
    {
        var game = TestGameFactory.CreateCustomGameWithBag();
        game.OpenMenu();

        game.OpenSettings();

        game.IsSettingsOpen.ShouldBeTrue();
        game.IsMenuOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();

        game.CloseSettings();

        game.IsSettingsOpen.ShouldBeFalse();
        game.IsMenuOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
    }

    private sealed class TestGameViewModelChildFactory : IGameViewModelChildFactory
    {
        internal IGameSessionHost? Host { get; private set; }

        internal ILocalizationService? Localization { get; private set; }

        internal ToolbarViewModel? CreatedToolbar { get; private set; }

        internal SceneViewModel? CreatedScene { get; private set; }

        internal InventoryViewModel? CreatedInventory { get; private set; }

        internal MessageLogViewModel? CreatedMessageLog { get; private set; }

        internal DialogueViewModel? CreatedDialogue { get; private set; }

        internal SaveLoadViewModel? CreatedSaveLoad { get; private set; }

        internal MenuViewModel? CreatedMenu { get; private set; }

        internal SettingsViewModel? CreatedSettings { get; private set; }

        internal GameOverViewModel? CreatedGameOver { get; private set; }

        public ToolbarViewModel CreateToolbar(IGameSessionHost host, ILocalizationService localization)
        {
            CaptureHost(host, localization);
            CreatedToolbar = new ToolbarViewModel(host, localization);
            return CreatedToolbar;
        }

        public SceneViewModel CreateScene(IGameSessionHost host, ILocalizationService localization)
        {
            CaptureHost(host, localization);
            CreatedScene = new SceneViewModel(host, localization);
            return CreatedScene;
        }

        public InventoryViewModel CreateInventory(IGameSessionHost host, ILocalizationService localization)
        {
            CaptureHost(host, localization);
            CreatedInventory = new InventoryViewModel(host, localization);
            return CreatedInventory;
        }

        public MessageLogViewModel CreateMessageLog(ILocalizationService localization)
        {
            CreatedMessageLog = new MessageLogViewModel(localization);
            return CreatedMessageLog;
        }

        public DialogueViewModel CreateDialogue(IGameSessionHost host, ILocalizationService localization)
        {
            CaptureHost(host, localization);
            CreatedDialogue = new DialogueViewModel(host, localization);
            return CreatedDialogue;
        }

        public SaveLoadViewModel CreateSaveLoad(IGameSessionHost host, ILocalizationService localization)
        {
            CaptureHost(host, localization);
            CreatedSaveLoad = new SaveLoadViewModel(host, localization);
            return CreatedSaveLoad;
        }

        public MenuViewModel CreateMenu(IGameSessionHost host)
        {
            Host ??= host;
            CreatedMenu = new MenuViewModel(host);
            return CreatedMenu;
        }

        public SettingsViewModel CreateSettings(IGameSessionHost host, ILocalizationService localization)
        {
            CaptureHost(host, localization);
            CreatedSettings = new SettingsViewModel(
                localization,
                host.OnSettingsStateChanged,
                () => host.CanOpenSettings);
            return CreatedSettings;
        }

        public GameOverViewModel CreateGameOver(IGameSessionHost host, ILocalizationService localization)
        {
            CaptureHost(host, localization);
            CreatedGameOver = new GameOverViewModel(host, localization);
            return CreatedGameOver;
        }

        private void CaptureHost(IGameSessionHost host, ILocalizationService localization)
        {
            Host ??= host;
            Localization ??= localization;
        }
    }
}
