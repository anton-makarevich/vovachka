using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class DialogueViewModelTests
{
    [Fact]
    public void StartDialogue_WhenRuleRuns_PausesDialogueAndShowsLocalizedLine()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);

        game.Scene.ClickHotspot(PresentationTestWorld.DialogueChest);

        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.DialogueId.ShouldBe(PresentationTestWorld.LetterDialogue);
        game.Dialogue.Text.ShouldBe("loc:text.test.dialogue.line");
        game.Dialogue.Speaker.ShouldBe("loc:text.test.speaker");
        game.Dialogue.HasText.ShouldBeTrue();
        game.Dialogue.HasChoices.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeTrue();
        game.Dialogue.ContinueCommand.CanExecute(null).ShouldBeTrue();
        game.Dialogue.ChooseOptionCommand.CanExecute("close").ShouldBeFalse();
    }

    [Fact]
    public void ProcessEvent_WhenLineDeclaresCloseOnContinue_ShowsCloseIntent()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Dialogue.ProcessEvent(new StartDialogueEvent(PresentationTestWorld.LetterDialogue));

        game.Dialogue.ProcessEvent(new ShowMessageEvent(
            PresentationTestWorld.TextDialogueLine,
            ContinueText: PresentationTestWorld.TextDialogueClose,
            CloseOnContinue: true));

        game.Dialogue.IsContinueClose.ShouldBeTrue();
        game.Dialogue.ContinueLabel.ShouldBe("loc:text.test.dialogue.close");
    }

    [Fact]
    public void ProcessEvent_WhenLineHasCustomContinueTextWithoutCloseIntent_IsNotClose()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Dialogue.ProcessEvent(new StartDialogueEvent(PresentationTestWorld.LetterDialogue));

        game.Dialogue.ProcessEvent(new ShowMessageEvent(
            PresentationTestWorld.TextDialogueLine,
            ContinueText: PresentationTestWorld.TextDialogueClose));

        game.Dialogue.IsContinueClose.ShouldBeFalse();
        game.Dialogue.ContinueLabel.ShouldBe("loc:text.test.dialogue.close");
    }

    [Fact]
    public void Continue_WhenAwaitingLine_ShowsLocalizedChoices()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.StartLetterDialogue();

        game.Dialogue.ContinueCommand.Execute(null);

        game.Dialogue.Text.ShouldBeNull();
        game.Dialogue.Speaker.ShouldBeNull();
        game.Dialogue.Options.ShouldHaveSingleItem().Id.ShouldBe("close");
        game.Dialogue.Options.Single().Text.ShouldBe("loc:text.test.dialogue.close");
        game.Dialogue.HasChoices.ShouldBeTrue();
        game.Dialogue.ContinueCommand.CanExecute(null).ShouldBeFalse();
        game.Dialogue.ChooseOptionCommand.CanExecute("close").ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();
    }

    [Fact]
    public void ProcessEvent_ShowChoicesWithPrompt_ShowsQuestionAboveChoices()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Dialogue.ProcessEvent(new StartDialogueEvent(PresentationTestWorld.LetterDialogue));

        game.Dialogue.ProcessEvent(new ShowChoicesEvent(
            [new ChoiceOption("close", PresentationTestWorld.TextDialogueClose)],
            PresentationTestWorld.TextDialogueLine,
            PresentationTestWorld.TextSpeaker));

        game.Dialogue.Text.ShouldBe("loc:text.test.dialogue.line");
        game.Dialogue.Speaker.ShouldBe("loc:text.test.speaker");
        game.Dialogue.HasText.ShouldBeTrue();
        game.Dialogue.HasChoices.ShouldBeTrue();
        game.Dialogue.Options.ShouldHaveSingleItem().Text.ShouldBe("loc:text.test.dialogue.close");
    }

    [Fact]
    public void ProcessEvent_FeedOnlyMessageWhileDialogueActive_AppearsInMessageLogWithoutReplacingPrompt()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.StartLetterDialogue();
        var text = game.Dialogue.Text;

        game.Execute(_ => new InteractionOutcome(
            [
                new ShowMessageEvent(
                    PresentationTestWorld.TextLeverLook,
                    PresentationTestWorld.TextSpeaker,
                    FeedOnly: true)
            ],
            game.Session.Status,
            game.Session.InputLocked,
            null));

        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.Text.ShouldBe(text);
        var entry = game.MessageLog.Entries.ShouldHaveSingleItem();
        entry.Text.ShouldBe("loc:text.test.lever.look");
        entry.Speaker.ShouldBe("loc:text.test.speaker");
    }

    [Fact]
    public void ChooseOption_WhenOptionValid_EndsDialogueAndResumesSession()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.StartLetterDialogue();
        game.Dialogue.Continue();

        var outcome = game.Dialogue.ChooseOption("close");

        outcome.Accepted.ShouldBeTrue();
        game.Dialogue.IsActive.ShouldBeFalse();
        game.Dialogue.DialogueId.ShouldBeNull();
        game.Dialogue.Options.ShouldBeEmpty();
        game.Dialogue.Text.ShouldBeNull();
        game.Session.IsPaused.ShouldBeFalse();
        game.InputLocked.ShouldBeFalse();
        game.Dialogue.ContinueCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void ChooseOption_WhenSecretFlagSet_ShowsConditionalChoiceAndAppliesEffects()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.RevealChest);
        game.StartLetterDialogue();
        game.Dialogue.Continue();

        game.Dialogue.Options.Count.ShouldBe(2);
        game.Dialogue.Options.ShouldContain(option => option.Id == "secret");
        game.Dialogue.Options.Single(option => option.Id == "secret").Text
            .ShouldBe("loc:text.test.dialogue.secret");
        game.Dialogue.ChooseOption("secret");

        game.Dialogue.IsActive.ShouldBeFalse();
        game.Session.State.Flags.ShouldContain(PresentationTestWorld.Chosen);
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void EndGameEvent_WhenDialogueActive_EndsDialogueAndResumesDialoguePause()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.StartLetterDialogue();

        game.Dialogue.ProcessEvent(new EndGameEvent(PresentationTestWorld.EndingWin));

        game.Dialogue.IsActive.ShouldBeFalse();
        game.Dialogue.DialogueId.ShouldBeNull();
        game.Dialogue.Options.ShouldBeEmpty();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void ContinueAndChooseOption_WhenNoDialogue_ReturnRejectedOutcome()
    {
        var game = TestGameFactory.CreateCustomGame();

        var continued = game.Dialogue.Continue();
        var chosen = game.Dialogue.ChooseOption("close");

        continued.Accepted.ShouldBeFalse();
        chosen.Accepted.ShouldBeFalse();
        game.Session.State.ActiveDialogue.ShouldBeNull();
    }

    [Fact]
    public void LanguageChanged_WhenAttached_ReResolvesLineSpeakerAndOptions()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.dialogue.line"] = "Line-1",
            ["text.test.speaker"] = "Speaker-1",
            ["text.test.dialogue.close"] = "Close-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGame(localization);
        game.StartLetterDialogue();
        game.Dialogue.AttachHandlers();

        translations["text.test.dialogue.line"] = "Line-2";
        translations["text.test.speaker"] = "Speaker-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.Dialogue.Text.ShouldBe("Line-2");
        game.Dialogue.Speaker.ShouldBe("Speaker-2");
        game.Dialogue.Continue();
        translations["text.test.dialogue.close"] = "Close-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Dialogue.Options.Single().Text.ShouldBe("Close-2");
        game.Dialogue.DetachHandlers();
        translations["text.test.dialogue.close"] = "Close-3";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Dialogue.Options.Single().Text.ShouldBe("Close-2");
    }

    [Fact]
    public void StartDialogue_WhenLineShown_DoesNotDuplicateLineIntoMessageLog()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.StartLetterDialogue();

        game.Dialogue.Text.ShouldBe("loc:text.test.dialogue.line");
        game.MessageLog.Entries.ShouldBeEmpty();
        game.MessageLog.HasEntries.ShouldBeFalse();
        game.Dialogue.Continue();
        game.Dialogue.ChooseOption("close");
        game.MessageLog.Entries.ShouldBeEmpty();
        game.MessageLog.HasEntries.ShouldBeFalse();
    }

    [Fact]
    public void ChooseOption_WhenRestartChapterClearsDialogue_ReleasesDialoguePauseAndPreservesOtherPauses()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.DialogueRestartChest);
        game.Dialogue.Continue();
        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.Options.ShouldHaveSingleItem().Id.ShouldBe("restart");
        game.Session.Pause(PauseReason.Cutscene);

        var outcome = game.Dialogue.ChooseOption("restart");

        outcome.Accepted.ShouldBeTrue();
        game.Session.State.ActiveDialogue.ShouldBeNull();
        game.Dialogue.IsActive.ShouldBeFalse();
        game.Dialogue.DialogueId.ShouldBeNull();
        game.Dialogue.Options.ShouldBeEmpty();
        game.Dialogue.Text.ShouldBeNull();
        game.Session.IsPaused.ShouldBeTrue();
        game.Session.Resume(PauseReason.Cutscene).Accepted.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeFalse();
        game.Update(TimeSpan.Zero);
        game.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void ChooseOption_WhenEndingEmitsMessages_RetainsEndingTextInMessageLog()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.DialogueEndingChest);
        game.Dialogue.Continue();

        var outcome = game.Dialogue.ChooseOption("finish");

        outcome.Accepted.ShouldBeTrue();
        game.Status.ShouldBe(QuestStatus.Ended);
        game.Dialogue.IsActive.ShouldBeFalse();
        game.MessageLog.Entries.Select(entry => entry.Text).ShouldBe(["loc:text.test.ending"]);
        game.MessageLog.Entries[0].Text.ShouldBe("loc:text.test.ending");
    }

    [Fact]
    public void ChooseOption_WhenRestartChapterClearsDialogue_NotifiesSiblingCommandsWithFinalState()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.DialogueRestartChest);
        game.Dialogue.Continue();
        var observations = new List<(bool IsActive, bool CanOpenInventory, bool CanOpenMenu)>();
        game.Inventory.OpenCommand.CanExecuteChanged += (_, _) =>
            observations.Add((
                game.Dialogue.IsActive,
                game.Inventory.OpenCommand.CanExecute(null),
                game.OpenMenuCommand.CanExecute(null)));

        var outcome = game.Dialogue.ChooseOption("restart");

        outcome.Accepted.ShouldBeTrue();
        game.Dialogue.IsActive.ShouldBeFalse();
        game.Inventory.OpenCommand.CanExecute(null).ShouldBeFalse();
        game.OpenMenuCommand.CanExecute(null).ShouldBeTrue();
        observations.ShouldContain(observation =>
            !observation.IsActive && !observation.CanOpenInventory && observation.CanOpenMenu);
    }

    [Fact]
    public void SyncFromSession_WhenChoiceNodeHasNoAvailableOptions_DoesNotPauseOrOfferContinue()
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
        var quest = new VovachkaQuest(
            definition,
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        quest.Session.State.ActiveDialogue = new ActiveDialogueState
        {
            Dialogue = PresentationTestWorld.LetterDialogue,
            NodeId = "choices"
        };

        game.Dialogue.SyncFromSession();

        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.Options.ShouldBeEmpty();
        game.Dialogue.ContinueCommand.CanExecute(null).ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void AttachHandlers_WhenLanguageChangedWhileDetached_RefreshesLineSpeakerAndOptions()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.dialogue.line"] = "Line-1",
            ["text.test.speaker"] = "Speaker-1",
            ["text.test.dialogue.close"] = "Close-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGame(localization);
        game.StartLetterDialogue();
        translations["text.test.dialogue.line"] = "Line-2";
        translations["text.test.speaker"] = "Speaker-2";
        translations["text.test.dialogue.close"] = "Close-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Dialogue.Text.ShouldBe("Line-1");

        game.Dialogue.AttachHandlers();

        game.Dialogue.Text.ShouldBe("Line-2");
        game.Dialogue.Speaker.ShouldBe("Speaker-2");
        game.Dialogue.Continue();
        game.Dialogue.Options.Single().Text.ShouldBe("Close-2");
        game.Dialogue.DetachHandlers();
        translations["text.test.dialogue.close"] = "Close-3";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Dialogue.Options.Single().Text.ShouldBe("Close-2");
        game.Dialogue.AttachHandlers();
        game.Dialogue.Options.Single().Text.ShouldBe("Close-3");
    }

    [Fact]
    public void AttachHandlers_WhenCalledTwice_DetachesLanguageSubscriptionOnce()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.dialogue.line"] = "Line-1",
            ["text.test.dialogue.close"] = "Close-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGame(localization);
        game.StartLetterDialogue();
        game.Dialogue.AttachHandlers();
        translations["text.test.dialogue.line"] = "Line-2";
        translations["text.test.dialogue.close"] = "Close-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Dialogue.Text.ShouldBe("Line-2");

        game.Dialogue.AttachHandlers();
        game.Dialogue.DetachHandlers();
        translations["text.test.dialogue.line"] = "Line-3";
        translations["text.test.dialogue.close"] = "Close-3";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.Dialogue.Text.ShouldBe("Line-2");
    }

    [Fact]
    public void ChooseOptionCommand_Execute_EndsDialogueAndProjectsDialogueKey()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.StartLetterDialogue();
        game.Dialogue.DialogueKey.ShouldBe(PresentationTestWorld.LetterDialogue.Value);
        game.Dialogue.Continue();

        game.Dialogue.ChooseOptionCommand.Execute("close");

        game.Dialogue.IsActive.ShouldBeFalse();
        game.Dialogue.DialogueKey.ShouldBeNull();
        game.Session.IsPaused.ShouldBeFalse();
    }

    [Fact]
    public void ProcessEvent_DialogueEndedWhenInactive_DoesNotPauseOrThrow()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.Dialogue.ProcessEvent(new DialogueEndedEvent(PresentationTestWorld.LetterDialogue));

        game.Dialogue.IsActive.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
        game.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void SyncFromSession_WhenActiveNodeIsMissing_ShowsNoTextOrChoicesOrPause()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Session.State.ActiveDialogue = new ActiveDialogueState
        {
            Dialogue = PresentationTestWorld.LetterDialogue,
            NodeId = "missing"
        };

        game.Dialogue.SyncFromSession();

        game.Dialogue.IsActive.ShouldBeTrue();
        game.Dialogue.DialogueId.ShouldBe(PresentationTestWorld.LetterDialogue);
        game.Dialogue.HasText.ShouldBeFalse();
        game.Dialogue.HasChoices.ShouldBeFalse();
        game.Dialogue.ContinueCommand.CanExecute(null).ShouldBeFalse();
        game.Dialogue.ChooseOptionCommand.CanExecute("close").ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }
}
