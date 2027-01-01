using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class StateAndInventoryTests
{
    [Fact]
    public void QuestSession_NewGame_InitializesStateFromFirstChapterAndActors()
    {
        var session = ToyWorld.CreateSession();

        session.State.WorldId.ShouldBe(ToyWorld.WorldId);
        session.State.WorldVersion.ShouldBe(ToyWorld.FormatVersion);
        session.State.Chapter.ShouldBe(ToyWorld.ChapterOne);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        session.State.CurrentSpawn.ShouldBe(ToyWorld.HallStart);
        session.State.Hero.ShouldBe(ToyWorld.Hero);
        session.State.HeroState.Scene.ShouldBe(ToyWorld.Hall);
        session.State.HeroState.Position.ShouldBe(new ScenePoint(100, 100));
        session.State.Flags.ShouldContain(ToyWorld.ChapterOneStarted);
        session.State.VisitedScenes.ShouldBe([ToyWorld.Hall]);
        session.State.Scenes[ToyWorld.Hall].VisitCount.ShouldBe(1);
        session.State.Actors.ShouldContainKey(ToyWorld.Merchant);
        session.State.Actors[ToyWorld.Guide].Scene.ShouldBe(ToyWorld.Yard);
        session.State.Actors[ToyWorld.Cat].Position.ShouldBe(new ScenePoint(610, 510));
        session.State.Actors[ToyWorld.Cat].Facing.ShouldBe(Facing.Left);
    }

    [Fact]
    public void QuestSession_ChapterStartSceneWithoutSpawns_ThrowsInvalidOperationException()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var chapters = world.Chapters
            .Select(chapter => chapter.Id == ToyWorld.ChapterOne
                ? chapter with { StartSpawn = null }
                : chapter)
            .ToList();
        var spawnless = ToyWorld.ReplaceScene(
            world with { Chapters = chapters },
            hall with { SpawnPoints = [] });

        var exception = Should.Throw<InvalidOperationException>(() => new QuestSession(
            spawnless,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero))));

        exception.Message.ShouldContain("spawn");
    }

    [Fact]
    public void InventoryState_AddSetRemoveAndCount_TrackItemCounts()
    {
        var inventory = new InventoryState();

        inventory.Add(ToyWorld.Coin, 2);
        inventory.Add(ToyWorld.Coin, 3);
        inventory.SetCount(ToyWorld.Key, 4);
        var removed = inventory.Remove(ToyWorld.Coin, 4);

        removed.ShouldBeTrue();
        inventory.Count(ToyWorld.Coin).ShouldBe(1);
        inventory.Contains(ToyWorld.Coin).ShouldBeTrue();
        inventory.Contains(ToyWorld.Key).ShouldBeTrue();
        inventory.Remove(ToyWorld.Coin, 2).ShouldBeFalse();
        inventory.Count(ToyWorld.Coin).ShouldBe(1);
        inventory.SetCount(ToyWorld.Coin, 0);
        inventory.Contains(ToyWorld.Coin).ShouldBeFalse();
    }

    [Fact]
    public void GiveItem_NonStackableItemTwice_KeepsSingleCount()
    {
        var session = ToyWorld.CreateSessionWithEffects([new GiveItem(ToyWorld.Key)]);
        session.State.Inventory.Add(ToyWorld.Letter);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));
        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Inventory.Count(ToyWorld.Key).ShouldBe(1);
    }

    [Fact]
    public void GiveItem_StackableItemTwice_AddsCounts()
    {
        var session = ToyWorld.CreateSessionWithEffects([new GiveItem(ToyWorld.Coin, 2)]);
        session.State.Inventory.Add(ToyWorld.Letter);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));
        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Inventory.Count(ToyWorld.Coin).ShouldBe(4);
    }

    [Fact]
    public void SetItemCountAndRemoveItem_Effects_UpdateInventory()
    {
        var setSession = ToyWorld.CreateSessionWithEffects([new SetItemCount(ToyWorld.Coin, 5)]);
        setSession.State.Inventory.Add(ToyWorld.Letter);
        setSession.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var removeSession = ToyWorld.CreateSessionWithEffects([new RemoveItem(ToyWorld.Coin, 2)]);
        removeSession.State.Inventory.Add(ToyWorld.Letter);
        removeSession.State.Inventory.Add(ToyWorld.Coin, 5);
        removeSession.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        setSession.State.Inventory.Count(ToyWorld.Coin).ShouldBe(5);
        removeSession.State.Inventory.Count(ToyWorld.Coin).ShouldBe(3);
    }

    [Fact]
    public void TransformItem_WithVariantCounts_ReplacesSourceWithTarget()
    {
        var session = ToyWorld.CreateSessionWithEffects(
            [new TransformItem(ToyWorld.RawSausage, ToyWorld.CookedSausage, FromCount: 2, ToCount: 1)]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Inventory.Add(ToyWorld.RawSausage, 2);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Inventory.Count(ToyWorld.RawSausage).ShouldBe(0);
        session.State.Inventory.Count(ToyWorld.CookedSausage).ShouldBe(1);
    }

    [Fact]
    public void StateEffects_ApplyFlagsVariablesAndScoreInOrder()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new SetFlag(ToyWorld.Secret),
            new ClearFlag(ToyWorld.ChapterOneStarted),
            new SetVariable(ToyWorld.Money, 10),
            new AddVariable(ToyWorld.Money, 5),
            new AddScore(7)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Flags.ShouldContain(ToyWorld.Secret);
        session.State.Flags.ShouldNotContain(ToyWorld.ChapterOneStarted);
        session.State.Variables[ToyWorld.Money].ShouldBe(15);
        session.State.Score.ShouldBe(7);
    }

    [Fact]
    public void HotspotEffects_SetVisibilityAndEnabledOverrides()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new ShowHotspot(ToyWorld.Hidden),
            new EnableHotspot(ToyWorld.Disabled),
            new HideHotspot(ToyWorld.Chest),
            new DisableHotspot(ToyWorld.Box)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var hall = session.State.Scenes[ToyWorld.Hall];
        hall.Hotspots[ToyWorld.Hidden].VisibleOverride.ShouldBe(true);
        hall.Hotspots[ToyWorld.Disabled].EnabledOverride.ShouldBe(true);
        hall.Hotspots[ToyWorld.Chest].VisibleOverride.ShouldBe(false);
        hall.Hotspots[ToyWorld.Box].EnabledOverride.ShouldBe(false);
    }

    [Fact]
    public void ActorEffects_UpdateVisibilityPlacementAndMovement()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new SetActorVisible(ToyWorld.Merchant, false),
            new PlaceActor(ToyWorld.Cat, ToyWorld.Yard, new ScenePoint(200, 200), Facing.Left),
            new MoveActor(ToyWorld.Hero, new ScenePoint(300, 100))
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Actors[ToyWorld.Merchant].Visible.ShouldBeFalse();
        session.State.Actors[ToyWorld.Cat].Scene.ShouldBe(ToyWorld.Yard);
        session.State.Actors[ToyWorld.Cat].Position.ShouldBe(new ScenePoint(200, 200));
        session.State.HeroState.MovementTarget.ShouldBe(new ScenePoint(300, 100));
        outcome.Events.OfType<SetActorVisibleEvent>().ShouldContain(item => item.Actor == ToyWorld.Merchant && !item.Visible);
        outcome.Events.OfType<PlaceActorEvent>().ShouldContain(item => item.Actor == ToyWorld.Cat && item.Scene == ToyWorld.Yard);
        outcome.Events.OfType<MoveActorEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero && item.Target == new ScenePoint(300, 100));
    }

    [Fact]
    public void PlaceActor_WhenSceneChanges_RecordsTransitionAndEntry()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new PlaceActor(ToyWorld.Cat, ToyWorld.Yard, new ScenePoint(850, 500), Facing.Left, SceneEdge.Top)
        ]);
        var cat = session.State.Actors[ToyWorld.Cat];
        var previousScene = cat.Scene;
        var previousPosition = cat.Position;
        session.State.Inventory.Add(ToyWorld.Letter);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var expectedEntry = new SceneEntry(SceneEdge.Top, new ScenePoint(850, 500));
        cat.LastSceneTransition.ShouldBe(new SceneTransition(
            previousScene,
            previousPosition,
            ToyWorld.Yard,
            expectedEntry));
        cat.Entry.ShouldBe(expectedEntry);
    }

    [Fact]
    public void PlaceActor_WhenActorMissing_DoesNotThrowOrEmitEvent()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new PlaceActor(new ActorId("actor.toy.missing"), ToyWorld.Yard, new ScenePoint(10, 10)),
            new SetFlag(ToyWorld.Secret)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<PlaceActorEvent>().ShouldBeEmpty();
        session.State.Flags.ShouldContain(ToyWorld.Secret);
    }

    [Fact]
    public void HotspotVisibilityEffects_WhenHotspotMissing_DoNotChangeState()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new ShowHotspot(new HotspotId("hotspot.toy.missing")),
            new HideHotspot(new HotspotId("hotspot.toy.missing")),
            new EnableHotspot(new HotspotId("hotspot.toy.missing")),
            new DisableHotspot(new HotspotId("hotspot.toy.missing")),
            new SetFlag(ToyWorld.Secret)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        session.State.Flags.ShouldContain(ToyWorld.Secret);
        session.State.Scenes[ToyWorld.Hall].Hotspots.ShouldBeEmpty();
    }

    [Fact]
    public void HotspotVisibilityEffects_WhenSceneRuntimeMissing_CreateRuntimeAndApplyOverride()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new ShowHotspot(ToyWorld.Hidden),
            new EnableHotspot(ToyWorld.Disabled),
            new HideHotspot(ToyWorld.Chest),
            new DisableHotspot(ToyWorld.Box)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Scenes.Remove(ToyWorld.Hall);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var hall = session.State.Scenes[ToyWorld.Hall];
        hall.Hotspots[ToyWorld.Hidden].VisibleOverride.ShouldBe(true);
        hall.Hotspots[ToyWorld.Disabled].EnabledOverride.ShouldBe(true);
        hall.Hotspots[ToyWorld.Chest].VisibleOverride.ShouldBe(false);
        hall.Hotspots[ToyWorld.Box].EnabledOverride.ShouldBe(false);
    }

    [Fact]
    public void SetActorVisible_WhenActorMissing_DoesNotThrowOrEmitEvent()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new SetActorVisible(new ActorId("actor.toy.missing"), false),
            new SetFlag(ToyWorld.Power)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<SetActorVisibleEvent>().ShouldBeEmpty();
        session.State.Flags.ShouldContain(ToyWorld.Power);
    }

    [Fact]
    public void SetActorActingEffect_UpdatesActorActingState()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new SetActorActing(ToyWorld.Merchant, true)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Actors[ToyWorld.Merchant].IsActing.ShouldBeTrue();
        session.State.Actors[ToyWorld.Cat].IsActing.ShouldBeFalse();
    }

    [Fact]
    public void SetActorActingEffect_UnknownActor_IsIgnoredWithoutChangingOtherActors()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new SetActorActing(new ActorId("actor.toy.missing"), true)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        session.State.Actors[ToyWorld.Merchant].IsActing.ShouldBeFalse();
        session.State.Actors[ToyWorld.Cat].IsActing.ShouldBeFalse();
    }

    [Fact]
    public void PresentationEffects_EmitCorrespondingEvents()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new ShowMessage(ToyWorld.TextSeqHello, ToyWorld.TextSpeakerShop),
            new PlaySound(ToyWorld.SoundChime, true),
            new PlayMusic(ToyWorld.MusicTheme),
            new StopMusic(),
            new PlayAnimation(ToyWorld.AnimationWave, ToyWorld.Hero),
            new ShakeScreen(0.25)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == ToyWorld.TextSeqHello && item.Speaker == ToyWorld.TextSpeakerShop);
        outcome.Events.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == ToyWorld.SoundChime && item.Loop);
        outcome.Events.OfType<PlayMusicEvent>().ShouldContain(item => item.Cue == ToyWorld.MusicTheme);
        outcome.Events.OfType<StopMusicEvent>().Count().ShouldBe(1);
        outcome.Events.OfType<PlayAnimationEvent>().ShouldContain(item => item.Cue == ToyWorld.AnimationWave && item.Actor == ToyWorld.Hero);
        outcome.Events.OfType<ShakeScreenEvent>().ShouldContain(item => item.DurationSeconds == 0.25);
    }

    [Fact]
    public void PresentationEffects_StopSound_EmitsStopSoundEvent()
    {
        var session = ToyWorld.CreateSessionWithEffects([new StopSound()]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<StopSoundEvent>().ShouldHaveSingleItem();
    }

    [Fact]
    public void PresentationEffects_StopSoundWithCue_EmitsStopSoundEventWithCue()
    {
        var session = ToyWorld.CreateSessionWithEffects([new StopSound(ToyWorld.SoundChime)]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<StopSoundEvent>().ShouldHaveSingleItem().Cue.ShouldBe(ToyWorld.SoundChime);
    }

    [Fact]
    public void ConditionalEffect_EvaluatesConditionAndAppliesMatchingBranch()
    {
        var trueSession = ToyWorld.CreateSessionWithEffects(
        [
            new Conditional(new FlagSet(ToyWorld.ChapterOneStarted), [new SetFlag(ToyWorld.Secret)], [new SetFlag(ToyWorld.Power)])
        ]);
        trueSession.State.Inventory.Add(ToyWorld.Letter);
        trueSession.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var falseSession = ToyWorld.CreateSessionWithEffects(
        [
            new Conditional(new FlagSet(ToyWorld.Secret), [new SetFlag(ToyWorld.BoxOpen)], [new SetFlag(ToyWorld.Power)])
        ]);
        falseSession.State.Inventory.Add(ToyWorld.Letter);
        falseSession.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        trueSession.State.Flags.ShouldContain(ToyWorld.Secret);
        trueSession.State.Flags.ShouldNotContain(ToyWorld.Power);
        falseSession.State.Flags.ShouldContain(ToyWorld.Power);
        falseSession.State.Flags.ShouldNotContain(ToyWorld.BoxOpen);
    }

    [Fact]
    public void ConditionalEffect_WhenConditionFalseAndNoElse_DoesNothing()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new Conditional(new FlagSet(ToyWorld.Secret), [new SetFlag(ToyWorld.Power)])
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        session.State.Flags.ShouldNotContain(ToyWorld.Power);
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);
    }

    [Fact]
    public void RunRuleAndRunRules_ComposeRuleEffects()
    {
        var world = ToyWorld.Create();
        var leafA = new QuestRule(
            new RuleId("rule.test.leaf.a"),
            RuleMatch.WorldDefault(),
            Effects: [new AddScore(2), new SetFlag(ToyWorld.Secret)],
            Approach: InteractionApproach.Immediate);
        var leafB = new QuestRule(
            new RuleId("rule.test.leaf.b"),
            RuleMatch.WorldDefault(),
            Effects: [new SetFlag(ToyWorld.Power)],
            Approach: InteractionApproach.Immediate);
        var compose = new QuestRule(
            new RuleId("rule.test.compose"),
            RuleMatch.ForInventoryItem(ToyWorld.Letter, verb: ToyWorld.Talk),
            Effects: [new RunRule(leafA.Id), new RunRules([leafB.Id])],
            Approach: InteractionApproach.Immediate);
        var session = new QuestSession(
            world with { Rules = [.. world.Rules, leafA, leafB, compose] },
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.Inventory.Add(ToyWorld.Letter);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Score.ShouldBe(2);
        session.State.Flags.ShouldContain(ToyWorld.Secret);
        session.State.Flags.ShouldContain(ToyWorld.Power);
    }

    [Fact]
    public void JournalState_AddAndClear_KeepsUniqueEntriesInOrder()
    {
        var journal = new JournalState();

        journal.Add(new TextKey("text.toy.journal.two"));
        journal.Add(new TextKey("text.toy.journal.one"));
        journal.Add(new TextKey("text.toy.journal.two"));
        journal.Contains(new TextKey("text.toy.journal.one")).ShouldBeTrue();
        journal.Entries.ShouldBe([new TextKey("text.toy.journal.two"), new TextKey("text.toy.journal.one")]);
        journal.Clear();

        journal.Count.ShouldBe(0);
    }

    [Fact]
    public void VisitedState_RecordsInteractedHotspots()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(ToyWorld.Look, null, new InteractionTarget.Hotspot(ToyWorld.Sign)));

        outcome.Accepted.ShouldBeTrue();
        session.State.VisitedHotspots.ShouldContain(ToyWorld.Sign);
    }

    [Fact]
    public void RestartChapter_RestoresCheckpointAndCancelsActiveSequences()
    {
        var baseWorld = ToyWorld.Create();
        var restartSequenceId = new SequenceId("sequence.test.restart");
        var restartSequence = new SequenceDefinition(
            restartSequenceId,
            SequenceScope.Scene,
            [new RestartChapterStep()]);
        var restartRule = new QuestRule(
            new RuleId("rule.test.restart"),
            RuleMatch.ForInventoryItem(ToyWorld.Letter, verb: ToyWorld.Talk),
            Effects: [new StartSequence(restartSequenceId)],
            Approach: InteractionApproach.Immediate);
        var world = baseWorld with
        {
            Sequences = [.. baseWorld.Sequences, restartSequence],
            Rules = [.. baseWorld.Rules, restartRule]
        };
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.Inventory.Add(ToyWorld.Letter);
        session.Interact(new InteractionRequest(ToyWorld.Use, null, new InteractionTarget.Hotspot(ToyWorld.Chest), Approach: InteractionApproach.Immediate));
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeTrue();
        var startOutcome = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));
        session.State.ActiveSequences.ShouldContainKey(restartSequenceId);

        var events = session.Update(TimeSpan.Zero);

        startOutcome.Accepted.ShouldBeTrue();
        events.ShouldBeEmpty();
        session.State.Chapter.ShouldBe(ToyWorld.ChapterOne);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        session.State.CurrentSpawn.ShouldBe(ToyWorld.HallStart);
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeFalse();
        session.State.Inventory.Contains(ToyWorld.Letter).ShouldBeFalse();
        session.State.Variables.GetValueOrDefault(ToyWorld.Money).ShouldBe(0);
        session.State.ActiveSequences.ShouldBeEmpty();
        session.State.ActiveDialogue.ShouldBeNull();
        session.State.Flags.ShouldContain(ToyWorld.ChapterOneStarted);
    }

    [Fact]
    public void EndChapterEffect_WhenChapterHasSuccessor_StartsNextChapter()
    {
        var session = ToyWorld.CreateSessionWithEffects([new EndChapter()]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        session.State.Chapter.ShouldBe(ToyWorld.ChapterTwo);
        session.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        session.State.CurrentSpawn.ShouldBe(ToyWorld.YardGate);
        session.State.Flags.ShouldContain(ToyWorld.ChapterTwoStarted);
    }

    [Fact]
    public void RestartChapterEffect_RestoresChapterStartCheckpoint()
    {
        var session = ToyWorld.CreateSessionWithEffects([new RestartChapter()]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Inventory.Add(ToyWorld.Key);
        session.State.Score = 17;

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        session.State.Chapter.ShouldBe(ToyWorld.ChapterOne);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        session.State.CurrentSpawn.ShouldBe(ToyWorld.HallStart);
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeFalse();
        session.State.Inventory.Contains(ToyWorld.Letter).ShouldBeFalse();
        session.State.Score.ShouldBe(0);
    }

    [Fact]
    public void RestartChapter_WhenCheckpointOmitsActorDefinition_RehydratesMissingActorFromDefinitionPlacement()
    {
        var session = ToyWorld.CreateSessionWithEffects([new RestartChapter()]);
        var save = session.CreateSave();
        var checkpoint = save.ChapterCheckpoint!;
        var actorsWithoutCat = save.Actors
            .Where(entry => entry.Key != ToyWorld.Cat)
            .ToDictionary(entry => entry.Key, entry => entry.Value);
        var checkpointActorsWithoutCat = checkpoint.Actors
            .Where(entry => entry.Key != ToyWorld.Cat)
            .ToDictionary(entry => entry.Key, entry => entry.Value);
        var saveWithoutCat = save with
        {
            Actors = actorsWithoutCat,
            ChapterCheckpoint = checkpoint with { Actors = checkpointActorsWithoutCat }
        };
        var restored = ToyWorld.CreateSessionWithEffects([new RestartChapter()]);
        restored.Restore(saveWithoutCat);
        restored.State.Actors.ShouldContainKey(ToyWorld.Cat);
        restored.State.ChapterStart!.Actors.ShouldNotContainKey(ToyWorld.Cat);
        restored.State.Inventory.Add(ToyWorld.Letter);

        var outcome = restored.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        restored.State.Actors.ShouldContainKey(ToyWorld.Cat);
        var cat = restored.State.Actors[ToyWorld.Cat];
        cat.Scene.ShouldBe(ToyWorld.Hall);
        cat.Position.ShouldBe(new ScenePoint(610, 510));
        cat.Facing.ShouldBe(Facing.Left);
        cat.Visible.ShouldBeTrue();
    }

    [Fact]
    public void DisableHotspot_WhenSceneRuntimeMissing_CreatesRuntimeAndAppliesOverride()
    {
        var session = ToyWorld.CreateSessionWithEffects([new DisableHotspot(ToyWorld.Box)]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Scenes.Remove(ToyWorld.Hall);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Scenes[ToyWorld.Hall].Hotspots[ToyWorld.Box].EnabledOverride.ShouldBe(false);
    }

    [Fact]
    public void EnableHotspot_WhenSceneRuntimeMissing_CreatesRuntimeAndAppliesOverride()
    {
        var session = ToyWorld.CreateSessionWithEffects([new EnableHotspot(ToyWorld.Disabled)]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Scenes.Remove(ToyWorld.Hall);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Scenes[ToyWorld.Hall].Hotspots[ToyWorld.Disabled].EnabledOverride.ShouldBe(true);
    }

    [Fact]
    public void HideHotspot_WhenSceneRuntimeMissing_CreatesRuntimeAndAppliesOverride()
    {
        var session = ToyWorld.CreateSessionWithEffects([new HideHotspot(ToyWorld.Chest)]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Scenes.Remove(ToyWorld.Hall);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Scenes[ToyWorld.Hall].Hotspots[ToyWorld.Chest].VisibleOverride.ShouldBe(false);
    }

    [Fact]
    public void QuestSession_DefinitionOnlyConstructor_StartsAtFirstChapter()
    {
        var session = new QuestSession(ToyWorld.Create());

        session.Status.ShouldBe(QuestStatus.Running);
        session.State.Chapter.ShouldBe(ToyWorld.ChapterOne);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        session.State.CurrentSpawn.ShouldBe(ToyWorld.HallStart);
    }

    [Fact]
    public void QuestSession_WithNoChapters_ThrowsInvalidOperationException()
    {
        var world = ToyWorld.Create() with { Chapters = [] };

        var exception = Should.Throw<InvalidOperationException>(() => new QuestSession(world));

        exception.Message.ShouldContain("no chapters");
    }

    [Fact]
    public void QuestSession_WithNoActors_ThrowsInvalidOperationException()
    {
        var world = ToyWorld.Create() with { Actors = [] };

        var exception = Should.Throw<InvalidOperationException>(() => new QuestSession(world));

        exception.Message.ShouldContain("no actors");
    }

    [Fact]
    public void QuestSession_ChapterWithoutStartSpawn_UsesFirstSceneSpawn()
    {
        var world = ToyWorld.Create();
        var chapters = world.Chapters
            .Select(chapter => chapter.Id == ToyWorld.ChapterOne
                ? chapter with { StartSpawn = null }
                : chapter)
            .ToList();

        var session = new QuestSession(
            world with { Chapters = chapters },
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        session.State.CurrentSpawn.ShouldBe(ToyWorld.HallStart);
        session.State.HeroState.Position.ShouldBe(new ScenePoint(100, 100));
    }

    [Fact]
    public void QuestSession_ActorPositionAndVisibilityFallbacks_InitializeState()
    {
        var world = ToyWorld.Create();
        var emptyScene = new SceneDefinition(
            new SceneId("scene.test.empty"),
            new TextKey("text.test.empty"),
            new SceneExtent(100, 100),
            [],
            [],
            [],
            [],
            []);
        var spawnFallbackActor = new ActorDefinition(
            new ActorId("actor.test.spawn-fallback"),
            new TextKey("text.test.actor.spawn-fallback"),
            ActorScope.Global,
            DefaultScene: ToyWorld.Hall);
        var zeroFallbackActor = new ActorDefinition(
            new ActorId("actor.test.zero-fallback"),
            new TextKey("text.test.actor.zero-fallback"),
            ActorScope.Scene,
            DefaultScene: emptyScene.Id);
        var hiddenActor = new ActorDefinition(
            new ActorId("actor.test.hidden"),
            new TextKey("text.test.actor.hidden"),
            ActorScope.Scene,
            DefaultScene: ToyWorld.Hall,
            VisibleWhen: [new FlagClear(ToyWorld.Secret), new FlagSet(ToyWorld.Secret)]);
        var shownActor = new ActorDefinition(
            new ActorId("actor.test.shown"),
            new TextKey("text.test.actor.shown"),
            ActorScope.Scene,
            DefaultScene: ToyWorld.Hall,
            VisibleWhen: [new FlagClear(ToyWorld.Secret)]);
        var actors = world.Actors
            .Select(actor => actor.Id == ToyWorld.Hero
                ? actor with { IsHero = false }
                : actor)
            .Concat([spawnFallbackActor, zeroFallbackActor, hiddenActor, shownActor])
            .ToList();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var hallWithUnknownPlacement = hall with
        {
            InitialActors =
            [
                .. hall.InitialActors ?? [],
                new ActorPlacementDefinition(new ActorId("actor.toy.missing"))
            ]
        };
        var definition = ToyWorld.ReplaceScene(
            world with
            {
                Scenes = [.. world.Scenes, emptyScene],
                Actors = actors
            },
            hallWithUnknownPlacement);

        var session = new QuestSession(
            definition,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        session.State.Hero.ShouldBe(ToyWorld.Hero);
        session.State.Actors[spawnFallbackActor.Id].Position.ShouldBe(new ScenePoint(100, 100));
        session.State.Actors[zeroFallbackActor.Id].Position.ShouldBe(ScenePoint.Zero);
        session.State.Actors[hiddenActor.Id].Visible.ShouldBeFalse();
        session.State.Actors[shownActor.Id].Visible.ShouldBeTrue();
    }

    [Fact]
    public void QuestSession_ActorPlacementWithSpawn_InitializesActorAtSpawnPosition()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var definition = ToyWorld.ReplaceScene(
            world,
            hall with
            {
                InitialActors =
                [
                    new ActorPlacementDefinition(
                        ToyWorld.Merchant,
                        Spawn: ToyWorld.HallDoor,
                        Facing: Facing.Left,
                        Visible: false)
                ]
            });

        var session = new QuestSession(
            definition,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        var merchant = session.State.Actors[ToyWorld.Merchant];
        merchant.Scene.ShouldBe(ToyWorld.Hall);
        merchant.Position.ShouldBe(new ScenePoint(700, 500));
        merchant.Facing.ShouldBe(Facing.Left);
        merchant.Visible.ShouldBeFalse();
    }

    [Fact]
    public void RestartChapter_RestoresCheckpointJournalVariablesAndInventory()
    {
        var session = ToyWorld.CreateSessionWithEffects([new RestartChapter()]);
        session.State.ChapterStart.ShouldNotBeNull();
        session.State.ChapterStart!.Journal.Add(new TextKey("text.toy.journal.checkpoint"));
        session.State.ChapterStart.Variables[ToyWorld.Money] = 7;
        session.State.ChapterStart.Inventory[ToyWorld.Coin] = 2;
        session.State.Journal.Add(new TextKey("text.toy.journal.current"));
        session.State.Variables[ToyWorld.Money] = 99;
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        session.State.Journal.Entries.ShouldBe([new TextKey("text.toy.journal.checkpoint")]);
        session.State.Variables[ToyWorld.Money].ShouldBe(7);
        session.State.Inventory.Count(ToyWorld.Coin).ShouldBe(2);
        session.State.Inventory.Contains(ToyWorld.Letter).ShouldBeFalse();
    }

    [Fact]
    public void RestartChapter_WithoutCheckpoint_DoesNothing()
    {
        var session = ToyWorld.CreateSessionWithEffects([new RestartChapter()]);
        session.State.ChapterStart = null;
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.ShouldBeEmpty();
        session.Status.ShouldBe(QuestStatus.Running);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        session.State.Inventory.Contains(ToyWorld.Letter).ShouldBeTrue();
    }

    [Fact]
    public void RestartChapter_FromDifferentScene_EmitsSceneChangedEvent()
    {
        var session = ToyWorld.CreateSessionWithEffects([new RestartChapter()]);
        session.EnterScene(ToyWorld.Yard, ToyWorld.YardGate);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        var sceneChanged = outcome.Events.OfType<SceneChangedEvent>().ShouldHaveSingleItem();
        sceneChanged.From.ShouldBe(ToyWorld.Yard);
        sceneChanged.To.ShouldBe(ToyWorld.Hall);
        sceneChanged.Spawn.ShouldBe(ToyWorld.HallStart);
        sceneChanged.Style.ShouldBe(SceneTransitionStyle.Instant);
        sceneChanged.Cause.ShouldBe(SceneNavigationCause.Restart);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        session.Status.ShouldBe(QuestStatus.Running);
    }
  
    [Fact]
    public void RestartChapter_WhenCheckpointSceneIsMissingFromDefinition_FallsBackToHeroPositionEntry()
    {
        var session = ToyWorld.CreateSessionWithEffects([new RestartChapter()]);
        var missingScene = new SceneId("scene.toy.missing");
        var checkpoint = session.State.ChapterStart!;
        session.State.ChapterStart = new ChapterCheckpoint
        {
            Chapter = checkpoint.Chapter,
            Scene = missingScene,
            Spawn = ToyWorld.HallDoor,
            Hero = checkpoint.Hero,
            Flags = checkpoint.Flags,
            Variables = checkpoint.Variables,
            Inventory = checkpoint.Inventory,
            InventoryVariables = checkpoint.InventoryVariables,
            Actors = checkpoint.Actors,
            Scenes = checkpoint.Scenes,
            VisitedScenes = checkpoint.VisitedScenes,
            VisitedHotspots = checkpoint.VisitedHotspots,
            Score = checkpoint.Score,
            Journal = checkpoint.Journal
        };
        session.EnterScene(ToyWorld.Yard, ToyWorld.YardGate);
        var previousPosition = session.State.HeroState.Position;
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        var expectedEntry = new SceneEntry(SceneEdge.Left, new ScenePoint(100, 100));
        var sceneChanged = outcome.Events.OfType<SceneChangedEvent>().ShouldHaveSingleItem();
        sceneChanged.From.ShouldBe(ToyWorld.Yard);
        sceneChanged.To.ShouldBe(missingScene);
        sceneChanged.Spawn.ShouldBe(ToyWorld.HallDoor);
        sceneChanged.Cause.ShouldBe(SceneNavigationCause.Restart);
        sceneChanged.Entry.ShouldBe(expectedEntry);
        session.State.HeroState.Entry.ShouldBe(expectedEntry);
        session.State.HeroState.LastSceneTransition.ShouldBe(new SceneTransition(
            ToyWorld.Yard,
            previousPosition,
            missingScene,
            expectedEntry));
    }

    [Fact]
    public void RestartChapter_FromDifferentScene_RecordsEntryFromRestoredHeroPosition()
    {
        var baseWorld = ToyWorld.Create();
        var hall = baseWorld.FindScene(ToyWorld.Hall)!;
        var spawns = hall.SpawnPoints
            .Select(spawn => spawn.Id == ToyWorld.HallStart
                ? spawn with { EntryEdge = SceneEdge.Bottom }
                : spawn)
            .ToList();
        var world = ToyWorld.ReplaceScene(baseWorld, hall with { SpawnPoints = spawns });
        world = world with
        {
            Chapters = world.Chapters
                .Select(chapter => chapter.Id == ToyWorld.ChapterOne
                    ? chapter with
                    {
                        StartEffects =
                        [
                            .. chapter.StartEffects ?? [],
                            new PlaceActor(
                                ToyWorld.Hero,
                                ToyWorld.Hall,
                                new ScenePoint(300, 200),
                                Facing.Right)
                        ]
                    }
                    : chapter)
                .ToList(),
            Rules =
            [
                .. world.Rules,
                new QuestRule(
                    new RuleId("rule.test.restart.entry"),
                    RuleMatch.ForInventoryItem(ToyWorld.Letter, verb: ToyWorld.Talk),
                    Effects: [new RestartChapter()],
                    Approach: InteractionApproach.Immediate)
            ]
        };
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.HeroState.Position.ShouldBe(new ScenePoint(300, 200));
        session.State.Inventory.Add(ToyWorld.Letter);
        session.EnterScene(ToyWorld.Yard, ToyWorld.YardGate);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var expectedEntry = new SceneEntry(SceneEdge.Bottom, new ScenePoint(300, 200));
        var sceneChanged = outcome.Events.OfType<SceneChangedEvent>().ShouldHaveSingleItem();
        sceneChanged.Entry.ShouldBe(expectedEntry);
        session.State.HeroState.Entry.ShouldBe(expectedEntry);
        session.State.HeroState.LastSceneTransition.ShouldNotBeNull();
        session.State.HeroState.LastSceneTransition!.Value.Entry.ShouldBe(expectedEntry);
        session.State.HeroState.SceneTransitions.ShouldBe(
            [session.State.HeroState.LastSceneTransition!.Value]);
        var save = session.CreateSave();
        var restored = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        var restoredResult = restored.TryRestore(save, out var error);

        restoredResult.ShouldBeTrue();
        error.ShouldBeNull();
    }

    [Fact]
    public void RestartChapter_WhenCheckpointSceneIsMissingFromDefinition_EmitsLeftEntryAtRestoredHeroPosition()
    {
        var session = ToyWorld.CreateSessionWithEffects([new RestartChapter()]);
        var heroPosition = session.State.HeroState.Position;
        var missingScene = new SceneId("scene.toy.missing");
        var checkpoint = session.State.ChapterStart!;
        session.State.ChapterStart = new ChapterCheckpoint
        {
            Chapter = checkpoint.Chapter,
            Scene = missingScene,
            Spawn = checkpoint.Spawn,
            Hero = checkpoint.Hero,
            Flags = checkpoint.Flags,
            Variables = checkpoint.Variables,
            Inventory = checkpoint.Inventory,
            InventoryVariables = checkpoint.InventoryVariables,
            Actors = checkpoint.Actors,
            Scenes = checkpoint.Scenes,
            VisitedScenes = checkpoint.VisitedScenes,
            VisitedHotspots = checkpoint.VisitedHotspots,
            Score = checkpoint.Score,
            Journal = checkpoint.Journal
        };
        session.EnterScene(ToyWorld.Yard, ToyWorld.YardGate);
        var previousPosition = session.State.HeroState.Position;
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        var expectedEntry = new SceneEntry(SceneEdge.Left, heroPosition);
        var sceneChanged = outcome.Events.OfType<SceneChangedEvent>().ShouldHaveSingleItem();
        sceneChanged.From.ShouldBe(ToyWorld.Yard);
        sceneChanged.To.ShouldBe(missingScene);
        sceneChanged.Spawn.ShouldBe(ToyWorld.HallStart);
        sceneChanged.Cause.ShouldBe(SceneNavigationCause.Restart);
        sceneChanged.Entry.ShouldBe(expectedEntry);
        session.State.CurrentScene.ShouldBe(missingScene);
        session.State.HeroState.Entry.ShouldBe(expectedEntry);
        session.State.HeroState.LastSceneTransition.ShouldBe(new SceneTransition(
            ToyWorld.Yard,
            previousPosition,
            missingScene,
            expectedEntry));
    }

    [Fact]
    public void StartChapter_WhenGameEndedOrChapterMissing_DoesNotChangeChapter()
    {
        var endedSession = ToyWorld.CreateSessionWithEffects(
        [
            new EndGame(ToyWorld.SuccessEnding),
            new StartChapter(ToyWorld.ChapterTwo)
        ]);
        endedSession.State.Inventory.Add(ToyWorld.Letter);
        endedSession.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var missingSession = ToyWorld.CreateSessionWithEffects(
            [new StartChapter(new ChapterId("chapter.toy.missing"))]);
        missingSession.State.Inventory.Add(ToyWorld.Letter);
        missingSession.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        endedSession.Status.ShouldBe(QuestStatus.Ended);
        endedSession.State.Chapter.ShouldBe(ToyWorld.ChapterOne);
        endedSession.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        missingSession.Status.ShouldBe(QuestStatus.Running);
        missingSession.State.Chapter.ShouldBe(ToyWorld.ChapterOne);
        missingSession.State.CurrentScene.ShouldBe(ToyWorld.Hall);
    }

    [Fact]
    public void StartSequence_WhenGameEndedOrSequenceMissing_IsIgnored()
    {
        var endedSession = ToyWorld.CreateSessionWithEffects(
        [
            new EndGame(ToyWorld.SuccessEnding),
            new StartSequence(ToyWorld.IntroSequence)
        ]);
        endedSession.State.Inventory.Add(ToyWorld.Letter);
        endedSession.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var missingSession = ToyWorld.CreateSessionWithEffects(
            [new StartSequence(new SequenceId("sequence.toy.missing"))]);
        missingSession.State.Inventory.Add(ToyWorld.Letter);
        var outcome = missingSession.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        endedSession.State.ActiveSequences.ShouldBeEmpty();
        outcome.Accepted.ShouldBeTrue();
        missingSession.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void RunRule_WhenRuleMissingOrConditionFalse_DoesNotApplyEffects()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new RunRule(new RuleId("rule.toy.missing")),
            new RunRule(ToyWorld.RuleBoxOpen)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.ShouldBeEmpty();
        session.State.Flags.ShouldNotContain(ToyWorld.BoxOpen);
    }

    [Fact]
    public void HotspotOverrides_TakePrecedenceOverVisibilityAndEnabledConditions()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new HideHotspot(ToyWorld.Chest),
            new ShowHotspot(ToyWorld.Hidden),
            new EnableHotspot(ToyWorld.Disabled),
            new DisableHotspot(ToyWorld.Box)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var hidden = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Chest),
            Approach: InteractionApproach.Immediate));
        var shown = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Hidden),
            Approach: InteractionApproach.Immediate));
        var enabled = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Disabled),
            Approach: InteractionApproach.Immediate));
        var disabled = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Box),
            Approach: InteractionApproach.Immediate));

        hidden.RejectionReason.ShouldBe("hotspot is hidden");
        shown.Accepted.ShouldBeTrue();
        enabled.Accepted.ShouldBeTrue();
        disabled.RejectionReason.ShouldBe("hotspot is disabled");
    }

    [Fact]
    public void QuestState_NewSession_StartsWithNoQuickItem()
    {
        var session = ToyWorld.CreateSession();

        session.State.QuickItemId.ShouldBeNull();
    }

    [Fact]
    public void QuestState_RecordQuickItem_RequiresOwnedItem()
    {
        var session = ToyWorld.CreateSession();

        session.State.RecordQuickItem(ToyWorld.Coin).ShouldBeFalse();
        session.State.QuickItemId.ShouldBeNull();
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.RecordQuickItem(ToyWorld.Coin).ShouldBeTrue();

        session.State.QuickItemId.ShouldBe(ToyWorld.Coin);
    }

    [Fact]
    public void RemoveItem_WhenQuickItemStillOwned_KeepsQuickItem()
    {
        var session = ToyWorld.CreateSessionWithEffects([new RemoveItem(ToyWorld.Coin)]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Inventory.Add(ToyWorld.Coin, 2);
        session.State.RecordQuickItem(ToyWorld.Coin);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Inventory.Count(ToyWorld.Coin).ShouldBe(1);
        session.State.QuickItemId.ShouldBe(ToyWorld.Coin);
    }

    [Fact]
    public void RemoveItem_WhenQuickItemRemoved_ClearsQuickItem()
    {
        var session = ToyWorld.CreateSessionWithEffects([new RemoveItem(ToyWorld.Coin)]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.RecordQuickItem(ToyWorld.Coin);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Inventory.Contains(ToyWorld.Coin).ShouldBeFalse();
        session.State.QuickItemId.ShouldBeNull();
    }

    [Fact]
    public void SetItemCount_WhenQuickItemCountBecomesZero_ClearsQuickItem()
    {
        var session = ToyWorld.CreateSessionWithEffects([new SetItemCount(ToyWorld.Coin, 0)]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.RecordQuickItem(ToyWorld.Coin);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Inventory.Contains(ToyWorld.Coin).ShouldBeFalse();
        session.State.QuickItemId.ShouldBeNull();
    }

    [Fact]
    public void TransformItem_WhenQuickItemIsSource_ClearsQuickItem()
    {
        var session = ToyWorld.CreateSessionWithEffects(
            [new TransformItem(ToyWorld.RawSausage, ToyWorld.CookedSausage)]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Inventory.Add(ToyWorld.RawSausage);
        session.State.RecordQuickItem(ToyWorld.RawSausage);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Inventory.Contains(ToyWorld.RawSausage).ShouldBeFalse();
        session.State.Inventory.Contains(ToyWorld.CookedSausage).ShouldBeTrue();
        session.State.QuickItemId.ShouldBeNull();
    }

    [Fact]
    public void InventoryClear_WhenQuickItemPresent_ClearsQuickItem()
    {
        var session = ToyWorld.CreateSession();
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.RecordQuickItem(ToyWorld.Coin);

        session.State.Inventory.Clear();

        session.State.Inventory.Items.ShouldBeEmpty();
        session.State.QuickItemId.ShouldBeNull();
    }

    [Fact]
    public void RestartChapter_WhenQuickItemLeavesInventory_ClearsQuickItem()
    {
        var session = ToyWorld.CreateSessionWithEffects([new RestartChapter()]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.RecordQuickItem(ToyWorld.Coin);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Inventory.Contains(ToyWorld.Coin).ShouldBeFalse();
        session.State.QuickItemId.ShouldBeNull();
    }

    [Fact]
    public void ItemVariables_EffectsAndConditions_ReadAndUpdateOwnedItemState()
    {
        var variable = new VariableId("variable.toy.item.charge");
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new GiveItem(ToyWorld.Coin),
            new SetItemVariable(ToyWorld.Coin, variable, 150),
            new AddItemVariable(ToyWorld.Coin, variable, -20)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Inventory.GetVariable(ToyWorld.Coin, variable).ShouldBe(130);
        session.State.GetVariable(new VariableReference(variable, ToyWorld.Coin)).ShouldBe(130);
        QuestConditionEvaluator.Evaluate(
            session.Definition,
            session.State,
            new ItemVariableEquals(ToyWorld.Coin, variable, 130)).ShouldBeTrue();
        QuestConditionEvaluator.Evaluate(
            session.Definition,
            session.State,
            new ItemVariableAtLeast(ToyWorld.Coin, variable, 131)).ShouldBeFalse();
        QuestConditionEvaluator.Evaluate(
            session.Definition,
            session.State,
            new ItemVariableAtMost(ToyWorld.Coin, variable, 130)).ShouldBeTrue();
    }

    [Fact]
    public void RestartChapter_RestoresItemVariables()
    {
        var variable = new VariableId("variable.toy.item.charge");
        var session = ToyWorld.CreateSessionWithEffects([new RestartChapter()]);
        session.State.ChapterStart.ShouldNotBeNull();
        session.State.ChapterStart!.Inventory[ToyWorld.Coin] = 1;
        session.State.ChapterStart.InventoryVariables[ToyWorld.Coin] = new Dictionary<VariableId, int>
        {
            [variable] = 150
        };
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.Inventory.SetVariable(ToyWorld.Coin, variable, 40);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Inventory.GetVariable(ToyWorld.Coin, variable).ShouldBe(150);
    }

    [Fact]
    public void RestartChapter_WhenQuickItemStillOwned_KeepsQuickItem()
    {
        var session = ToyWorld.CreateSessionWithEffects([new RestartChapter()]);
        session.State.ChapterStart.ShouldNotBeNull();
        session.State.ChapterStart!.Inventory[ToyWorld.Coin] = 1;
        session.State.Inventory.Add(ToyWorld.Letter);
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.RecordQuickItem(ToyWorld.Coin);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        session.State.Inventory.Contains(ToyWorld.Coin).ShouldBeTrue();
        session.State.QuickItemId.ShouldBe(ToyWorld.Coin);
    }

    [Fact]
    public void QuestState_WithProvidedInventory_SubscribesToQuickItemRemoval()
    {
        var inventory = new InventoryState();
        inventory.Add(ToyWorld.Coin);
        var state = new QuestState
        {
            WorldId = ToyWorld.WorldId,
            WorldVersion = ToyWorld.FormatVersion,
            Hero = ToyWorld.Hero,
            Inventory = inventory
        };
        state.RecordQuickItem(ToyWorld.Coin).ShouldBeTrue();

        inventory.Remove(ToyWorld.Coin).ShouldBeTrue();

        state.Inventory.ShouldBeSameAs(inventory);
        state.QuickItemId.ShouldBeNull();
    }

    [Fact]
    public void QuestState_WithNullInventory_ThrowsArgumentNullException()
    {
        var exception = Should.Throw<ArgumentNullException>(() => new QuestState
        {
            WorldId = ToyWorld.WorldId,
            WorldVersion = ToyWorld.FormatVersion,
            Hero = ToyWorld.Hero,
            Inventory = null!
        });

        exception.ParamName.ShouldBe("value");
    }
}
