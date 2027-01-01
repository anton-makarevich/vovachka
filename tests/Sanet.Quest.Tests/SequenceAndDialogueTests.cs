using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class SequenceAndDialogueTests
{
    [Fact]
    public void Sequence_Intro_AdvancesDeterministicallyWithFakeClock()
    {
        var session = ToyWorld.CreateSession();
        var started = session.Interact(new InteractionRequest(ToyWorld.Use, null, new InteractionTarget.Hotspot(ToyWorld.MusicBox)));

        started.Accepted.ShouldBeTrue();
        started.PendingSequence.ShouldBe(ToyWorld.IntroSequence);
        session.State.ActiveSequences.ShouldContainKey(ToyWorld.IntroSequence);
        started.InputLocked.ShouldBeTrue();

        var immediateEvents = session.Update(TimeSpan.Zero);
        immediateEvents.Count.ShouldBe(2);
        immediateEvents[0].ShouldBeOfType<ShowMessageEvent>().Text.ShouldBe(ToyWorld.TextSeqHello);
        immediateEvents[1].ShouldBeOfType<PlaySoundEvent>().Cue.ShouldBe(ToyWorld.SoundChime);
        session.State.ActiveSequences[ToyWorld.IntroSequence].StepIndex.ShouldBe(2);

        var midWaitEvents = session.Update(TimeSpan.FromSeconds(1));
        midWaitEvents.ShouldBeEmpty();
        session.State.ActiveSequences[ToyWorld.IntroSequence].StepElapsed.ShouldBe(TimeSpan.FromSeconds(1));

        var completionEvents = session.Update(TimeSpan.FromSeconds(1));
        completionEvents.OfType<PlayMusicEvent>().Select(item => item.Cue).ShouldBe([ToyWorld.MusicTheme]);
        completionEvents.OfType<PlayAnimationEvent>().ShouldContain(item => item.Cue == ToyWorld.AnimationWave && item.Actor == ToyWorld.Hero);
        session.State.Flags.ShouldContain(ToyWorld.SequenceDone);
        session.State.Score.ShouldBe(5);
        session.State.ActiveSequences.ShouldBeEmpty();
        session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void Sequence_SceneScope_IsCancelledOnSceneChangeWhileGlobalSurvives()
    {
        var changeSequenceId = new SequenceId("sequence.test.change");
        var changeSequence = new SequenceDefinition(
            changeSequenceId,
            SequenceScope.Global,
            [new ChangeSceneStep(ToyWorld.Yard, ToyWorld.YardGate), new WaitStep(TimeSpan.FromSeconds(1))]);
        var session = CreateSessionWithEffects(
            [changeSequence],
            new StartSequence(ToyWorld.IntroSequence),
            new StartSequence(changeSequenceId));
        StartEffects(session);

        var events = session.Update(TimeSpan.Zero);

        events.OfType<SceneChangedEvent>().ShouldContain(item => item.To == ToyWorld.Yard);
        session.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        session.State.ActiveSequences.ShouldNotContainKey(ToyWorld.IntroSequence);
        session.State.ActiveSequences.ShouldContainKey(changeSequenceId);
        session.State.ActiveSequences[changeSequenceId].StepIndex.ShouldBe(1);
    }

    [Fact]
    public void Sequence_ChapterScope_SurvivesSceneChange()
    {
        var sequenceId = new SequenceId("sequence.test.chapter_scope");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Chapter,
            [new WaitStep(TimeSpan.FromSeconds(1)), new ApplyEffectsStep([new SetFlag(ToyWorld.Secret)])]);
        var session = CreateSessionWithEffects(
            [sequence],
            new StartSequence(sequenceId),
            new ChangeScene(ToyWorld.Yard, ToyWorld.YardGate));
        StartEffects(session);
        session.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        session.State.ActiveSequences.ShouldContainKey(sequenceId);

        var events = session.Update(TimeSpan.FromSeconds(1));

        events.ShouldBeEmpty();
        session.State.Flags.ShouldContain(ToyWorld.Secret);
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Interact_WhileSequenceActive_IsRejected()
    {
        var session = ToyWorld.CreateSession();
        session.Interact(new InteractionRequest(ToyWorld.Use, null, new InteractionTarget.Hotspot(ToyWorld.MusicBox)));

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Chest),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("input locked");
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeFalse();
    }

    [Fact]
    public void Sequence_GlobalSurvivesSceneChangeAndPlacesActorInNewScene()
    {
        var session = ToyWorld.CreateSessionWithEffects(
            [new StartSequence(ToyWorld.GlobalTravelSequence), new ChangeScene(ToyWorld.Yard, ToyWorld.YardGate)]);
        session.State.Inventory.Add(ToyWorld.Letter);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));
        session.Update(TimeSpan.FromSeconds(1));
        session.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        session.State.ActiveSequences.ShouldContainKey(ToyWorld.GlobalTravelSequence);
        session.State.ActiveSequences[ToyWorld.GlobalTravelSequence].WaitingForDialogue.ShouldBeFalse();
        var firstMoveEvents = session.Update(TimeSpan.FromSeconds(0.5));
        firstMoveEvents.OfType<ActorArrivedEvent>().ShouldBeEmpty();

        var arrivalEvents = session.Update(TimeSpan.FromSeconds(0.5));

        arrivalEvents.OfType<ActorArrivedEvent>().ShouldContain(item => item.Actor == ToyWorld.Guide);
        arrivalEvents.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextGuideArrived);
        session.State.Actors[ToyWorld.Guide].Scene.ShouldBe(ToyWorld.Yard);
        session.State.Actors[ToyWorld.Guide].Position.ShouldBe(new ScenePoint(500, 300));
        session.State.Actors[ToyWorld.Guide].Visible.ShouldBeTrue();
        session.State.Flags.ShouldContain(ToyWorld.GuideMoved);
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_RunDialogueStep_WaitsUntilDialogueEnds()
    {
        var dialogueSequenceId = new SequenceId("sequence.test.dialogue");
        var dialogueSequence = new SequenceDefinition(
            dialogueSequenceId,
            SequenceScope.Global,
            [new RunDialogueStep(ToyWorld.GateDialogue), new ShowMessageStep(ToyWorld.TextWorldDefault)]);
        var session = CreateSessionWithEffects([dialogueSequence], new StartSequence(dialogueSequenceId));
        StartEffects(session);

        var events = session.Update(TimeSpan.Zero);

        events.OfType<StartDialogueEvent>().ShouldContain(item => item.Dialogue == ToyWorld.GateDialogue);
        events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextGuestHello]);
        session.State.ActiveSequences[dialogueSequenceId].WaitingForDialogue.ShouldBeTrue();
        var stillWaiting = session.Update(TimeSpan.Zero);
        stillWaiting.ShouldBeEmpty();

        session.ContinueDialogue();
        var afterDialogueEvents = session.Update(TimeSpan.Zero);

        afterDialogueEvents.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextWorldDefault]);
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_ChapterAndEndingSteps_ExecuteInOrder()
    {
        var chapterSequenceId = new SequenceId("sequence.test.chapter");
        var chapterSequence = new SequenceDefinition(
            chapterSequenceId,
            SequenceScope.Global,
            [new StartChapterStep(ToyWorld.ChapterTwo), new EndChapterStep(), new EndGameStep(ToyWorld.SuccessEnding)]);
        var session = CreateSessionWithEffects([chapterSequence], new StartSequence(chapterSequenceId));
        StartEffects(session);

        var events = session.Update(TimeSpan.Zero);

        events.OfType<SceneChangedEvent>().ShouldContain(item => item.To == ToyWorld.Yard);
        events.OfType<EndGameEvent>().ShouldContain(item => item.Ending == ToyWorld.SuccessEnding);
        session.State.Chapter.ShouldBe(ToyWorld.ChapterTwo);
        session.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        session.State.Flags.ShouldContain(ToyWorld.ChapterTwoStarted);
        session.Status.ShouldBe(QuestStatus.Ended);
        session.State.Ending.ShouldBe(ToyWorld.SuccessEnding);
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_NavigateSceneStep_UsesDeclaredConnection()
    {
        var navigateSequenceId = new SequenceId("sequence.test.navigate");
        var navigateSequence = new SequenceDefinition(
            navigateSequenceId,
            SequenceScope.Global,
            [new NavigateSceneStep(ToyWorld.HallToYard)]);
        var session = CreateSessionWithEffects([navigateSequence], new StartSequence(navigateSequenceId));
        StartEffects(session);

        var events = session.Update(TimeSpan.Zero);

        events.OfType<SceneChangedEvent>().ShouldContain(item => item.To == ToyWorld.Yard);
        session.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        session.State.Chapter.ShouldBe(ToyWorld.ChapterTwo);
    }

    [Fact]
    public void Sequence_MidSequenceSaveAndRestore_ResumesFromIdStepAndScope()
    {
        var firstClock = new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero));
        var session = new QuestSession(ToyWorld.Create(), firstClock);
        session.Interact(new InteractionRequest(ToyWorld.Use, null, new InteractionTarget.Hotspot(ToyWorld.MusicBox)));
        session.Update(TimeSpan.Zero);
        session.Update(TimeSpan.FromSeconds(1));
        var save = session.CreateSave();

        var restored = new QuestSession(ToyWorld.Create(), new QuestClock());
        restored.Restore(save);
        var savedSequence = restored.State.ActiveSequences[ToyWorld.IntroSequence];
        savedSequence.StepIndex.ShouldBe(2);
        savedSequence.Scope.ShouldBe(SequenceScope.Scene);
        savedSequence.StepElapsed.ShouldBe(TimeSpan.FromSeconds(1));
        var events = restored.Update(TimeSpan.FromSeconds(1));
        events.OfType<PlayMusicEvent>().ShouldNotBeEmpty();
        restored.State.Flags.ShouldContain(ToyWorld.SequenceDone);
        restored.State.Score.ShouldBe(5);
        restored.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Dialogue_ShopPurchase_SubtractsMoneyGivesItemAndEnds()
    {
        var session = ToyWorld.CreateSession();
        session.State.Variables[ToyWorld.Money] = 20;

        var start = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.Actor(ToyWorld.Merchant)));
        var menu = session.ContinueDialogue();
        var menuDialogue = session.State.ActiveDialogue;
        var choices = menu.Events.OfType<ShowChoicesEvent>().Single().Options;
        var choiceOutcome = session.ChooseDialogueOption("buy");
        var boughtDialogue = session.State.ActiveDialogue;
        var lockedWhileDialogueOpen = session.InputLocked;
        var endOutcome = session.ContinueDialogue();

        start.Accepted.ShouldBeTrue();
        start.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextShopGreeting]);
        choices.Select(option => option.Id).ShouldBe(["buy", "leave"]);
        menuDialogue.ShouldNotBeNull();
        boughtDialogue.ShouldNotBeNull();
        lockedWhileDialogueOpen.ShouldBeTrue();
        choiceOutcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextShopBought]);
        endOutcome.Events.OfType<DialogueEndedEvent>().ShouldContain(item => item.Dialogue == ToyWorld.ShopDialogue);
        session.State.ActiveDialogue.ShouldBeNull();
        session.State.Variables[ToyWorld.Money].ShouldBe(10);
        session.State.Inventory.Count(ToyWorld.RawSausage).ShouldBe(1);
        session.State.Flags.ShouldContain(ToyWorld.Bought);
        session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void Dialogue_ShopAffordability_HidesUnaffordableAndOwnedOptions()
    {
        var session = ToyWorld.CreateSession();
        session.State.Variables[ToyWorld.Money] = 5;

        var start = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.Actor(ToyWorld.Merchant)));
        var menu = session.ContinueDialogue();
        var rejected = session.ChooseDialogueOption("buy");
        var leave = session.ChooseDialogueOption("leave");

        start.Accepted.ShouldBeTrue();
        var options = menu.Events.OfType<ShowChoicesEvent>().Single().Options;
        options.Select(option => option.Id).ShouldBe(["leave"]);
        rejected.Accepted.ShouldBeFalse();
        leave.Events.OfType<DialogueEndedEvent>().ShouldContain(item => item.Dialogue == ToyWorld.ShopDialogue);
        session.State.Inventory.Contains(ToyWorld.RawSausage).ShouldBeFalse();
        session.State.Variables[ToyWorld.Money].ShouldBe(5);
    }

    [Fact]
    public void Dialogue_GetAvailableChoices_ProjectsActiveChoiceNodeConditions()
    {
        var session = ToyWorld.CreateSession();
        session.State.Variables[ToyWorld.Money] = 5;
        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.Actor(ToyWorld.Merchant)));
        session.Dialogues.GetAvailableChoices().ShouldBeEmpty();
        session.ContinueDialogue();

        var unaffordable = session.Dialogues.GetAvailableChoices();
        session.State.Variables[ToyWorld.Money] = 20;
        var affordable = session.Dialogues.GetAvailableChoices();

        unaffordable.Select(option => option.Id).ShouldBe(["leave"]);
        affordable.Select(option => option.Id).ShouldBe(["buy", "leave"]);
    }

    [Fact]
    public void Dialogue_ConditionAndEffectsNodes_BranchAndApplyEffects()
    {
        var guestSession = ToyWorld.CreateSessionWithEffects([new StartDialogue(ToyWorld.GateDialogue)]);
        guestSession.State.Inventory.Add(ToyWorld.Letter);
        guestSession.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var memberSession = ToyWorld.CreateSessionWithEffects([new StartDialogue(ToyWorld.GateDialogue)]);
        memberSession.State.Inventory.Add(ToyWorld.Letter);
        memberSession.State.Flags.Add(ToyWorld.Member);
        var memberOutcome = memberSession.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        guestSession.State.ActiveDialogue.ShouldNotBeNull();
        guestSession.ContinueDialogue().Events.OfType<DialogueEndedEvent>().ShouldNotBeEmpty();
        memberOutcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextMemberHello]);
        memberSession.State.Score.ShouldBe(2);
        memberSession.ContinueDialogue();
        memberSession.State.ActiveDialogue.ShouldBeNull();
    }

    [Fact]
    public void Dialogue_ChooseInvalidOption_IsRejected()
    {
        var session = ToyWorld.CreateSession();
        session.State.Variables[ToyWorld.Money] = 20;
        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.Actor(ToyWorld.Merchant)));

        var outcome = session.ChooseDialogueOption("missing");

        outcome.Accepted.ShouldBeFalse();
        outcome.Events.ShouldBeEmpty();
        session.State.ActiveDialogue.ShouldNotBeNull();
    }

    [Fact]
    public void Dialogue_CyclicAutomaticNodes_ThrowObservableError()
    {
        var baseWorld = ToyWorld.Create();
        var shop = baseWorld.FindDialogue(ToyWorld.ShopDialogue)!;
        var cyclic = shop with
        {
            EntryNodeId = "loop",
            Nodes = [new ConditionNode("loop", new FlagSet(ToyWorld.ChapterOneStarted), "loop", "loop")]
        };
        var dialogues = baseWorld.Dialogues
            .Select(dialogue => dialogue.Id == ToyWorld.ShopDialogue ? cyclic : dialogue)
            .ToList();
        var session = new QuestSession(
            baseWorld with { Dialogues = dialogues },
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        var exception = Should.Throw<InvalidOperationException>(() => session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.Actor(ToyWorld.Merchant))));

        exception.Message.ShouldContain("automatic node");
    }

    [Fact]
    public void Dialogue_WhenNoDialogueActive_ContinueChooseAndGetChoicesReturnEmptyOrRejected()
    {
        var session = ToyWorld.CreateSession();

        var continueOutcome = session.ContinueDialogue();
        var chooseOutcome = session.ChooseDialogueOption("missing");
        var choices = session.Dialogues.GetAvailableChoices();

        continueOutcome.Accepted.ShouldBeFalse();
        continueOutcome.RejectionReason.ShouldBe("no active dialogue");
        chooseOutcome.Accepted.ShouldBeFalse();
        chooseOutcome.RejectionReason.ShouldBe("no active dialogue");
        choices.ShouldBeEmpty();
    }

    [Fact]
    public void Dialogue_AfterGameEnded_ContinueAndChooseReturnGameEnded()
    {
        var session = ToyWorld.CreateSession();
        session.EnterScene(ToyWorld.Yard, ToyWorld.YardGate);
        session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Tree),
            Approach: InteractionApproach.Immediate));

        var continueOutcome = session.ContinueDialogue();
        var chooseOutcome = session.ChooseDialogueOption("missing");

        continueOutcome.RejectionReason.ShouldBe("game ended");
        chooseOutcome.RejectionReason.ShouldBe("game ended");
    }

    [Fact]
    public void Dialogue_ContinueAtChoiceNode_IsRejected()
    {
        var session = ToyWorld.CreateSession();
        session.State.Variables[ToyWorld.Money] = 20;
        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.Actor(ToyWorld.Merchant)));
        session.ContinueDialogue();

        var rejected = session.ContinueDialogue();

        rejected.Accepted.ShouldBeFalse();
        rejected.RejectionReason.ShouldBe("dialogue is not awaiting continuation");
        session.State.ActiveDialogue.ShouldNotBeNull();
    }

    [Fact]
    public void Dialogue_SayWithoutNext_ContinueEndsDialogue()
    {
        var dialogueId = new DialogueId("dialogue.test.single-say");
        var session = CreateCustomDialogueSession(
            dialogueId,
            "start",
            [new SayNode("start", ToyWorld.TextShopGreeting)]);
        StartCustomDialogue(session);

        var outcome = session.ContinueDialogue();

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<DialogueEndedEvent>().ShouldContain(item => item.Dialogue == dialogueId);
        session.State.ActiveDialogue.ShouldBeNull();
    }

    [Fact]
    public void Dialogue_SayWithMissingNext_ContinueEndsDialogueWithoutThrowing()
    {
        var dialogueId = new DialogueId("dialogue.test.missing-next");
        var session = CreateCustomDialogueSession(
            dialogueId,
            "start",
            [new SayNode("start", ToyWorld.TextShopGreeting, Next: "missing")]);
        StartCustomDialogue(session);

        var outcome = session.ContinueDialogue();

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<DialogueEndedEvent>().ShouldContain(item => item.Dialogue == dialogueId);
        session.State.ActiveDialogue.ShouldBeNull();
    }

    [Fact]
    public void Dialogue_SayWithContinueText_EmitsContinueLabelInMessageEvent()
    {
        var dialogueId = new DialogueId("dialogue.test.continue-label");
        var continueText = new TextKey("text.toy.dialogue.close");
        var session = CreateCustomDialogueSession(
            dialogueId,
            "start",
            [
                new SayNode(
                    "start",
                    ToyWorld.TextShopGreeting,
                    ToyWorld.TextSpeakerShop,
                    Next: "end",
                    ContinueText: continueText),
                new EndNode("end")
            ]);

        var outcome = StartCustomDialogue(session);

        var message = outcome.Events.OfType<ShowMessageEvent>().ShouldHaveSingleItem();
        message.Speaker.ShouldBe(ToyWorld.TextSpeakerShop);
        message.ContinueText.ShouldBe(continueText);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Dialogue_SayWithCloseOnContinue_EmitsFlagInMessageEvent(bool closeOnContinue)
    {
        var dialogueId = new DialogueId("dialogue.test.close-on-continue");
        var session = CreateCustomDialogueSession(
            dialogueId,
            "start",
            [new SayNode("start", ToyWorld.TextShopGreeting, CloseOnContinue: closeOnContinue)]);

        var outcome = StartCustomDialogue(session);

        var message = outcome.Events.OfType<ShowMessageEvent>().ShouldHaveSingleItem();
        message.Text.ShouldBe(ToyWorld.TextShopGreeting);
        message.CloseOnContinue.ShouldBe(closeOnContinue);
    }

    [Fact]
    public void Dialogue_ChoiceNodeWithPrompt_EmitsQuestionInShowChoicesEvent()
    {
        var dialogueId = new DialogueId("dialogue.test.choice-prompt");
        var session = CreateCustomDialogueSession(
            dialogueId,
            "start",
            [
                new ChoiceNode(
                    "start",
                    [new DialogueChoice("close", ToyWorld.TextShopLeave)],
                    ToyWorld.TextShopGreeting,
                    ToyWorld.TextSpeakerShop)
            ]);

        var outcome = StartCustomDialogue(session);

        var choices = outcome.Events.OfType<ShowChoicesEvent>().ShouldHaveSingleItem();
        choices.Text.ShouldBe(ToyWorld.TextShopGreeting);
        choices.Speaker.ShouldBe(ToyWorld.TextSpeakerShop);
        choices.Options.ShouldHaveSingleItem().Id.ShouldBe("close");
    }

    [Fact]
    public void Dialogue_ChoiceOptionWithoutNext_EndsDialogueAndIgnoresNestedStart()
    {
        var dialogueId = new DialogueId("dialogue.test.choice-close");
        var session = CreateCustomDialogueSession(
            dialogueId,
            "start",
            [
                new ChoiceNode(
                    "start",
                    [
                        new DialogueChoice(
                            "close",
                            ToyWorld.TextShopLeave,
                            Effects: [new StartDialogue(ToyWorld.GateDialogue)])
                    ])
            ]);
        StartCustomDialogue(session);

        var outcome = session.ChooseDialogueOption("close");

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<StartDialogueEvent>().ShouldNotContain(item => item.Dialogue == ToyWorld.GateDialogue);
        outcome.Events.OfType<DialogueEndedEvent>().ShouldContain(item => item.Dialogue == dialogueId);
        session.State.ActiveDialogue.ShouldBeNull();
    }

    [Fact]
    public void Dialogue_ChoiceOptionEndingGame_LeavesDialogueCleared()
    {
        var dialogueId = new DialogueId("dialogue.test.choice-ending");
        var session = CreateCustomDialogueSession(
            dialogueId,
            "start",
            [
                new ChoiceNode(
                    "start",
                    [
                        new DialogueChoice(
                            "finish",
                            ToyWorld.TextShopLeave,
                            Effects: [new EndGame(ToyWorld.SuccessEnding)],
                            Next: "after")
                    ]),
                new EndNode("after")
            ]);
        StartCustomDialogue(session);

        var outcome = session.ChooseDialogueOption("finish");

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<EndGameEvent>().ShouldContain(item => item.Ending == ToyWorld.SuccessEnding);
        session.Status.ShouldBe(QuestStatus.Ended);
        session.State.ActiveDialogue.ShouldBeNull();
    }

    [Fact]
    public void Dialogue_EffectsNodeWithoutNext_EndsDialogueAfterApplyingEffects()
    {
        var dialogueId = new DialogueId("dialogue.test.effects-end");
        var session = CreateCustomDialogueSession(
            dialogueId,
            "start",
            [new EffectsNode("start", [new SetFlag(ToyWorld.Secret)])]);

        var outcome = StartCustomDialogue(session);

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<DialogueEndedEvent>().ShouldContain(item => item.Dialogue == dialogueId);
        session.State.Flags.ShouldContain(ToyWorld.Secret);
        session.State.ActiveDialogue.ShouldBeNull();
        session.IsBusy.ShouldBeFalse();
    }

    [Fact]
    public void Dialogue_EffectsNodeEndingGame_StopsAdvancing()
    {
        var dialogueId = new DialogueId("dialogue.test.effects-ending");
        var session = CreateCustomDialogueSession(
            dialogueId,
            "start",
            [new EffectsNode("start", [new EndGame(ToyWorld.SuccessEnding)], Next: "after"), new EndNode("after")]);
        StartCustomDialogue(session);

        session.Status.ShouldBe(QuestStatus.Ended);
        session.State.ActiveDialogue.ShouldBeNull();
    }

    [Fact]
    public void Dialogue_ChoiceNodeWithoutAvailableOptions_EndsDialogue()
    {
        var dialogueId = new DialogueId("dialogue.test.empty-choice");
        var session = CreateCustomDialogueSession(
            dialogueId,
            "start",
            [new ChoiceNode("start", [])]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<DialogueEndedEvent>().ShouldContain(item => item.Dialogue == dialogueId);
        session.State.ActiveDialogue.ShouldBeNull();
    }

    [Fact]
    public void Dialogue_StartUnknownOrIncompleteDialogue_DoesNotActivate()
    {
        var unknownSession = ToyWorld.CreateSessionWithEffects(
            [new StartDialogue(new DialogueId("dialogue.test.missing"))]);
        StartEffects(unknownSession);

        var incompleteId = new DialogueId("dialogue.test.incomplete");
        var incompleteSession = CreateCustomDialogueSession(
            incompleteId,
            "missing-entry",
            [new EndNode("end")]);
        var incompleteOutcome = StartCustomDialogue(incompleteSession);

        unknownSession.State.ActiveDialogue.ShouldBeNull();
        incompleteOutcome.Accepted.ShouldBeTrue();
        incompleteOutcome.Events.OfType<StartDialogueEvent>().ShouldBeEmpty();
        incompleteSession.State.ActiveDialogue.ShouldBeNull();
    }

    [Fact]
    public void Dialogue_RestoreMidSayNode_PreservesActiveSayDialogue()
    {
        var session = ToyWorld.CreateSession();
        session.State.Variables[ToyWorld.Money] = 20;
        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.Actor(ToyWorld.Merchant)));
        var save = session.CreateSave();
        var restored = ToyWorld.CreateSession();

        restored.Restore(save);
        restored.State.ActiveDialogue.ShouldNotBeNull();
        restored.State.ActiveDialogue!.NodeId.ShouldBe("start");

        var outcome = restored.ContinueDialogue();

        outcome.Events.OfType<ShowChoicesEvent>().ShouldNotBeEmpty();
    }

    [Fact]
    public void Sequence_ZeroWaitStep_CompletesImmediatelyWithoutStalling()
    {
        var sequenceId = new SequenceId("sequence.test.zero-wait");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [new WaitStep(TimeSpan.Zero), new ShowMessageStep(ToyWorld.TextSeqHello)]);
        var session = CreateSessionWithEffects([sequence], new StartSequence(sequenceId));
        StartEffects(session);

        var events = session.Update(TimeSpan.Zero);

        events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextSeqHello);
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_UnknownActorPlacementAndVisibilitySteps_AreIgnored()
    {
        var sequenceId = new SequenceId("sequence.test.unknown-actor");
        var missingActor = new ActorId("actor.toy.missing");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new PlaceActorStep(missingActor, ToyWorld.Yard, new ScenePoint(200, 200)),
                new SetActorVisibleStep(missingActor, true),
                new ShowMessageStep(ToyWorld.TextSeqHello)
            ]);
        var session = CreateSessionWithEffects([sequence], new StartSequence(sequenceId));
        StartEffects(session);

        var events = session.Update(TimeSpan.Zero);

        events.OfType<PlaceActorEvent>().ShouldBeEmpty();
        events.OfType<SetActorVisibleEvent>().ShouldBeEmpty();
        events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextSeqHello);
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_PlaceActorStep_WhenSceneChanges_RecordsTransitionAndEntry()
    {
        var sequenceId = new SequenceId("sequence.test.place-transition");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new PlaceActorStep(
                    ToyWorld.Guide,
                    ToyWorld.Hall,
                    new ScenePoint(300, 100),
                    Facing.Right,
                    true,
                    SceneEdge.Bottom)
            ]);
        var session = CreateSessionWithEffects([sequence], new StartSequence(sequenceId));
        StartEffects(session);
        var previousScene = session.State.Actors[ToyWorld.Guide].Scene;
        var previousPosition = session.State.Actors[ToyWorld.Guide].Position;

        session.Update(TimeSpan.Zero);

        var guide = session.State.Actors[ToyWorld.Guide];
        var expectedEntry = new SceneEntry(SceneEdge.Bottom, new ScenePoint(300, 100));
        guide.LastSceneTransition.ShouldBe(new SceneTransition(
            previousScene,
            previousPosition,
            ToyWorld.Hall,
            expectedEntry));
        guide.Entry.ShouldBe(expectedEntry);
    }

    [Fact]
    public void Sequence_PursueActor_MovesTowardTargetThenCapturesAndAppliesEffects()
    {
        var sequenceId = new SequenceId("sequence.test.pursue");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Yard, new ScenePoint(100, 100), Facing.Right),
                    new SetActorVisible(ToyWorld.Guide, true),
                    new PlaceActor(ToyWorld.Hero, ToyWorld.Yard, new ScenePoint(600, 100))
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 250, [new SetFlag(ToyWorld.Secret)]),
                new ShowMessageStep(ToyWorld.TextSeqHello)
            ]);
        var session = CreateSessionWithEffects([sequence], new StartSequence(sequenceId));
        StartEffects(session);

        var startEvents = session.Update(TimeSpan.Zero);
        session.State.ActiveSequences.ShouldContainKey(sequenceId);
        session.State.Actors[ToyWorld.Guide].MovementTarget.ShouldBe(new ScenePoint(600, 100));
        startEvents.OfType<MoveActorEvent>()
            .ShouldContain(item => item.Actor == ToyWorld.Guide && item.Target == new ScenePoint(600, 100));

        var chaseEvents = session.Update(TimeSpan.FromSeconds(1));
        chaseEvents.OfType<MoveActorEvent>().ShouldBeEmpty();
        session.State.Actors[ToyWorld.Guide].Position.ShouldBe(new ScenePoint(250, 100));
        session.State.ActiveSequences.ShouldContainKey(sequenceId);

        var captureEvents = session.Update(TimeSpan.FromSeconds(1));
        session.State.Flags.ShouldContain(ToyWorld.Secret);
        captureEvents.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextSeqHello);
        session.State.Actors[ToyWorld.Guide].MovementTarget.ShouldBeNull();
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("missing-pursuer")]
    [InlineData("missing-target")]
    [InlineData("invisible")]
    [InlineData("invisible-target")]
    [InlineData("different-scene")]
    public void Sequence_PursueActor_WhenTargetUnavailable_DoesNotMoveAndKeepsWaiting(string scenario)
    {
        var sequenceId = new SequenceId($"sequence.test.pursue.{scenario}");
        var missingActor = new ActorId("actor.toy.missing");
        var step = scenario switch
        {
            "missing-pursuer" => new PursueActorStep(missingActor, ToyWorld.Hero, 100),
            "missing-target" => new PursueActorStep(ToyWorld.Guide, missingActor, 100),
            _ => new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 100)
        };
        var sequence = new SequenceDefinition(sequenceId, SequenceScope.Global, [step]);
        var session = CreateSessionWithEffects([sequence], new StartSequence(sequenceId));
        StartEffects(session);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Scene = ToyWorld.Yard;
        guide.Position = new ScenePoint(100, 100);
        guide.Visible = scenario != "invisible";
        var hero = session.State.Actors[ToyWorld.Hero];
        hero.Scene = scenario == "different-scene" ? ToyWorld.Hall : ToyWorld.Yard;
        hero.Position = new ScenePoint(200, 100);
        hero.Visible = scenario != "invisible-target";

        var events = session.Update(TimeSpan.Zero);

        events.OfType<MoveActorEvent>().ShouldBeEmpty();
        session.State.ActiveSequences.ShouldContainKey(sequenceId);
        session.State.Actors[ToyWorld.Guide].MovementTarget.ShouldBeNull();
    }

    [Fact]
    public void Sequence_PursueActor_WhenSceneIsMissingFromDefinition_DoesNotMoveAndKeepsWaiting()
    {
        var sequenceId = new SequenceId("sequence.test.pursue.missing-scene");
        var missingScene = new SceneId("scene.toy.missing");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 100, [new SetFlag(ToyWorld.Secret)])]);
        var session = CreateSessionWithEffects([sequence], new StartSequence(sequenceId));
        StartEffects(session);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Scene = missingScene;
        guide.Position = new ScenePoint(100, 100);
        guide.Visible = true;
        var hero = session.State.Actors[ToyWorld.Hero];
        hero.Scene = missingScene;
        hero.Position = new ScenePoint(500, 100);
        hero.Visible = true;

        var events = session.Update(TimeSpan.Zero);

        events.OfType<MoveActorEvent>().ShouldBeEmpty();
        session.State.ActiveSequences.ShouldContainKey(sequenceId);
        session.State.ActiveSequences[sequenceId].StepIndex.ShouldBe(0);
        guide.MovementTarget.ShouldBeNull();
        guide.Position.ShouldBe(new ScenePoint(100, 100));
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);
    }

    [Fact]
    public void Sequence_PursueActor_WhenTargetIsClippedByObstacle_DoesNotReissueMoveEvents()
    {
        var sequenceId = new SequenceId("sequence.test.pursue.clipped");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Hall, new ScenePoint(200, 460), Facing.Right),
                    new SetActorVisible(ToyWorld.Guide, true),
                    new PlaceActor(ToyWorld.Hero, ToyWorld.Hall, new ScenePoint(500, 460))
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 20, [new SetFlag(ToyWorld.Secret)])
            ]);
        var session = CreateSessionWithEffects([sequence], new StartSequence(sequenceId));
        StartEffects(session);

        var startEvents = session.Update(TimeSpan.Zero);
        startEvents.OfType<MoveActorEvent>()
            .ShouldContain(item => item.Actor == ToyWorld.Guide && item.Target == new ScenePoint(300, 460));
        session.State.Actors[ToyWorld.Guide].MovementTarget.ShouldBe(new ScenePoint(300, 460));

        var chaseEvents = session.Update(TimeSpan.FromSeconds(0.1));

        chaseEvents.OfType<MoveActorEvent>().ShouldBeEmpty();
        session.State.Actors[ToyWorld.Guide].MovementTarget.ShouldBe(new ScenePoint(300, 460));

        session.Update(TimeSpan.FromSeconds(1));
        var stallEvents = session.Update(TimeSpan.Zero);

        stallEvents.OfType<MoveActorEvent>().ShouldBeEmpty();
        session.State.Actors[ToyWorld.Guide].MovementTarget.ShouldBeNull();
        session.State.ActiveSequences.ShouldContainKey(sequenceId);
    }

    [Fact]
    public void Sequence_PursueActor_WhenSharedSceneIsMissingFromDefinition_KeepsWaitingWithoutMovingOrCapturing()
    {
        var sequenceId = new SequenceId("sequence.test.pursue.missing-scene");
        var missingScene = new SceneId("scene.toy.missing");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new PlaceActorStep(ToyWorld.Guide, missingScene, new ScenePoint(100, 100), Facing.Right, true),
                new PlaceActorStep(ToyWorld.Hero, missingScene, new ScenePoint(500, 100), Facing.Right, true),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 20, [new SetFlag(ToyWorld.Secret)]),
                new ShowMessageStep(ToyWorld.TextSeqHello)
            ]);
        var session = CreateSessionWithEffects([sequence], new StartSequence(sequenceId));
        StartEffects(session);

        var events = session.Update(TimeSpan.Zero);

        events.OfType<MoveActorEvent>().ShouldBeEmpty();
        events.OfType<ShowMessageEvent>().ShouldBeEmpty();
        session.State.Actors[ToyWorld.Guide].Position.ShouldBe(new ScenePoint(100, 100));
        session.State.Actors[ToyWorld.Guide].MovementTarget.ShouldBeNull();
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);
        session.State.ActiveSequences.ShouldContainKey(sequenceId);
        session.State.ActiveSequences[sequenceId].StepIndex.ShouldBe(2);
    }

    [Fact]
    public void Sequence_PursueActor_WhenClippedTargetIsAtCurrentPosition_StopsCurrentMovementAndKeepsWaiting()
    {
        var sequenceId = new SequenceId("sequence.test.pursue.blocked-at-source");
        var pursuerPosition = new ScenePoint(299.99995, 460);
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new PlaceActorStep(ToyWorld.Guide, ToyWorld.Hall, pursuerPosition, Facing.Right, true),
                new PlaceActorStep(ToyWorld.Hero, ToyWorld.Hall, new ScenePoint(500, 460), Facing.Left, true),
                new MoveActorStep(ToyWorld.Guide, new ScenePoint(200, 460)),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 20, [new SetFlag(ToyWorld.Secret)]),
                new ShowMessageStep(ToyWorld.TextSeqHello)
            ]);
        var session = CreateSessionWithEffects([sequence], new StartSequence(sequenceId));
        StartEffects(session);

        var events = session.Update(TimeSpan.Zero);

        events.OfType<MoveActorEvent>().ShouldHaveSingleItem().Target.ShouldBe(new ScenePoint(200, 460));
        events.OfType<ShowMessageEvent>().ShouldBeEmpty();
        session.State.Actors[ToyWorld.Guide].Position.ShouldBe(pursuerPosition);
        session.State.Actors[ToyWorld.Guide].MovementTarget.ShouldBeNull();
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);
        session.State.ActiveSequences.ShouldContainKey(sequenceId);
        session.State.ActiveSequences[sequenceId].StepIndex.ShouldBe(3);
    }

    [Fact]
    public void Sequence_PursueActor_WhenObstacleSeparatesActors_DoesNotCaptureThroughObstruction()
    {
        var sequenceId = new SequenceId("sequence.test.pursue.obstructed-capture");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Hall, new ScenePoint(250, 460), Facing.Right),
                    new SetActorVisible(ToyWorld.Guide, true),
                    new PlaceActor(ToyWorld.Hero, ToyWorld.Hall, new ScenePoint(450, 460))
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 300, [new SetFlag(ToyWorld.Secret)])
            ]);
        var session = CreateSessionWithEffects([sequence], new StartSequence(sequenceId));
        StartEffects(session);

        var startEvents = session.Update(TimeSpan.Zero);
        var chaseEvents = session.Update(TimeSpan.FromSeconds(1));

        startEvents.OfType<MoveActorEvent>()
            .ShouldContain(item => item.Actor == ToyWorld.Guide && item.Target == new ScenePoint(300, 460));
        chaseEvents.OfType<MoveActorEvent>().ShouldBeEmpty();
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);
        session.State.ActiveSequences.ShouldContainKey(sequenceId);
        session.State.Actors[ToyWorld.Guide].Position.ShouldBe(new ScenePoint(300, 460));
    }

    [Fact]
    public void Sequence_StopAllSequences_ClearsEveryActiveSequence()
    {
        var session = CreateSessionWithEffects(
            [],
            new StartSequence(ToyWorld.IntroSequence),
            new StartSequence(ToyWorld.GlobalTravelSequence),
            new StopAllSequences());
        StartEffects(session);

        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_StopAllSequences_EmitsStopSoundEvent()
    {
        var session = CreateSessionWithEffects(
            [],
            new StartSequence(ToyWorld.IntroSequence),
            new StopAllSequences());
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<StopSoundEvent>().ShouldHaveSingleItem();
    }

    [Fact]
    public void Sequence_StopAllSequences_ClearsActorMovementTargets()
    {
        var session = CreateSessionWithEffects(
            [],
            new StartSequence(ToyWorld.IntroSequence),
            new MoveActor(ToyWorld.Hero, new ScenePoint(300, 100)),
            new MoveActor(ToyWorld.Guide, new ScenePoint(500, 100)),
            new StopAllSequences());
        StartEffects(session);

        session.State.HeroState.MovementTarget.ShouldBeNull();
        session.State.Actors[ToyWorld.Guide].MovementTarget.ShouldBeNull();
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_StopAllSequences_ClearsPendingInteractionWithoutApplyingIt()
    {
        var sequenceId = new SequenceId("sequence.test.stop-pending");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(1)),
                new ApplyEffectsStep([new StopAllSequences()])
            ],
            LocksInput: false);
        var session = CreateSessionWithEffects([sequence], new StartSequence(sequenceId));
        StartEffects(session);
        session.State.PendingInteraction = new PendingInteractionState(RuleId: ToyWorld.RuleChestDefault);
        session.State.HeroState.MovementTarget = new ScenePoint(700, 100);

        session.Update(TimeSpan.FromSeconds(1));
        var followUp = session.Update(TimeSpan.FromSeconds(1));

        session.State.PendingInteraction.ShouldBeNull();
        session.State.HeroState.MovementTarget.ShouldBeNull();
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeFalse();
        followUp.OfType<ShowMessageEvent>().Select(item => item.Text)
            .ShouldNotContain(ToyWorld.TextChestDefault);
    }

    [Fact]
    public void Sequence_StopAllSequences_CalledFromInsideRunningSequence_CancelsThatSequence()
    {
        var sequenceId = new SequenceId("sequence.test.stop-self");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new MoveActorStep(ToyWorld.Hero, new ScenePoint(300, 100)),
                new ApplyEffectsStep([new StopAllSequences()]),
                new ShowMessageStep(ToyWorld.TextSeqHello)
            ]);
        var session = CreateSessionWithEffects([sequence], new StartSequence(sequenceId));
        StartEffects(session);

        var events = session.Update(TimeSpan.Zero);

        session.State.ActiveSequences.ShouldBeEmpty();
        session.State.HeroState.MovementTarget.ShouldBeNull();
        events.OfType<ShowMessageEvent>().ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_StopAllSequences_WhenNoActiveSequences_StillEmitsStopSoundEvent()
    {
        var session = CreateSessionWithEffects([], new StopAllSequences());
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<StopSoundEvent>().ShouldHaveSingleItem();
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    private static QuestSession CreateCustomDialogueSession(
        DialogueId dialogueId,
        string entryNodeId,
        IReadOnlyList<DialogueNode> nodes,
        params IQuestEffect[] extraEffects)
    {
        var baseWorld = ToyWorld.Create();
        var dialogue = new DialogueDefinition(dialogueId, entryNodeId, nodes);
        var rule = new QuestRule(
            new RuleId($"rule.test.dialogue.{dialogueId.Value}"),
            RuleMatch.ForInventoryItem(ToyWorld.Letter, verb: ToyWorld.Talk),
            Effects: [new StartDialogue(dialogueId), .. extraEffects],
            Approach: InteractionApproach.Immediate);
        var world = baseWorld with
        {
            Dialogues = [.. baseWorld.Dialogues, dialogue],
            Rules = [.. baseWorld.Rules, rule]
        };
        return new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
    }

    private static InteractionOutcome StartCustomDialogue(QuestSession session)
    {
        session.State.Inventory.Add(ToyWorld.Letter);
        return session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));
    }

    private static void StartEffects(QuestSession session)
    {
        session.State.Inventory.Add(ToyWorld.Letter);
        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));
    }

    private static QuestSession CreateSessionWithEffects(
        IReadOnlyList<SequenceDefinition> extraSequences,
        params IQuestEffect[] effects)
    {
        var baseWorld = ToyWorld.Create();
        var rule = new QuestRule(
            new RuleId("rule.test.sequences"),
            RuleMatch.ForInventoryItem(ToyWorld.Letter, verb: ToyWorld.Talk),
            Effects: effects,
            Approach: InteractionApproach.Immediate);
        var world = baseWorld with
        {
            Sequences = [.. baseWorld.Sequences, .. extraSequences],
            Rules = [.. baseWorld.Rules, rule]
        };
        return new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
    }
}
