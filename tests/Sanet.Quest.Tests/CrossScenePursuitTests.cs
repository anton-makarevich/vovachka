using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class CrossScenePursuitTests
{
    [Theory]
    [InlineData(10.0)]
    [InlineData(500.0)]
    public void Sequence_PursueActor_CrossScene_UsesRemainingDistanceOverPursuerSpeed(double targetSpeed)
    {
        var sequenceId = new SequenceId($"sequence.test.crossscene.delay.{targetSpeed}");
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            heroSpeed: targetSpeed);
        StartPursuit(session);

        var midEvents = session.Update(TimeSpan.FromSeconds(4.9));

        var guide = session.State.Actors[ToyWorld.Guide];
        midEvents.OfType<PlaceActorEvent>().ShouldBeEmpty();
        guide.Scene.ShouldBe(ToyWorld.Hall);
        guide.PursuitState.ShouldNotBeNull();
        guide.PursuitState!.RemainingDistance.ShouldBe(3, 0.001);

        var arrivalEvents = session.Update(TimeSpan.FromSeconds(0.1));

        var placed = arrivalEvents.OfType<PlaceActorEvent>()
            .ShouldHaveSingleItem();
        placed.Actor.ShouldBe(ToyWorld.Guide);
        placed.Scene.ShouldBe(ToyWorld.Yard);
        placed.Point.ShouldBe(new ScenePoint(100, 100));
        guide.Scene.ShouldBe(ToyWorld.Yard);
        guide.Position.ShouldBe(new ScenePoint(100, 100));
        guide.PursuitState.ShouldBeNull();
    }

    [Fact]
    public void Sequence_PursueActor_CrossScene_EntersAtTargetEntryRegardlessOfTargetPosition()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.entry");
        var session = CreatePursuitSession(sequenceId, SequenceScope.Global, guideSpeed: 30);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        session.State.HeroState.Position = new ScenePoint(850, 500);

        var events = session.Update(TimeSpan.FromSeconds(5));

        var guide = session.State.Actors[ToyWorld.Guide];
        var placed = events.OfType<PlaceActorEvent>().ShouldHaveSingleItem();
        placed.Point.ShouldBe(new ScenePoint(100, 100));
        guide.Scene.ShouldBe(ToyWorld.Yard);
        guide.Position.ShouldBe(new ScenePoint(100, 100));
        guide.Entry.ShouldBe(new SceneEntry(SceneEdge.Left, new ScenePoint(100, 100)));
    }

    [Fact]
    public void Sequence_PursueActor_CrossScene_UsesExplicitDestinationSpawnEntryEdge()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.explicit-entry");
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            customize: world =>
            {
                var yard = world.FindScene(ToyWorld.Yard)!;
                var spawns = yard.SpawnPoints
                    .Select(spawn => spawn.Id == ToyWorld.YardGate
                        ? spawn with { EntryEdge = SceneEdge.Bottom }
                        : spawn)
                    .ToList();
                return ToyWorld.ReplaceScene(world, yard with { SpawnPoints = spawns });
            });
        StartPursuit(session);
        session.Update(TimeSpan.Zero);

        var events = session.Update(TimeSpan.FromSeconds(5));

        var guide = session.State.Actors[ToyWorld.Guide];
        var placed = events.OfType<PlaceActorEvent>().ShouldHaveSingleItem();
        placed.Point.ShouldBe(new ScenePoint(100, 100));
        guide.LastSceneTransition!.Value.Entry.ShouldBe(
            new SceneEntry(SceneEdge.Bottom, new ScenePoint(100, 100)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Sequence_PursueActor_CrossScene_IsDeterministicAcrossUpdateSlices(int mode)
    {
        var sequenceId = new SequenceId($"sequence.test.crossscene.determinism.{mode}");
        var session = CreatePursuitSession(sequenceId, SequenceScope.Global, guideSpeed: 30);
        StartPursuit(session);
        session.State.HeroState.Position = new ScenePoint(850, 100);
        session.Update(TimeSpan.Zero);

        if (mode == 0)
        {
            session.Update(TimeSpan.FromSeconds(6));
        }
        else
        {
            for (var index = 0; index < 6; index++)
            {
                session.Update(TimeSpan.FromSeconds(1));
                if (mode == 2)
                {
                    session.Update(TimeSpan.Zero);
                }
            }
        }

        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Scene.ShouldBe(ToyWorld.Yard);
        guide.Position.X.ShouldBe(130, 0.001);
        guide.Position.Y.ShouldBe(100, 0.001);
        guide.MovementTarget.ShouldBe(new ScenePoint(850, 100));
    }

    [Fact]
    public void Sequence_PursueActor_CrossScene_MovesOnOldSceneWithoutStaleTarget()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.old-scene");
        var session = CreatePursuitSession(sequenceId, SequenceScope.Global, guideSpeed: 30);
        var startEvents = StartPursuit(session);
        var guide = session.State.Actors[ToyWorld.Guide];
        startEvents.OfType<MoveActorEvent>().ShouldContain(item =>
            item.Actor == ToyWorld.Guide && item.Target == new ScenePoint(250, 100));
        guide.MovementTarget.ShouldBeNull();
        session.Update(TimeSpan.Zero);

        var handoffEvents = session.Update(TimeSpan.FromSeconds(2));

        handoffEvents.OfType<MoveActorEvent>().ShouldBeEmpty();
        guide.Scene.ShouldBe(ToyWorld.Hall);
        guide.Position.X.ShouldBe(160, 0.001);
        guide.MovementTarget.ShouldBeNull();
        guide.PursuitState.ShouldNotBeNull();
        guide.PursuitState!.ExitPoint.ShouldBe(new ScenePoint(250, 100));
        guide.PursuitState.RemainingDistance.ShouldBe(90, 0.001);

        var completionEvents = session.Update(TimeSpan.FromSeconds(3));

        completionEvents.OfType<PlaceActorEvent>().ShouldContain(item => item.Actor == ToyWorld.Guide);
        guide.Scene.ShouldBe(ToyWorld.Yard);
        guide.Position.ShouldBe(new ScenePoint(100, 100));
        guide.PursuitState.ShouldBeNull();
        guide.MovementTarget.ShouldBeNull();
    }

    [Fact]
    public void Sequence_PursueActor_WhenTargetReturnsToScene_CancelsHandoffWithoutTeleport()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.return");
        var returnId = new SequenceId("sequence.test.crossscene.return.trigger");
        var returnSequence = new SequenceDefinition(
            returnId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(2)),
                new ChangeSceneStep(ToyWorld.Hall, ToyWorld.HallStart)
            ]);
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            extraSequences: [returnSequence],
            extraStartEffects: [new StartSequence(returnId)]);
        StartPursuit(session);
        session.Update(TimeSpan.FromSeconds(2));
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Position.X.ShouldBe(160, 0.001);

        var events = session.Update(TimeSpan.Zero);

        guide.PursuitState.ShouldBeNull();
        guide.Scene.ShouldBe(ToyWorld.Hall);
        guide.Position.X.ShouldBe(160, 0.001);
        guide.MovementTarget.ShouldBe(new ScenePoint(100, 100));
        events.OfType<MoveActorEvent>().ShouldContain(item =>
            item.Actor == ToyWorld.Guide && item.Target == new ScenePoint(100, 100));

        session.Update(TimeSpan.FromSeconds(1));
        guide.Position.X.ShouldBe(130, 0.001);
    }

    [Fact]
    public void Sequence_PursueActor_WhenTargetChangesSceneAgain_EntersIntermediateSceneThenContinues()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.second-transition");
        var secondTransitionId = new SequenceId("sequence.test.crossscene.second-transition.trigger");
        var secondTransition = new SequenceDefinition(
            secondTransitionId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(2)),
                new PlaceActorStep(ToyWorld.Hero, ToyWorld.Yard, new ScenePoint(500, 100), Facing.Left, true),
                new ChangeSceneStep(ToyWorld.Cellar, ToyWorld.CellarEntry)
            ]);
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            extraSequences: [secondTransition],
            extraStartEffects: [new StartSequence(secondTransitionId)]);
        StartPursuit(session);
        session.Update(TimeSpan.FromSeconds(2));
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Position.X.ShouldBe(160, 0.001);

        var intermediateEvents = session.Update(TimeSpan.FromSeconds(3));

        intermediateEvents.OfType<PlaceActorEvent>().ShouldContain(item =>
            item.Actor == ToyWorld.Guide && item.Scene == ToyWorld.Yard);
        guide.Scene.ShouldBe(ToyWorld.Yard);
        guide.Position.ShouldBe(new ScenePoint(100, 100));
        guide.PursuitState.ShouldNotBeNull();
        guide.PursuitState!.TargetScene.ShouldBe(ToyWorld.Cellar);
        guide.PursuitState.FromScene.ShouldBe(ToyWorld.Yard);
        guide.PursuitState.ExitPoint.ShouldBe(new ScenePoint(500, 100));
        guide.PursuitState.RemainingDistance.ShouldBe(400, 0.001);

        session.Update(TimeSpan.FromSeconds(400.0 / 30.0));

        guide.Scene.ShouldBe(ToyWorld.Cellar);
        guide.Position.ShouldBe(new ScenePoint(100, 100));
        guide.PursuitState.ShouldBeNull();
        guide.LastSceneTransition.ShouldBe(new SceneTransition(
            ToyWorld.Yard,
            new ScenePoint(500, 100),
            ToyWorld.Cellar,
            new SceneEntry(SceneEdge.Left, new ScenePoint(100, 100))));
    }

    [Fact]
    public void Sequence_PursueActor_GenericTarget_ActorChasesNonHeroAcrossScenes()
    {
        var chaseId = new SequenceId("sequence.test.generic.chase");
        var placeId = new SequenceId("sequence.test.generic.place");
        var chase = new SequenceDefinition(
            chaseId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Hall, new ScenePoint(100, 100), Facing.Right),
                    new PlaceActor(ToyWorld.Cat, ToyWorld.Hall, new ScenePoint(300, 100), Facing.Left)
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Cat, 20, [new SetFlag(ToyWorld.Secret)])
            ]);
        var place = new SequenceDefinition(
            placeId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.Zero),
                new PlaceActorStep(
                    ToyWorld.Cat,
                    ToyWorld.Yard,
                    new ScenePoint(800, 500),
                    Facing.Left,
                    true,
                    SceneEdge.Bottom)
            ]);
        var session = CreateSession(
            WorldWithSpeeds(30),
            [chase, place],
            [new StartSequence(chaseId), new StartSequence(placeId)]);
        StartPursuit(session);
        var cat = session.State.Actors[ToyWorld.Cat];
        var guide = session.State.Actors[ToyWorld.Guide];
        var expectedEntry = new SceneEntry(SceneEdge.Bottom, new ScenePoint(800, 500));
        cat.LastSceneTransition.ShouldBe(new SceneTransition(
            ToyWorld.Hall,
            new ScenePoint(300, 100),
            ToyWorld.Yard,
            expectedEntry));
        guide.PursuitState.ShouldBeNull();

        var events = session.Update(TimeSpan.FromSeconds(200.0 / 30.0));

        events.OfType<PlaceActorEvent>().ShouldContain(item =>
            item.Actor == ToyWorld.Guide && item.Scene == ToyWorld.Yard && item.Point == new ScenePoint(800, 500));
        guide.Scene.ShouldBe(ToyWorld.Yard);
        guide.Position.ShouldBe(new ScenePoint(800, 500));
        guide.LastSceneTransition.ShouldBe(new SceneTransition(
            ToyWorld.Hall,
            new ScenePoint(300, 100),
            ToyWorld.Yard,
            expectedEntry));
        guide.PursuitState.ShouldBeNull();
        session.State.Flags.ShouldContain(ToyWorld.Secret);
    }

    [Fact]
    public void Sequence_PursueActor_CrossScene_DoesNotCaptureUntilHandoffCompletes()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.capture");
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            captureDistance: 100,
            captureEffects: [new SetFlag(ToyWorld.Secret)]);
        StartPursuit(session);

        session.Update(TimeSpan.Zero);
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);

        session.Update(TimeSpan.FromSeconds(4.9));
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);

        session.Update(TimeSpan.FromSeconds(0.1));
        session.State.Flags.ShouldContain(ToyWorld.Secret);
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_PursueActor_CrossScene_ClipsExitPointToWalkableArea()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.clipped-exit");
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 50,
            pursuerStart: new ScenePoint(200, 460),
            targetStart: new ScenePoint(500, 460));
        StartPursuit(session);
        session.Update(TimeSpan.Zero);

        var guide = session.State.Actors[ToyWorld.Guide];
        guide.PursuitState.ShouldNotBeNull();
        guide.PursuitState!.ExitPoint.X.ShouldBe(300, 0.01);
        guide.PursuitState.ExitPoint.Y.ShouldBe(460, 0.01);
        guide.PursuitState.RemainingDistance.ShouldBe(100, 0.01);

        var midEvents = session.Update(TimeSpan.FromSeconds(1.9));

        midEvents.OfType<PlaceActorEvent>().ShouldBeEmpty();
        guide.Scene.ShouldBe(ToyWorld.Hall);
        guide.PursuitState.ShouldNotBeNull();
        guide.PursuitState!.RemainingDistance.ShouldBe(5, 0.01);

        session.Update(TimeSpan.FromSeconds(0.1));
        guide.Scene.ShouldBe(ToyWorld.Yard);
        guide.Position.ShouldBe(new ScenePoint(100, 100));
    }

    [Fact]
    public void Sequence_PursueActor_StopAllSequences_ClearsHandoffState()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.stop-all");
        var stopId = new SequenceId("sequence.test.crossscene.stop-all.trigger");
        var stopSequence = new SequenceDefinition(
            stopId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(1)),
                new ApplyEffectsStep([new StopAllSequences()])
            ]);
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            extraSequences: [stopSequence],
            extraStartEffects: [new StartSequence(stopId)]);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.PursuitState.ShouldNotBeNull();

        session.Update(TimeSpan.FromSeconds(1));

        guide.PursuitState.ShouldBeNull();
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_PursueActor_PlaceActorOnPursuer_ClearsHandoffState()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.place-clear");
        var placeId = new SequenceId("sequence.test.crossscene.place-clear.trigger");
        var placeSequence = new SequenceDefinition(
            placeId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(1)),
                new PlaceActorStep(ToyWorld.Guide, ToyWorld.Hall, new ScenePoint(600, 100), Facing.Left, true)
            ]);
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            extraSequences: [placeSequence],
            extraStartEffects: [new StartSequence(placeId)]);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.PursuitState.ShouldNotBeNull();

        session.Update(TimeSpan.FromSeconds(1));

        guide.PursuitState.ShouldBeNull();
        guide.Position.ShouldBe(new ScenePoint(600, 100));
        guide.MovementTarget.ShouldBeNull();
    }

    [Fact]
    public void Sequence_PursueActor_MoveActorOnPursuer_ClearsHandoffState()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.move-clear");
        var moveId = new SequenceId("sequence.test.crossscene.move-clear.trigger");
        var moveSequence = new SequenceDefinition(
            moveId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(1)),
                new ApplyEffectsStep([new MoveActor(ToyWorld.Guide, new ScenePoint(600, 100))])
            ]);
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            extraSequences: [moveSequence],
            extraStartEffects: [new StartSequence(moveId)]);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.PursuitState.ShouldNotBeNull();

        session.Update(TimeSpan.FromSeconds(1));

        guide.PursuitState.ShouldBeNull();
        guide.MovementTarget.ShouldBe(new ScenePoint(600, 100));
    }

    [Fact]
    public void Sequence_PursueActor_OverwriteSequenceWithSameId_ClearsHandoffState()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.overwrite");
        var overwriteId = new SequenceId("sequence.test.crossscene.overwrite.trigger");
        var overwriteSequence = new SequenceDefinition(
            overwriteId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(1)),
                new ApplyEffectsStep([new StartSequence(sequenceId)])
            ]);
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            extraSequences: [overwriteSequence],
            extraStartEffects: [new StartSequence(overwriteId)]);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.PursuitState.ShouldNotBeNull();

        session.Update(TimeSpan.FromSeconds(1));

        guide.PursuitState.ShouldBeNull();
        session.State.ActiveSequences[sequenceId].StepIndex.ShouldBe(0);
    }

    [Fact]
    public void Sequence_PursueActor_SceneScopedSequence_CancelsOnSceneChange()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.scene-scope");
        var session = CreatePursuitSession(sequenceId, SequenceScope.Scene, guideSpeed: 30);
        StartPursuit(session);

        var guide = session.State.Actors[ToyWorld.Guide];
        session.State.ActiveSequences.ShouldNotContainKey(sequenceId);
        guide.PursuitState.ShouldBeNull();
        guide.MovementTarget.ShouldBeNull();
        var events = session.Update(TimeSpan.FromSeconds(5));
        events.OfType<PlaceActorEvent>().ShouldBeEmpty();
        guide.Scene.ShouldBe(ToyWorld.Hall);
    }

    [Theory]
    [InlineData(SequenceScope.Global)]
    [InlineData(SequenceScope.Chapter)]
    public void Sequence_PursueActor_NonSceneScope_SurvivesSceneChangeAndCompletesHandoff(
        SequenceScope scope)
    {
        var sequenceId = new SequenceId($"sequence.test.crossscene.survive.{scope}");
        var session = CreatePursuitSession(sequenceId, scope, guideSpeed: 30);
        StartPursuit(session);
        session.State.ActiveSequences.ShouldContainKey(sequenceId);

        var events = session.Update(TimeSpan.FromSeconds(5));

        events.OfType<PlaceActorEvent>().ShouldContain(item => item.Actor == ToyWorld.Guide);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Scene.ShouldBe(ToyWorld.Yard);
        guide.Position.ShouldBe(new ScenePoint(100, 100));
        guide.PursuitState.ShouldBeNull();
    }

    [Fact]
    public void CreateSave_MidHandoff_RoundTripsPursuitAndTransitions()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.persist");
        var session = CreatePursuitSession(sequenceId, SequenceScope.Global, guideSpeed: 30);
        StartPursuit(session);
        session.State.HeroState.Position = new ScenePoint(500, 100);
        session.Update(TimeSpan.FromSeconds(2));
        var expectedEntry = new SceneEntry(SceneEdge.Left, new ScenePoint(100, 100));
        var expectedHeroTransition = new SceneTransition(
            ToyWorld.Hall,
            new ScenePoint(250, 100),
            ToyWorld.Yard,
            expectedEntry);

        var save = session.CreateSave();

        save.Hero.ShouldNotBeNull();
        save.Hero!.LastSceneTransition.ShouldBe(expectedHeroTransition);
        save.Hero.SceneTransitions.ShouldBe([expectedHeroTransition]);
        save.Hero.Entry.ShouldBe(expectedEntry);
        save.Actors.ShouldContainKey(ToyWorld.Guide);
        var savedGuide = save.Actors[ToyWorld.Guide];
        savedGuide.Entry.ShouldBe(new SceneEntry(SceneEdge.Left, new ScenePoint(100, 100)));
        savedGuide.LastSceneTransition.ShouldNotBeNull();
        savedGuide.PursuitState.ShouldNotBeNull();
        savedGuide.PursuitState!.OwnerSequence.ShouldBe(sequenceId);
        savedGuide.PursuitState.OwnerStepIndex.ShouldBe(1);
        savedGuide.PursuitState.Target.ShouldBe(ToyWorld.Hero);
        savedGuide.PursuitState.TargetScene.ShouldBe(ToyWorld.Yard);
        savedGuide.PursuitState.TargetEntry.ShouldBe(expectedEntry);
        savedGuide.PursuitState.FromScene.ShouldBe(ToyWorld.Hall);
        savedGuide.PursuitState.ExitPoint.ShouldBe(new ScenePoint(250, 100));
        savedGuide.PursuitState.RemainingDistance.ShouldBe(90, 0.001);

        var restored = new QuestSession(
            session.Definition,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        restored.Restore(save);

        restored.State.HeroState.LastSceneTransition.ShouldBe(expectedHeroTransition);
        restored.State.HeroState.SceneTransitions.ShouldBe([expectedHeroTransition]);
        restored.State.HeroState.Entry.ShouldBe(expectedEntry);
        var restoredGuide = restored.State.Actors[ToyWorld.Guide];
        restoredGuide.Position.X.ShouldBe(160, 0.001);
        restoredGuide.PursuitState.ShouldNotBeNull();
        restoredGuide.PursuitState!.OwnerSequence.ShouldBe(sequenceId);
        restoredGuide.PursuitState.TargetScene.ShouldBe(ToyWorld.Yard);
        restoredGuide.PursuitState.TargetEntry.ShouldBe(expectedEntry);
        restoredGuide.PursuitState.ExitPoint.ShouldBe(new ScenePoint(250, 100));
        restoredGuide.PursuitState.RemainingDistance.ShouldBe(90, 0.001);

        restored.Update(TimeSpan.FromSeconds(3));

        restoredGuide.Scene.ShouldBe(ToyWorld.Yard);
        restoredGuide.Position.ShouldBe(new ScenePoint(100, 100));
        restoredGuide.PursuitState.ShouldBeNull();
        restoredGuide.MovementTarget.ShouldBe(new ScenePoint(500, 100));
    }

    [Fact]
    public void Navigate_Rollback_PreservesMidHandoffPursuitState()
    {
        var chaseId = new SequenceId("sequence.test.crossscene.rollback.chase");
        var placeId = new SequenceId("sequence.test.crossscene.rollback.place");
        var chase = new SequenceDefinition(
            chaseId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Hall, new ScenePoint(100, 100), Facing.Right),
                    new PlaceActor(ToyWorld.Cat, ToyWorld.Hall, new ScenePoint(300, 100), Facing.Left)
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Cat, 20)
            ],
            LocksInput: false);
        var place = new SequenceDefinition(
            placeId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.Zero),
                new PlaceActorStep(
                    ToyWorld.Cat,
                    ToyWorld.Cellar,
                    new ScenePoint(400, 200),
                    Facing.Left,
                    true,
                    SceneEdge.Right)
            ]);
        var baseWorld = WorldWithSpeeds(30);
        var hall = baseWorld.FindScene(ToyWorld.Hall)!;
        var exitEvent = new SceneEventDefinition(
            new SceneEventId("event.test.crossscene.rollback"),
            SceneEventKind.Exit,
            [new FlagSet(ToyWorld.CellarUnlocked)],
            [new ClearFlag(ToyWorld.CellarUnlocked)]);
        var world = ToyWorld.ReplaceScene(baseWorld, hall with
        {
            Events = [.. hall.Events, exitEvent]
        });
        var session = CreateSession(
            world,
            [chase, place],
            [new StartSequence(chaseId), new StartSequence(placeId)]);
        StartPursuit(session);
        session.Update(TimeSpan.FromSeconds(1));
        var guide = session.State.Actors[ToyWorld.Guide];
        var expectedEntry = new SceneEntry(SceneEdge.Right, new ScenePoint(400, 200));
        guide.Position.X.ShouldBe(130, 0.001);
        guide.PursuitState.ShouldNotBeNull();
        guide.PursuitState!.RemainingDistance.ShouldBe(170, 0.001);

        session.State.Flags.Add(ToyWorld.CellarUnlocked);
        var outcome = session.Navigation.Navigate(ToyWorld.HallToCellar);

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("navigation rejected");
        outcome.Events.ShouldBeEmpty();
        session.State.Flags.ShouldContain(ToyWorld.CellarUnlocked);
        guide = session.State.Actors[ToyWorld.Guide];
        guide.Position.X.ShouldBe(130, 0.001);
        guide.PursuitState.ShouldNotBeNull();
        guide.PursuitState!.TargetScene.ShouldBe(ToyWorld.Cellar);
        guide.PursuitState.FromScene.ShouldBe(ToyWorld.Hall);
        guide.PursuitState.ExitPoint.ShouldBe(new ScenePoint(300, 100));
        guide.PursuitState.TargetEntry.ShouldBe(expectedEntry);
        guide.PursuitState.RemainingDistance.ShouldBe(170, 0.001);

        session.Update(TimeSpan.FromSeconds(170.0 / 30.0));
        guide = session.State.Actors[ToyWorld.Guide];
        guide.Scene.ShouldBe(ToyWorld.Cellar);
        guide.Position.ShouldBe(new ScenePoint(400, 200));
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-10.0)]
    [InlineData(double.NaN)]
    public void Sequence_PursueActor_InvalidPursuerSpeed_UsesSharedDefaultSpeed(double speed)
    {
        var sequenceId = new SequenceId($"sequence.test.crossscene.speed-fallback.{speed}");
        var session = CreatePursuitSession(sequenceId, SequenceScope.Global, guideSpeed: speed);
        StartPursuit(session);

        var midEvents = session.Update(TimeSpan.FromSeconds(1.49));

        var guide = session.State.Actors[ToyWorld.Guide];
        midEvents.OfType<PlaceActorEvent>().ShouldBeEmpty();
        guide.Scene.ShouldBe(ToyWorld.Hall);
        guide.PursuitState!.RemainingDistance.ShouldBe(1, 0.001);

        session.Update(TimeSpan.FromSeconds(0.01));
        guide.Scene.ShouldBe(ToyWorld.Yard);
        guide.Position.ShouldBe(new ScenePoint(100, 100));
    }

    [Fact]
    public void Sequence_PursueActor_StaleHandoffFromAnotherSequence_IsReplacedWithFreshHandoff()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.stale-owner");
        var session = CreatePursuitSession(sequenceId, SequenceScope.Global, guideSpeed: 30);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        var guide = session.State.Actors[ToyWorld.Guide];
        var handoff = guide.PursuitState!;
        guide.PursuitState = new PursuitState
        {
            OwnerSequence = new SequenceId("sequence.test.crossscene.stale-owner.other"),
            OwnerStepIndex = handoff.OwnerStepIndex,
            Target = handoff.Target,
            TargetScene = handoff.TargetScene,
            TargetEntry = handoff.TargetEntry,
            FromScene = handoff.FromScene,
            ExitPoint = handoff.ExitPoint,
            RemainingDistance = handoff.RemainingDistance
        };

        var events = session.Update(TimeSpan.FromSeconds(2));

        guide.PursuitState.ShouldNotBeNull();
        guide.PursuitState!.OwnerSequence.ShouldBe(sequenceId);
        guide.PursuitState.OwnerStepIndex.ShouldBe(1);
        guide.Position.X.ShouldBe(160, 0.001);
        events.OfType<PlaceActorEvent>().ShouldBeEmpty();

        session.Update(TimeSpan.FromSeconds(3));

        guide.Scene.ShouldBe(ToyWorld.Yard);
        guide.Position.ShouldBe(new ScenePoint(100, 100));
        guide.PursuitState.ShouldBeNull();
    }

    [Fact]
    public void Sequence_PursueActor_AfterHandoff_UsesLeftoverTimeToCaptureInDestinationScene()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.leftover");
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            captureDistance: 20,
            captureEffects: [new SetFlag(ToyWorld.Secret)]);
        StartPursuit(session);
        session.State.HeroState.Position = new ScenePoint(130, 100);

        var events = session.Update(TimeSpan.FromSeconds(10));

        events.OfType<PlaceActorEvent>().ShouldContain(item =>
            item.Actor == ToyWorld.Guide && item.Scene == ToyWorld.Yard);
        events.OfType<ActorArrivedEvent>().ShouldBeEmpty();
        session.State.Flags.ShouldContain(ToyWorld.Secret);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Position.X.ShouldBe(110, 0.001);
        guide.Position.Y.ShouldBe(100, 0.001);
        guide.MovementTarget.ShouldBeNull();
        guide.PursuitState.ShouldBeNull();
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_PursueActor_CrossScene_CapturesWhenLeftoverMovementEntersCaptureDistance()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.leftover-capture");
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            captureDistance: 20,
            captureEffects: [new SetFlag(ToyWorld.Secret)]);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        session.State.HeroState.Position = new ScenePoint(200, 100);

        var events = session.Update(TimeSpan.FromSeconds(8));

        events.OfType<PlaceActorEvent>().ShouldContain(item =>
            item.Actor == ToyWorld.Guide && item.Scene == ToyWorld.Yard);
        session.State.Flags.ShouldContain(ToyWorld.Secret);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Scene.ShouldBe(ToyWorld.Yard);
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_PursueActor_SharedPursuer_OtherActiveSequenceWaitsForOwner()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.shared-pursuer");
        var secondId = new SequenceId("sequence.test.crossscene.shared-pursuer.second");
        var second = new SequenceDefinition(
            secondId,
            SequenceScope.Global,
            [new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 20)]);
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            extraSequences: [second],
            extraStartEffects: [new StartSequence(secondId)]);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.PursuitState.ShouldNotBeNull();
        guide.PursuitState!.OwnerSequence.ShouldBe(secondId);

        var events = session.Update(TimeSpan.FromSeconds(1));

        guide.Position.X.ShouldBe(130, 0.001);
        guide.PursuitState.ShouldNotBeNull();
        guide.PursuitState!.OwnerSequence.ShouldBe(secondId);
        events.OfType<PlaceActorEvent>().ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_PursueActor_RestartChapter_ClearsRestoredHandoffState()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.restart");
        var restartId = new SequenceId("sequence.test.crossscene.restart.trigger");
        var restart = new SequenceDefinition(
            restartId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(1)),
                new RestartChapterStep()
            ]);
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            extraSequences: [restart],
            extraStartEffects: [new StartSequence(restartId)]);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.PursuitState.ShouldNotBeNull();
        session.State.ChapterStart!.Actors[ToyWorld.Guide] = guide.Clone();

        session.Update(TimeSpan.FromSeconds(1));

        guide = session.State.Actors[ToyWorld.Guide];
        guide.PursuitState.ShouldBeNull();
        guide.MovementTarget.ShouldBeNull();
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_PursueActor_WhenTargetChangesSceneTwiceDuringHandoff_DoesNotSkipScene()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.skip");
        var skipId = new SequenceId("sequence.test.crossscene.skip.trigger");
        var skip = new SequenceDefinition(
            skipId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(1)),
                new ChangeSceneStep(ToyWorld.Hall, ToyWorld.HallStart),
                new ChangeSceneStep(ToyWorld.Cellar, ToyWorld.CellarEntry)
            ]);
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            extraSequences: [skip],
            extraStartEffects: [new StartSequence(skipId)]);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        session.Update(TimeSpan.FromSeconds(2));
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Position.X.ShouldBe(160, 0.001);
        guide.PursuitState.ShouldNotBeNull();

        var events = session.Update(TimeSpan.FromSeconds(3));

        events.OfType<PlaceActorEvent>()
            .Where(item => item.Actor == ToyWorld.Guide)
            .Select(item => item.Scene)
            .ShouldBe([ToyWorld.Yard, ToyWorld.Hall, ToyWorld.Cellar]);
        guide.Scene.ShouldBe(ToyWorld.Cellar);
        guide.Position.ShouldBe(new ScenePoint(100, 100));
        guide.PursuitState.ShouldBeNull();
        guide.MovementTarget.ShouldBeNull();
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_PursueActor_CrossScene_CapturePreservesLeftoverTimeForNextStep()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.capture-leftover");
        var transitionId = new SequenceId("sequence.test.crossscene.capture-leftover.transition");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Hall, new ScenePoint(100, 100), Facing.Right),
                    new PlaceActor(ToyWorld.Hero, ToyWorld.Hall, new ScenePoint(250, 100), Facing.Left)
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 20),
                new WaitStep(TimeSpan.FromSeconds(2)),
                new ApplyEffectsStep([new SetFlag(ToyWorld.Secret)])
            ]);
        var transition = new SequenceDefinition(
            transitionId,
            SequenceScope.Global,
            [new ChangeSceneStep(ToyWorld.Yard, ToyWorld.YardGate)]);
        var session = CreateSession(
            WorldWithSpeeds(30),
            [sequence, transition],
            [new StartSequence(sequenceId), new StartSequence(transitionId)]);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        session.State.HeroState.Position = new ScenePoint(200, 100);

        session.Update(TimeSpan.FromSeconds(10));

        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Position.X.ShouldBe(180, 0.001);
        guide.Position.Y.ShouldBe(100, 0.001);
        session.State.Flags.ShouldContain(ToyWorld.Secret);
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_PursueActor_OverwriteSequenceWithSameId_ClearsSameSceneMovementTarget()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.same-scene-overwrite");
        var overwriteId = new SequenceId("sequence.test.crossscene.same-scene-overwrite.trigger");
        var chase = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Hall, new ScenePoint(100, 100), Facing.Right),
                    new PlaceActor(ToyWorld.Cat, ToyWorld.Hall, new ScenePoint(600, 100), Facing.Left)
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Cat, 20)
            ]);
        var overwrite = new SequenceDefinition(
            overwriteId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(1)),
                new ApplyEffectsStep([new StartSequence(sequenceId)])
            ]);
        var session = CreateSession(
            WorldWithSpeeds(30),
            [chase, overwrite],
            [new StartSequence(sequenceId), new StartSequence(overwriteId)]);
        StartPursuit(session);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.MovementTarget.ShouldBe(new ScenePoint(600, 100));

        session.Update(TimeSpan.FromSeconds(1));

        guide.MovementTarget.ShouldBeNull();
    }

    [Fact]
    public void Sequence_PursueActor_SceneScopedSameScene_CancelsOnSceneChangeAndClearsMovementTarget()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.scene-scope-movement");
        var chase = new SequenceDefinition(
            sequenceId,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Hall, new ScenePoint(100, 100), Facing.Right),
                    new PlaceActor(ToyWorld.Cat, ToyWorld.Hall, new ScenePoint(600, 100), Facing.Left)
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Cat, 20)
            ],
            LocksInput: false);
        var session = CreateSession(
            WorldWithSpeeds(30),
            [chase],
            [new StartSequence(sequenceId)]);
        StartPursuit(session);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.MovementTarget.ShouldBe(new ScenePoint(600, 100));

        session.EnterScene(ToyWorld.Yard, ToyWorld.YardGate);

        guide.MovementTarget.ShouldBeNull();
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_PursueActor_CrossScene_WhenTargetTransitionHasNoMatchingFromScene_WaitsWithoutHandoff()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.no-matching-transition");
        var session = CreatePursuitSession(sequenceId, SequenceScope.Global, guideSpeed: 30);
        StartPursuit(session);
        var guide = session.State.Actors[ToyWorld.Guide];
        var hero = session.State.Actors[ToyWorld.Hero];
        guide.PursuitState = null;
        hero.Scene = ToyWorld.Yard;
        hero.Position = new ScenePoint(100, 100);
        hero.SceneTransitions.Clear();
        hero.SceneTransitions.Add(new SceneTransition(
            ToyWorld.Cellar,
            new ScenePoint(0, 0),
            ToyWorld.Yard,
            new SceneEntry(SceneEdge.Left, new ScenePoint(100, 100))));

        var events = session.Update(TimeSpan.FromSeconds(1));

        events.OfType<PlaceActorEvent>().ShouldBeEmpty();
        guide.Scene.ShouldBe(ToyWorld.Hall);
        guide.Position.ShouldBe(new ScenePoint(100, 100));
        guide.PursuitState.ShouldBeNull();
        guide.MovementTarget.ShouldBeNull();
        session.State.ActiveSequences.ShouldContainKey(sequenceId);
    }

    [Fact]
    public void StopAllSequences_WhenPursuitSequenceStepIndexIsOutOfRange_ClearsStateWithoutThrowing()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.stop-out-of-range");
        var stopId = new SequenceId("sequence.test.crossscene.stop-out-of-range.trigger");
        var stopSequence = new SequenceDefinition(
            stopId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(1)),
                new ApplyEffectsStep([new StopAllSequences()])
            ]);
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            extraSequences: [stopSequence],
            extraStartEffects: [new StartSequence(stopId)]);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        var guide = session.State.Actors[ToyWorld.Guide];
        session.State.ActiveSequences[sequenceId].StepIndex = 99;

        session.Update(TimeSpan.FromSeconds(1));

        session.State.ActiveSequences.ShouldBeEmpty();
        guide.PursuitState.ShouldBeNull();
    }

    [Fact]
    public void Sequence_RestartChapter_WhenPursuitSequenceStepIndexIsOutOfRange_ClearsStateWithoutThrowing()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.restart-out-of-range");
        var restartId = new SequenceId("sequence.test.crossscene.restart-out-of-range.trigger");
        var restart = new SequenceDefinition(
            restartId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(1)),
                new RestartChapterStep()
            ]);
        var session = CreatePursuitSession(
            sequenceId,
            SequenceScope.Global,
            guideSpeed: 30,
            extraSequences: [restart],
            extraStartEffects: [new StartSequence(restartId)]);
        StartPursuit(session);
        session.Update(TimeSpan.Zero);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.PursuitState.ShouldNotBeNull();
        session.State.ChapterStart!.Actors[ToyWorld.Guide] = guide.Clone();
        session.State.ActiveSequences[sequenceId].StepIndex = 99;

        session.Update(TimeSpan.FromSeconds(1));

        guide = session.State.Actors[ToyWorld.Guide];
        guide.PursuitState.ShouldBeNull();
        guide.MovementTarget.ShouldBeNull();
        session.State.ActiveSequences.ShouldBeEmpty();
    }
  
    [Fact]  
    public void Sequence_PursueActor_CrossSceneAfterMovement_DoesNotApplyMovementTwice()
    {
        var pursuitId = new SequenceId("sequence.test.crossscene.double-move");
        var transitionId = new SequenceId("sequence.test.crossscene.double-move.trigger");
        var pursuit = new SequenceDefinition(
            pursuitId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Hall, new ScenePoint(100, 100), Facing.Right),
                    new PlaceActor(ToyWorld.Hero, ToyWorld.Hall, new ScenePoint(400, 100), Facing.Left)
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 20)
            ]);
        var transition = new SequenceDefinition(
            transitionId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(1)),
                new PlaceActorStep(ToyWorld.Hero, ToyWorld.Yard, new ScenePoint(100, 100), Facing.Left, true)
            ]);
        var session = CreateSession(
            WorldWithSpeeds(30),
            [pursuit, transition],
            [new StartSequence(transitionId), new StartSequence(pursuitId)]);
        StartPursuit(session);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.MovementTarget.ShouldBe(new ScenePoint(400, 100));

        session.Update(TimeSpan.FromSeconds(1));

        guide.Position.X.ShouldBe(130, 0.001);
        guide.PursuitState.ShouldNotBeNull();
        guide.PursuitState!.ExitPoint.ShouldBe(new ScenePoint(400, 100));
        guide.PursuitState.RemainingDistance.ShouldBe(270, 0.001);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void Sequence_PursueActor_ManyChainedTransitions_CompletesAcrossUpdateSlices(int mode)
    {
        const int legCount = 33;
        var sequenceId = new SequenceId($"sequence.test.crossscene.chain.{mode}");
        var sceneIds = Enumerable.Range(0, legCount + 1)
            .Select(index => new SceneId($"scene.test.chain.{index}"))
            .ToArray();
        var spawnId = new SpawnId("spawn.test.chain.start");
        var walkArea = new WalkAreaDefinition(new ScenePolygon(
        [
            new ScenePoint(0, 0),
            new ScenePoint(100, 0),
            new ScenePoint(100, 100),
            new ScenePoint(0, 100)
        ]));
        var scenes = sceneIds
            .Select((sceneId, index) => new SceneDefinition(
                sceneId,
                new TextKey($"text.test.chain.{index}"),
                new SceneExtent(100, 100),
                index == 0 ? [new SpawnPointDefinition(spawnId, new ScenePoint(0, 0), Facing.Right)] : [],
                [],
                [walkArea],
                [],
                []))
            .ToList();
        var world = new QuestDefinition
        {
            WorldId = "world.test.chain",
            FormatVersion = 1,
            Chapters =
            [
                new ChapterDefinition(
                    new ChapterId("chapter.test.chain"),
                    sceneIds[0],
                    [new StartSequence(sequenceId)],
                    StartSpawn: spawnId)
            ],
            Scenes = scenes,
            Actors =
            [
                new ActorDefinition(
                    ToyWorld.Hero,
                    ToyWorld.TextHeroName,
                    ActorScope.Global,
                    sceneIds[0],
                    DefaultPosition: new ScenePoint(0, 0),
                    SpeedUnitsPerSecond: 1,
                    IsHero: true),
                new ActorDefinition(
                    ToyWorld.Guide,
                    ToyWorld.TextGuideName,
                    ActorScope.Global,
                    sceneIds[0],
                    DefaultPosition: new ScenePoint(0, 0),
                    SpeedUnitsPerSecond: 1)
            ],
            Sequences =
            [
                new SequenceDefinition(
                    sequenceId,
                    SequenceScope.Global,
                    [new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 0)])
            ]
        };
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        var hero = session.State.HeroState;
        hero.Scene = sceneIds[^1];
        hero.Position = new ScenePoint(0, 0);
        for (var index = 0; index < legCount; index++)
        {
            var entry = new SceneEntry(SceneEdge.Left, new ScenePoint(0, 0));
            var transition = new SceneTransition(
                sceneIds[index],
                new ScenePoint(1, 0),
                sceneIds[index + 1],
                entry);
            hero.SceneTransitions.Add(transition);
            hero.LastSceneTransition = transition;
            hero.Entry = entry;
        }

        if (mode == 0)
        {
            session.Update(TimeSpan.FromSeconds(legCount));
        }
        else
        {
            session.Update(TimeSpan.FromSeconds(legCount - 2));
            session.Update(TimeSpan.FromSeconds(2));
        }

        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Scene.ShouldBe(sceneIds[^1]);
        guide.Position.ShouldBe(new ScenePoint(0, 0));
        guide.PursuitState.ShouldBeNull();
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Sequence_PursueActor_TargetReentersSceneAfterCycle_DoesNotUseStaleTransition()
    {
        var chaseId = new SequenceId("sequence.test.crossscene.cyclic");
        var cycleId = new SequenceId("sequence.test.crossscene.cyclic.trigger");
        var cycle = new SequenceDefinition(
            cycleId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Hero, ToyWorld.Yard, new ScenePoint(100, 100), Facing.Left),
                    new PlaceActor(ToyWorld.Hero, ToyWorld.Cellar, new ScenePoint(100, 100), Facing.Left),
                    new PlaceActor(ToyWorld.Hero, ToyWorld.Yard, new ScenePoint(100, 100), Facing.Left)
                ])
            ]);
        var chase = new SequenceDefinition(
            chaseId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Hall, new ScenePoint(100, 100), Facing.Right)
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 20)
            ]);
        var session = CreateSession(
            WorldWithSpeeds(30),
            [cycle, chase],
            [new StartSequence(cycleId), new StartSequence(chaseId)]);
        StartPursuit(session);

        var guide = session.State.Actors[ToyWorld.Guide];

        guide.Scene.ShouldBe(ToyWorld.Hall);
        guide.MovementTarget.ShouldBeNull();
        guide.PursuitState.ShouldBeNull();
        session.State.ActiveSequences.ShouldContainKey(chaseId);
    }

    [Fact]
    public void Sequence_PursueActor_PursuerInSceneWithoutRecordedTransition_DoesNotBeginHandoff()
    {
        var chaseId = new SequenceId("sequence.test.crossscene.no-route");
        var chase = new SequenceDefinition(
            chaseId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Cellar, new ScenePoint(100, 100), Facing.Right),
                    new PlaceActor(ToyWorld.Hero, ToyWorld.Hall, new ScenePoint(250, 100), Facing.Left),
                    new PlaceActor(ToyWorld.Hero, ToyWorld.Yard, new ScenePoint(500, 100), Facing.Left)
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 20, [new SetFlag(ToyWorld.Secret)])
            ]);
        var session = CreateSession(WorldWithSpeeds(30), [chase], [new StartSequence(chaseId)]);

        StartPursuit(session);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Scene.ShouldBe(ToyWorld.Cellar);
        session.State.HeroState.Scene.ShouldBe(ToyWorld.Yard);
        session.State.HeroState.LastSceneTransition!.Value.FromScene.ShouldBe(ToyWorld.Hall);

        var events = session.Update(TimeSpan.FromSeconds(5));

        events.OfType<PlaceActorEvent>().ShouldBeEmpty();
        events.OfType<MoveActorEvent>().ShouldBeEmpty();
        guide.Scene.ShouldBe(ToyWorld.Cellar);
        guide.Position.ShouldBe(new ScenePoint(100, 100));
        guide.PursuitState.ShouldBeNull();
        guide.MovementTarget.ShouldBeNull();
        session.State.ActiveSequences.ShouldContainKey(chaseId);
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(99)]
    public void Sequence_RestartChapter_WhenActivePursuitStepIndexIsOutOfRange_CancelsSequencesWithoutThrowing(int stepIndex)
    {
        var sequenceId = new SequenceId($"sequence.test.crossscene.restart-cancel-out-of-range.{stepIndex}");
        var restartId = new SequenceId($"sequence.test.crossscene.restart-cancel-out-of-range.trigger.{stepIndex}");
        var pursuit = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Hall, new ScenePoint(100, 100), Facing.Right),
                    new PlaceActor(ToyWorld.Hero, ToyWorld.Hall, new ScenePoint(400, 100), Facing.Left)
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 20)
            ]);
        var restart = new SequenceDefinition(
            restartId,
            SequenceScope.Global,
            [
                new WaitStep(TimeSpan.FromSeconds(1)),
                new RestartChapterStep()
            ]);
        var session = CreateSession(
            WorldWithSpeeds(30),
            [pursuit, restart],
            [new StartSequence(restartId), new StartSequence(sequenceId)]);
        StartPursuit(session);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.MovementTarget.ShouldNotBeNull();
        session.State.ActiveSequences[sequenceId].StepIndex = stepIndex;

        session.Update(TimeSpan.FromSeconds(1));

        session.State.ActiveSequences.ShouldBeEmpty();
        session.Status.ShouldBe(QuestStatus.Running);
        session.State.Actors[ToyWorld.Guide].PursuitState.ShouldBeNull();
        session.State.Actors[ToyWorld.Guide].MovementTarget.ShouldBeNull();
    }

    [Fact]
    public void Sequence_PursueActor_CyclicTransitionHistory_StopsHandoffLoopAtIterationCap()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.cyclic-history-cap");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 20, [new SetFlag(ToyWorld.Secret)])]);
        var session = CreateSession(
            WorldWithSpeeds(30),
            [sequence],
            [new StartSequence(sequenceId)]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var hallPoint = new ScenePoint(100, 100);
        var yardPoint = new ScenePoint(200, 100);
        var cellarPoint = new ScenePoint(100, 100);
        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Scene = ToyWorld.Hall;
        guide.Position = hallPoint;
        guide.MovementTarget = null;
        guide.PursuitState = null;
        var hero = session.State.HeroState;
        hero.Scene = ToyWorld.Cellar;
        hero.Position = cellarPoint;
        hero.MovementTarget = null;
        hero.SceneTransitions.Clear();
        hero.SceneTransitions.Add(new SceneTransition(
            ToyWorld.Hall,
            hallPoint,
            ToyWorld.Yard,
            new SceneEntry(SceneEdge.Left, yardPoint)));
        hero.SceneTransitions.Add(new SceneTransition(
            ToyWorld.Yard,
            yardPoint,
            ToyWorld.Hall,
            new SceneEntry(SceneEdge.Left, hallPoint)));
        hero.SceneTransitions.Add(new SceneTransition(
            new SceneId("scene.test.crossscene.cyclic-origin"),
            new ScenePoint(50, 50),
            ToyWorld.Cellar,
            new SceneEntry(SceneEdge.Left, cellarPoint)));

        var events = session.Update(TimeSpan.FromSeconds(1));

        events.OfType<PlaceActorEvent>().Count(item => item.Actor == ToyWorld.Guide).ShouldBe(32);
        guide.Scene.ShouldBe(ToyWorld.Hall);
        guide.Position.ShouldBe(hallPoint);
        guide.PursuitState.ShouldBeNull();
        guide.MovementTarget.ShouldBeNull();
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);
        session.State.ActiveSequences.ShouldContainKey(sequenceId);
        session.State.ActiveSequences[sequenceId].StepIndex.ShouldBe(0);
    }

    [Fact]
    public void Sequence_PursueActor_WhenLeftoverCaptureStepDoesNotConsumeTime_StopsAtIterationCapWithoutCapturing()
    {
        var sequenceId = new SequenceId("sequence.test.crossscene.subtick-cap");
        var chase = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(ToyWorld.Guide, ToyWorld.Hall, new ScenePoint(100, 100), Facing.Right),
                    new PlaceActor(ToyWorld.Hero, ToyWorld.Hall, new ScenePoint(250, 100), Facing.Left)
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, 20, [new SetFlag(ToyWorld.Secret)]),
                new ApplyEffectsStep([new SetFlag(ToyWorld.GuideMoved)])
            ]);
        var transitionId = new SequenceId("sequence.test.crossscene.subtick-cap.transition");
        var transition = new SequenceDefinition(
            transitionId,
            SequenceScope.Global,
            [new ChangeSceneStep(ToyWorld.Yard, ToyWorld.YardGate)]);
        var session = CreateSession(
            WorldWithSpeeds(100_000),
            [chase, transition],
            [new StartSequence(sequenceId), new StartSequence(transitionId)]);
        StartPursuit(session);
        session.State.HeroState.Position = new ScenePoint(120.002, 100);

        var events = session.Update(TimeSpan.FromSeconds(10));

        var guide = session.State.Actors[ToyWorld.Guide];
        guide.Scene.ShouldBe(ToyWorld.Yard);
        guide.PursuitState.ShouldBeNull();
        guide.Position.ShouldBe(new ScenePoint(100, 100));
        guide.MovementTarget.ShouldBe(new ScenePoint(120.002, 100));
        events.OfType<MoveActorEvent>().Count(item => item.Actor == ToyWorld.Guide).ShouldBe(1);
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);
        session.State.Flags.ShouldNotContain(ToyWorld.GuideMoved);
        session.State.ActiveSequences.ShouldContainKey(sequenceId);
        session.State.ActiveSequences[sequenceId].StepIndex.ShouldBe(1);
    }

    private static QuestDefinition WorldWithSpeeds(
        double guideSpeed,
        double? heroSpeed = null,
        Func<QuestDefinition, QuestDefinition>? customize = null)
    {
        var world = ToyWorld.Create();
        var actors = world.Actors
            .Select(actor =>
            {
                if (actor.Id == ToyWorld.Guide)
                {
                    return actor with { SpeedUnitsPerSecond = guideSpeed };
                }

                if (heroSpeed is not null && actor.Id == ToyWorld.Hero)
                {
                    return actor with { SpeedUnitsPerSecond = heroSpeed.Value };
                }

                return actor;
            })
            .ToList();
        world = world with { Actors = actors };
        return customize is null ? world : customize(world);
    }

    private static QuestSession CreatePursuitSession(
        SequenceId sequenceId,
        SequenceScope scope,
        double guideSpeed = 30,
        double? heroSpeed = null,
        double captureDistance = 20,
        IReadOnlyList<IQuestEffect>? captureEffects = null,
        ScenePoint? pursuerStart = null,
        ScenePoint? targetStart = null,
        IReadOnlyList<SequenceDefinition>? extraSequences = null,
        IReadOnlyList<IQuestEffect>? extraStartEffects = null,
        Func<QuestDefinition, QuestDefinition>? customize = null)
    {
        var world = WorldWithSpeeds(guideSpeed, heroSpeed, customize);
        var sequence = new SequenceDefinition(
            sequenceId,
            scope,
            [
                new ApplyEffectsStep(
                [
                    new PlaceActor(
                        ToyWorld.Guide,
                        ToyWorld.Hall,
                        pursuerStart ?? new ScenePoint(100, 100),
                        Facing.Right),
                    new PlaceActor(
                        ToyWorld.Hero,
                        ToyWorld.Hall,
                        targetStart ?? new ScenePoint(250, 100),
                        Facing.Left)
                ]),
                new PursueActorStep(ToyWorld.Guide, ToyWorld.Hero, captureDistance, captureEffects)
            ]);
        var transitionId = new SequenceId($"{sequenceId.Value}.transition");
        var transition = new SequenceDefinition(
            transitionId,
            SequenceScope.Global,
            [new ChangeSceneStep(ToyWorld.Yard, ToyWorld.YardGate)]);
        var sequences = new List<SequenceDefinition> { sequence, transition };
        if (extraSequences is not null)
        {
            sequences.AddRange(extraSequences);
        }

        var startEffects = new List<IQuestEffect>
        {
            new StartSequence(sequenceId),
            new StartSequence(transitionId)
        };
        if (extraStartEffects is not null)
        {
            startEffects.AddRange(extraStartEffects);
        }

        return CreateSession(world, sequences, startEffects);
    }

    private static QuestSession CreateSession(
        QuestDefinition world,
        IReadOnlyList<SequenceDefinition> extraSequences,
        IReadOnlyList<IQuestEffect> startEffects)
    {
        var rule = new QuestRule(
            new RuleId("rule.test.cross-scene"),
            RuleMatch.ForInventoryItem(ToyWorld.Letter, verb: ToyWorld.Talk),
            Effects: startEffects,
            Approach: InteractionApproach.Immediate);
        var fullWorld = world with
        {
            Sequences = [.. world.Sequences, .. extraSequences],
            Rules = [.. world.Rules, rule]
        };
        return new QuestSession(
            fullWorld,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
    }

    private static IReadOnlyList<QuestEvent> StartPursuit(QuestSession session)
    {
        session.State.Inventory.Add(ToyWorld.Letter);
        session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));
        return session.Update(TimeSpan.Zero);
    }
}
