using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class MovementAndPauseTests
{
    [Fact]
    public void ClipToWalkable_TargetOutsidePolygon_ClipsToBoundary()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;

        var clipped = MovementService.ClipToWalkable(hall, new ScenePoint(100, 100), new ScenePoint(900, 100));

        clipped.X.ShouldBe(800, 0.01);
        clipped.Y.ShouldBe(100, 0.01);
    }

    [Fact]
    public void ClipToWalkable_WithDegenerateWalkArea_IgnoresItAndClipsToValidPolygon()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var scene = hall with
        {
            WalkAreas =
            [
                new WalkAreaDefinition(new ScenePolygon([])),
                .. hall.WalkAreas
            ]
        };

        var clipped = MovementService.ClipToWalkable(scene, new ScenePoint(100, 100), new ScenePoint(900, 100));

        clipped.X.ShouldBe(800, 0.01);
        clipped.Y.ShouldBe(100, 0.01);
    }

    [Fact]
    public void ClipToWalkable_SegmentCrossesBlockedPolygon_StopsBeforeBlockedArea()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;

        var clipped = MovementService.ClipToWalkable(hall, new ScenePoint(100, 100), new ScenePoint(450, 450));

        clipped.X.ShouldBe(400, 0.01);
        clipped.Y.ShouldBe(400, 0.01);
        clipped.DistanceTo(new ScenePoint(450, 450)).ShouldBeGreaterThan(0);
    }

    [Fact]
    public void Update_Movement_UsesFixedDeltaAndUpdatesFacing()
    {
        var session = ToyWorld.CreateSession();
        session.WalkTo(new ScenePoint(300, 100));

        session.Update(TimeSpan.FromSeconds(0.25));
        var afterQuarter = session.State.HeroState.Position;
        session.Update(TimeSpan.FromSeconds(0.25));
        var afterHalf = session.State.HeroState.Position;

        afterQuarter.ShouldBe(new ScenePoint(150, 100));
        afterHalf.ShouldBe(new ScenePoint(200, 100));
        session.State.HeroState.Facing.ShouldBe(Facing.Right);
        session.State.HeroState.MovementTarget.ShouldBe(new ScenePoint(300, 100));
    }

    [Fact]
    public void Update_WithZeroDelta_KeepsPositionAndFacingUnchanged()
    {
        var session = ToyWorld.CreateSession();
        session.WalkTo(new ScenePoint(300, 100));
        var startPosition = session.State.HeroState.Position;
        var startFacing = session.State.HeroState.Facing;

        var events = session.Update(TimeSpan.Zero);

        events.ShouldBeEmpty();
        session.State.HeroState.Position.ShouldBe(startPosition);
        session.State.HeroState.Facing.ShouldBe(startFacing);
        session.State.HeroState.MovementTarget.ShouldBe(new ScenePoint(300, 100));
        session.IsBusy.ShouldBeTrue();
    }

    [Fact]
    public void Update_MovementReachesTarget_EmitsArrivalAndStops()
    {
        var session = ToyWorld.CreateSession();
        session.WalkTo(new ScenePoint(300, 100));

        var events = session.Update(TimeSpan.FromSeconds(1));

        events.OfType<ActorArrivedEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero);
        session.State.HeroState.Position.ShouldBe(new ScenePoint(300, 100));
        session.State.HeroState.MovementTarget.ShouldBeNull();
        session.IsBusy.ShouldBeFalse();
    }

    [Fact]
    public void MoveActor_NewRequest_InterruptsCurrentMovementTarget()
    {
        var session = ToyWorld.CreateSession();
        session.WalkTo(new ScenePoint(300, 100));
        session.Update(TimeSpan.FromSeconds(0.25));

        var interruption = session.Movement.MoveActor(session.State, ToyWorld.Hero, new ScenePoint(150, 300));
        var arrival = session.Update(TimeSpan.FromSeconds(1));

        interruption.OfType<MoveActorEvent>().ShouldContain(item => item.Target == new ScenePoint(150, 300));
        session.State.HeroState.MovementTarget.ShouldBeNull();
        session.State.HeroState.Position.ShouldBe(new ScenePoint(150, 300));
        session.State.HeroState.Facing.ShouldBe(Facing.Down);
        arrival.OfType<ActorArrivedEvent>().ShouldContain(item => item.Point == new ScenePoint(150, 300));
    }

    [Fact]
    public void Update_MovementIntoBlockedArea_ClipsMovementToAllowedPoint()
    {
        var session = ToyWorld.CreateSession();
        session.WalkTo(new ScenePoint(450, 450));

        session.Update(TimeSpan.FromSeconds(5));

        session.State.HeroState.Position.X.ShouldBe(400, 0.01);
        session.State.HeroState.Position.Y.ShouldBe(400, 0.01);
        session.State.HeroState.MovementTarget.ShouldBeNull();
    }

    [Fact]
    public void Pause_StacksReasonsAndResumeRemovesOneReason()
    {
        var session = ToyWorld.CreateSession();

        var firstPause = session.Pause(PauseReason.Inventory);
        session.Pause(PauseReason.Dialogue);
        session.Pause(PauseReason.Menu);
        session.Pause(PauseReason.Cutscene);
        session.Resume(PauseReason.Inventory);
        session.Resume(PauseReason.Dialogue);
        session.Resume(PauseReason.Menu);
        var stillPaused = session.IsPaused;
        var afterFinalResume = session.Resume(PauseReason.Cutscene);
        var extraResume = session.Resume(PauseReason.Dialogue);

        firstPause.Accepted.ShouldBeTrue();
        stillPaused.ShouldBeTrue();
        afterFinalResume.Accepted.ShouldBeTrue();
        session.IsPaused.ShouldBeFalse();
        extraResume.Accepted.ShouldBeFalse();
    }

    [Fact]
    public void Update_WhilePaused_DoesNotAdvanceMovementOrSequences()
    {
        var session = ToyWorld.CreateSessionWithEffects(
            [new StartSequence(ToyWorld.IntroSequence), new MoveActor(ToyWorld.Hero, new ScenePoint(300, 100))]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));
        session.Pause(PauseReason.Inventory);
        var position = session.State.HeroState.Position;
        var clock = session.Clock.UtcNow;

        var pausedEvents = session.Update(TimeSpan.FromSeconds(5));

        pausedEvents.ShouldBeEmpty();
        session.State.HeroState.Position.ShouldBe(position);
        session.State.ActiveSequences[ToyWorld.IntroSequence].StepElapsed.ShouldBe(TimeSpan.Zero);
        session.Clock.UtcNow.ShouldBe(clock);

        session.Resume(PauseReason.Inventory);
        var resumedEvents = session.Update(TimeSpan.FromSeconds(0.25));

        resumedEvents.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextSeqHello);
        session.State.HeroState.Position.ShouldBe(new ScenePoint(150, 100));
        session.State.ActiveSequences[ToyWorld.IntroSequence].StepIndex.ShouldBe(2);
        session.State.ActiveSequences[ToyWorld.IntroSequence].StepElapsed.ShouldBe(TimeSpan.FromSeconds(0.25));
    }

    [Fact]
    public void Pause_AfterGameEnded_IsRejectedWithoutChangingPauseState()
    {
        var session = ToyWorld.CreateSession();
        session.EnterScene(ToyWorld.Yard, ToyWorld.YardGate);
        var ending = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Tree)));
        ending.Accepted.ShouldBeTrue();
        session.Status.ShouldBe(QuestStatus.Ended);

        var outcome = session.Pause(PauseReason.Inventory);

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("game ended");
        session.IsPaused.ShouldBeFalse();
        session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void WalkTo_OutsideWalkableArea_IsRejectedWithoutMoving()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var restricted = hall with
        {
            WalkAreas = [new WalkAreaDefinition(Rect(0, 0, 300, 300))]
        };
        var session = new QuestSession(
            ToyWorld.ReplaceScene(world, restricted),
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        var position = session.State.HeroState.Position;

        var outcome = session.WalkTo(new ScenePoint(500, 500));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("scene point is not walkable");
        outcome.Events.ShouldBeEmpty();
        session.State.HeroState.Position.ShouldBe(position);
        session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void Interact_WalkVerbOnHotspotWithPosition_WalksToClickedPosition()
    {
        var session = ToyWorld.CreateSession();
        var target = new ScenePoint(340, 120);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Walk,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Sign),
            target));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<MoveActorEvent>()
            .ShouldContain(item => item.Actor == ToyWorld.Hero && item.Target == target);
        session.State.HeroState.MovementTarget.ShouldBe(target);
    }

    [Fact]
    public void Interact_WalkVerbOnHotspotWithBlockedPosition_IsRejected()
    {
        var session = ToyWorld.CreateSession();
        var position = session.State.HeroState.Position;

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Walk,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Sign),
            new ScenePoint(350, 450)));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("scene point is not walkable");
        session.State.HeroState.Position.ShouldBe(position);
        session.State.HeroState.MovementTarget.ShouldBeNull();
    }

    [Fact]
    public void MoveActor_WhenActorOrSceneMissing_ReturnsNoEvents()
    {
        var session = ToyWorld.CreateSession();
        var missingActorEvents = session.Movement.MoveActor(
            session.State,
            new ActorId("actor.toy.missing"),
            new ScenePoint(300, 100));
        session.State.Actors[ToyWorld.Hero].Scene = new SceneId("scene.toy.missing");

        var missingSceneEvents = session.Movement.MoveActor(
            session.State,
            ToyWorld.Hero,
            new ScenePoint(300, 100));

        missingActorEvents.ShouldBeEmpty();
        missingSceneEvents.ShouldBeEmpty();
        session.State.HeroState.MovementTarget.ShouldBeNull();
    }

    [Fact]
    public void ClipToWalkable_WhenFromEqualsTo_ReturnsSamePoint()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var point = new ScenePoint(100, 100);

        var result = MovementService.ClipToWalkable(hall, point, point);

        result.ShouldBe(point);
    }

    [Fact]
    public void Update_MovementWithNonPositiveSpeed_UsesDefaultSpeed()
    {
        var world = ToyWorld.Create();
        var actors = world.Actors
            .Select(actor => actor.Id == ToyWorld.Hero
                ? actor with { SpeedUnitsPerSecond = 0 }
                : actor)
            .ToList();
        var session = new QuestSession(
            world with { Actors = actors },
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.WalkTo(new ScenePoint(300, 100));

        session.Update(TimeSpan.FromSeconds(1));

        session.State.HeroState.Position.ShouldBe(new ScenePoint(200, 100));
        session.State.HeroState.MovementTarget.ShouldBe(new ScenePoint(300, 100));
    }

    [Fact]
    public void Pause_WithUnknownReason_IsRejectedWithoutPausing()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Pause((PauseReason)99);

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("unknown pause reason");
        session.IsPaused.ShouldBeFalse();
        session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void Update_WithNegativeDelta_ThrowsArgumentOutOfRangeException()
    {
        var session = ToyWorld.CreateSession();

        Should.Throw<ArgumentOutOfRangeException>(() => session.Update(TimeSpan.FromSeconds(-1)));
    }

    private static ScenePolygon Rect(double x, double y, double width, double height) =>
        new(
        [
            new ScenePoint(x, y),
            new ScenePoint(x + width, y),
            new ScenePoint(x + width, y + height),
            new ScenePoint(x, y + height)
        ]);
}
