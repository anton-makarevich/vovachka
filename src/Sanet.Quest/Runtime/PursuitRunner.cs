using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Advances pursue steps, including cross-scene handoff state and cleanup.</summary>
internal sealed class PursuitRunner
{
    private const int MaxTransitionsPerUpdate = 64;
    private const double Tolerance = 0.0001;
    private readonly QuestSession _session;

    internal PursuitRunner(QuestSession session)
    {
        _session = session;
    }

    internal void ClearPursuitForSequence(SequenceId sequenceId)
    {
        foreach (var actor in _session.State.Actors.Values)
        {
            if (actor.PursuitState?.OwnerSequence == sequenceId)
            {
                actor.PursuitState = null;
                actor.MovementTarget = null;
            }
        }
    }

    internal void ClearPursuitMovementForSequence(SequenceId sequenceId, int stepIndex)
    {
        var sequence = _session.Definition.FindSequence(sequenceId);
        if (sequence is null || stepIndex < 0 || stepIndex >= sequence.Steps.Count)
        {
            return;
        }

        if (sequence.Steps[stepIndex] is not PursueActorStep pursue ||
            !_session.State.Actors.TryGetValue(pursue.Actor, out var pursuer))
        {
            return;
        }

        pursuer.MovementTarget = null;
    }

    internal void ClearAllPursuitStates()
    {
        foreach (var actor in _session.State.Actors.Values)
        {
            actor.PursuitState = null;
        }
    }

    internal void ClearPursuitMovementTowardTarget(ActorId target)
    {
        foreach (var active in _session.State.ActiveSequences.Values)
        {
            var sequence = _session.Definition.FindSequence(active.Id);
            if (sequence is null || active.StepIndex < 0 || active.StepIndex >= sequence.Steps.Count)
            {
                continue;
            }

            if (sequence.Steps[active.StepIndex] is not PursueActorStep pursue ||
                pursue.Target != target ||
                !_session.State.Actors.TryGetValue(pursue.Actor, out var pursuer))
            {
                continue;
            }

            pursuer.MovementTarget = null;
        }
    }

    internal bool Advance(
        ActiveSequenceState active,
        PursueActorStep step,
        ref TimeSpan remaining,
        List<QuestEvent> events)
    {
        if (!TryGetPursuitActors(step, out var pursuer, out var target))
        {
            return false;
        }

        if (pursuer.PursuitState is { } existing &&
            (existing.OwnerSequence != active.Id || existing.OwnerStepIndex != active.StepIndex))
        {
            if (IsActivePursuitOwner(existing, step.Actor))
            {
                return false;
            }

            pursuer.PursuitState = null;
        }

        if (_session.Movement.TryGetRemainingUpdateTime(step.Actor, out var movementRemaining) &&
            movementRemaining < remaining)
        {
            remaining = movementRemaining;
        }

        var applyDelta = false;
        var maxIterations = Math.Max(MaxTransitionsPerUpdate, (target.SceneTransitions.Count * 2) + 1);
        for (var index = 0; index < maxIterations; index++)
        {
            if (!TryGetPursuitActors(step, out pursuer, out target))
            {
                return false;
            }

            switch (AdvanceHandoffOrScene(active, step, pursuer, target, ref remaining, events, ref applyDelta))
            {
                case PursuitBranch.Wait:
                    return false;
                case PursuitBranch.Loop:
                    continue;
                default:
                    return AdvanceSameScenePursuit(active, step, ref remaining, events, applyDelta);
            }
        }

        return false;
    }

    private PursuitBranch AdvanceHandoffOrScene(
        ActiveSequenceState active,
        PursueActorStep step,
        ActorState pursuer,
        ActorState target,
        ref TimeSpan remaining,
        List<QuestEvent> events,
        ref bool applyDelta)
    {
        if (pursuer.PursuitState is { } handoff)
        {
            if (handoff.OwnerSequence != active.Id || handoff.OwnerStepIndex != active.StepIndex)
            {
                pursuer.PursuitState = null;
            }
            else if (target.Scene == pursuer.Scene)
            {
                pursuer.PursuitState = null;
                applyDelta = true;
            }
            else if (!AdvanceHandoff(step, pursuer, target, ref remaining, events))
            {
                return PursuitBranch.Wait;
            }
            else
            {
                applyDelta = true;
                return PursuitBranch.Loop;
            }
        }

        if (pursuer.Scene != target.Scene)
        {
            pursuer.MovementTarget = null;
            return TryBeginHandoff(active, step, pursuer, target)
                ? PursuitBranch.Loop
                : PursuitBranch.Wait;
        }

        return PursuitBranch.SameScene;
    }

    private bool TryGetPursuitActors(
        PursueActorStep step,
        out ActorState pursuer,
        out ActorState target)
    {
        pursuer = null!;
        target = null!;
        var actors = _session.State.Actors;
        if (!actors.TryGetValue(step.Actor, out var pursuerState) ||
            !actors.TryGetValue(step.Target, out var targetState) ||
            !pursuerState.Visible ||
            !targetState.Visible)
        {
            return false;
        }

        pursuer = pursuerState;
        target = targetState;
        return true;
    }

    private bool IsActivePursuitOwner(PursuitState pursuit, ActorId actor)
    {
        if (!_session.State.ActiveSequences.TryGetValue(pursuit.OwnerSequence, out var owner) ||
            owner.StepIndex != pursuit.OwnerStepIndex)
        {
            return false;
        }

        var sequence = _session.Definition.FindSequence(pursuit.OwnerSequence);
        return sequence is not null &&
            pursuit.OwnerStepIndex >= 0 &&
            pursuit.OwnerStepIndex < sequence.Steps.Count &&
            sequence.Steps[pursuit.OwnerStepIndex] is PursueActorStep ownerStep &&
            ownerStep.Actor == actor &&
            ownerStep.Target == pursuit.Target;
    }

    private bool TryBeginHandoff(
        ActiveSequenceState active,
        PursueActorStep step,
        ActorState pursuer,
        ActorState target)
    {
        var fromScene = _session.Definition.FindScene(pursuer.Scene);
        if (fromScene is null ||
            !TryGetTargetTransition(target, pursuer.Scene, out var transition))
        {
            return false;
        }

        var exitPoint = MovementService.ClipToWalkable(fromScene, pursuer.Position, transition.ExitPoint);
        pursuer.PursuitState = new PursuitState
        {
            OwnerSequence = active.Id,
            OwnerStepIndex = active.StepIndex,
            Target = step.Target,
            TargetScene = transition.ToScene,
            TargetEntry = transition.Entry,
            FromScene = pursuer.Scene,
            ExitPoint = exitPoint,
            RemainingDistance = pursuer.Position.DistanceTo(exitPoint)
        };
        return true;
    }

    private static bool TryGetTargetTransition(
        ActorState target,
        SceneId fromScene,
        out SceneTransition transition)
    {
        transition = default;
        if (target.SceneTransitions.Count == 0 ||
            target.SceneTransitions[^1].ToScene != target.Scene)
        {
            return false;
        }

        for (var index = target.SceneTransitions.Count - 1; index >= 0; index--)
        {
            var candidate = target.SceneTransitions[index];
            if (candidate.FromScene != fromScene)
            {
                continue;
            }

            if (candidate.ToScene == target.Scene && index != target.SceneTransitions.Count - 1)
            {
                return false;
            }

            transition = candidate;
            return true;
        }

        return false;
    }

    private bool AdvanceHandoff(
        PursueActorStep step,
        ActorState pursuer,
        ActorState target,
        ref TimeSpan remaining,
        List<QuestEvent> events)
    {
        var handoff = pursuer.PursuitState!;
        pursuer.MovementTarget = null;
        var speed = MovementService.ResolveSpeed(_session.Definition, step.Actor);
        var deltaSeconds = Math.Max(0, remaining.TotalSeconds);
        var travel = speed * deltaSeconds;
        if (handoff.RemainingDistance > Tolerance &&
            travel + Tolerance < handoff.RemainingDistance)
        {
            var ratio = travel / handoff.RemainingDistance;
            var position = pursuer.Position;
            var next = new ScenePoint(
                position.X + ((handoff.ExitPoint.X - position.X) * ratio),
                position.Y + ((handoff.ExitPoint.Y - position.Y) * ratio));
            pursuer.Facing = MovementService.ComputeFacing(position, next, pursuer.Facing);
            pursuer.Position = next;
            handoff.RemainingDistance -= travel;
            remaining = TimeSpan.Zero;
            return false;
        }

        var neededSeconds = handoff.RemainingDistance <= 0 ? 0 : handoff.RemainingDistance / speed;
        var leftoverSeconds = Math.Max(0, deltaSeconds - neededSeconds);
        if (pursuer.Position.DistanceTo(handoff.ExitPoint) > Tolerance)
        {
            pursuer.Facing = MovementService.ComputeFacing(
                pursuer.Position,
                handoff.ExitPoint,
                pursuer.Facing);
        }

        pursuer.Position = handoff.ExitPoint;
        remaining = TimeSpan.FromSeconds(leftoverSeconds);
        var targetScene = handoff.TargetScene;
        var targetEntry = handoff.TargetEntry;
        pursuer.PursuitState = null;
        var facing = MovementService.ComputeFacing(targetEntry.Point, target.Position, pursuer.Facing);
        _session.Actors.PlaceActor(
            step.Actor,
            targetScene,
            targetEntry.Point,
            facing,
            null,
            targetEntry.Edge,
            events);
        return true;
    }

    private bool AdvanceSameScenePursuit(
        ActiveSequenceState active,
        PursueActorStep step,
        ref TimeSpan remaining,
        List<QuestEvent> events,
        bool consumeDelta)
    {
        for (var index = 0; index < MaxTransitionsPerUpdate; index++)
        {
            if (!TryGetPursuitActors(step, out var pursuer, out var target) ||
                pursuer.Scene != target.Scene)
            {
                return false;
            }

            switch (EvaluateSameScenePursuit(active, step, pursuer, target, events))
            {
                case PursuitStepOutcome.Captured:
                    return true;
                case PursuitStepOutcome.Stalled:
                    return false;
            }

            if (!consumeDelta || remaining <= TimeSpan.Zero)
            {
                return false;
            }

            remaining = AdvanceSameSceneMovement(step, pursuer, target, remaining, events);
        }

        return false;
    }

    private TimeSpan AdvanceSameSceneMovement(
        PursueActorStep step,
        ActorState pursuer,
        ActorState target,
        TimeSpan delta,
        List<QuestEvent> events)
    {
        var scene = _session.Definition.FindScene(pursuer.Scene);
        if (scene is not null)
        {
            var clippedTarget = MovementService.ClipToWalkable(scene, pursuer.Position, target.Position);
            var hasClearPath = clippedTarget.DistanceTo(target.Position) <= Tolerance;
            var distance = pursuer.Position.DistanceTo(target.Position);
            if (hasClearPath && distance > step.CaptureDistance)
            {
                var speed = MovementService.ResolveSpeed(_session.Definition, step.Actor);
                var travelToCapture = distance - step.CaptureDistance + Tolerance;
                var needed = TimeSpan.FromSeconds(travelToCapture / speed);
                if (needed < delta)
                {
                    var leftover = _session.Movement.AdvanceActor(
                        _session.State,
                        step.Actor,
                        needed,
                        events);
                    return delta - needed + leftover;
                }
            }
        }

        return _session.Movement.AdvanceActor(_session.State, step.Actor, delta, events);
    }

    private PursuitStepOutcome EvaluateSameScenePursuit(
        ActiveSequenceState active,
        PursueActorStep step,
        ActorState pursuer,
        ActorState target,
        List<QuestEvent> events)
    {
        var scene = _session.Definition.FindScene(pursuer.Scene);
        if (scene is null)
        {
            pursuer.MovementTarget = null;
            return PursuitStepOutcome.Stalled;
        }

        var clippedTarget = MovementService.ClipToWalkable(scene, pursuer.Position, target.Position);
        var hasClearPath = clippedTarget.DistanceTo(target.Position) <= Tolerance;
        if (hasClearPath && pursuer.Position.DistanceTo(target.Position) <= step.CaptureDistance)
        {
            pursuer.MovementTarget = null;
            _session.Flow.ApplyEffects(step.CaptureEffects, events);
            active.StepIndex++;
            active.StepElapsed = TimeSpan.Zero;
            return PursuitStepOutcome.Captured;
        }

        if (clippedTarget.DistanceTo(pursuer.Position) <= Tolerance)
        {
            pursuer.MovementTarget = null;
            return PursuitStepOutcome.Stalled;
        }

        if (pursuer.MovementTarget is not { } currentTarget ||
            currentTarget.DistanceTo(clippedTarget) > Tolerance)
        {
            events.AddRange(_session.Movement.MoveActor(_session.State, step.Actor, target.Position));
        }

        return PursuitStepOutcome.Continue;
    }

    private enum PursuitBranch
    {
        SameScene,
        Wait,
        Loop
    }

    private enum PursuitStepOutcome
    {
        Continue,
        Captured,
        Stalled
    }
}
