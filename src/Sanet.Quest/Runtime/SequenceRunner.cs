using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Advances deterministic cutscene sequences from session updates.</summary>
public sealed class SequenceRunner
{
    private const int MaxStepsPerUpdate = 10000;
    private const double MovementTargetTolerance = 0.0001;
    private readonly QuestSession _session;
    private readonly SequenceStepExecutor _stepExecutor;
    private readonly SceneSpriteAnimationRunner _spriteAnimator;

    internal SequenceRunner(QuestSession session)
    {
        _session = session;
        _stepExecutor = new SequenceStepExecutor(session);
        _spriteAnimator = new SceneSpriteAnimationRunner(session);
    }

    internal void UpdateInternal(TimeSpan delta, List<QuestEvent> events)
    {
        var active = _session.State.ActiveSequences.Values
            .OrderBy(sequence => sequence.StartOrder)
            .ThenBy(sequence => sequence.Id.Value, StringComparer.Ordinal)
            .ToList();
        foreach (var sequence in active)
        {
            AdvanceSequence(sequence, delta, events);
        }
    }

    internal void CancelSceneScoped() => CancelWhere(scope => scope == SequenceScope.Scene);

    internal void CancelChapterScoped() => CancelWhere(scope => scope == SequenceScope.Chapter);

    internal void CancelAll() => _session.State.ActiveSequences.Clear();

    private void CancelWhere(Func<SequenceScope, bool> predicate)
    {
        var toRemove = new List<SequenceId>();
        foreach (var entry in _session.State.ActiveSequences)
        {
            if (predicate(entry.Value.Scope))
            {
                toRemove.Add(entry.Key);
            }
        }

        foreach (var id in toRemove)
        {
            _session.State.ActiveSequences.Remove(id);
        }
    }

    private void AdvanceSequence(ActiveSequenceState active, TimeSpan delta, List<QuestEvent> events)
    {
        var remaining = delta;
        var guard = 0;
        while (guard++ < MaxStepsPerUpdate && _session.State.ActiveSequences.ContainsKey(active.Id))
        {
            var sequence = _session.Definition.FindSequence(active.Id);
            if (sequence is null || active.StepIndex >= sequence.Steps.Count)
            {
                _session.State.ActiveSequences.Remove(active.Id);
                return;
            }

            if (!AdvanceStep(active, sequence.Steps[active.StepIndex], ref remaining, events))
            {
                return;
            }
        }
    }

    private bool AdvanceStep(
        ActiveSequenceState active,
        SequenceStep step,
        ref TimeSpan remaining,
        List<QuestEvent> events)
    {
        if (step is WaitStep wait)
        {
            return AdvanceWait(active, wait, ref remaining);
        }

        if (step is WaitUntilArrivedStep waitUntilArrived)
        {
            return AdvanceWaitUntilArrived(active, waitUntilArrived);
        }

        if (_spriteAnimator.TryAdvance(active, step, ref remaining, events, out var completed))
        {
            return completed;
        }

        if (step is RunDialogueStep runDialogue)
        {
            return AdvanceDialogueStep(active, runDialogue, events);
        }

        if (step is PursueActorStep pursue)
        {
            return AdvancePursueStep(active, pursue, events);
        }

        _stepExecutor.Execute(step, events);
        active.StepIndex++;
        active.StepElapsed = TimeSpan.Zero;
        active.WaitingForDialogue = false;
        return true;
    }

    private static bool AdvanceWait(ActiveSequenceState active, WaitStep wait, ref TimeSpan delta)
    {
        if (wait.Duration <= TimeSpan.Zero)
        {
            active.StepIndex++;
            active.StepElapsed = TimeSpan.Zero;
            return true;
        }

        var needed = wait.Duration - active.StepElapsed;
        if (delta < needed)
        {
            active.StepElapsed += delta;
            return false;
        }

        delta -= needed;
        active.StepIndex++;
        active.StepElapsed = TimeSpan.Zero;
        return true;
    }

    private bool AdvanceWaitUntilArrived(ActiveSequenceState active, WaitUntilArrivedStep step)
    {
        if (IsMoving(step.Actor ?? _session.State.Hero))
        {
            return false;
        }

        active.StepIndex++;
        active.StepElapsed = TimeSpan.Zero;
        return true;
    }

    private bool AdvanceDialogueStep(
        ActiveSequenceState active,
        RunDialogueStep step,
        List<QuestEvent> events)
    {
        if (!active.WaitingForDialogue)
        {
            active.WaitingForDialogue = true;
            _session.Flow.StartDialogue(step.Dialogue, events);
            return false;
        }

        if (_session.State.ActiveDialogue is not null)
        {
            return false;
        }

        active.WaitingForDialogue = false;
        active.StepIndex++;
        active.StepElapsed = TimeSpan.Zero;
        return true;
    }

    private bool AdvancePursueStep(
        ActiveSequenceState active,
        PursueActorStep step,
        List<QuestEvent> events)
    {
        var state = _session.State;
        if (!state.Actors.TryGetValue(step.Actor, out var pursuer) ||
            !state.Actors.TryGetValue(step.Target, out var target) ||
            !pursuer.Visible ||
            !target.Visible ||
            pursuer.Scene != target.Scene)
        {
            return false;
        }

        var scene = _session.Definition.FindScene(pursuer.Scene);
        if (scene is null)
        {
            return false;
        }

        var clippedTarget = MovementService.ClipToWalkable(scene, pursuer.Position, target.Position);
        var hasClearPath = clippedTarget.DistanceTo(target.Position) <= MovementTargetTolerance;
        var distance = pursuer.Position.DistanceTo(target.Position);
        if (hasClearPath && distance <= step.CaptureDistance)
        {
            _session.Flow.ApplyEffects(step.CaptureEffects, events);
            active.StepIndex++;
            active.StepElapsed = TimeSpan.Zero;
            return true;
        }

        if (clippedTarget.DistanceTo(pursuer.Position) <= MovementTargetTolerance)
        {
            pursuer.MovementTarget = null;
            return false;
        }

        if (pursuer.MovementTarget is not { } currentTarget ||
            currentTarget.DistanceTo(clippedTarget) > MovementTargetTolerance)
        {
            events.AddRange(_session.Movement.MoveActor(state, step.Actor, target.Position));
        }

        return false;
    }

    private bool IsMoving(ActorId actorId) =>
        _session.State.Actors.TryGetValue(actorId, out var actorState) && MovementService.IsMoving(actorState);
}
