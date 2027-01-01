using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Handles actor placement, movement, visibility and pending walk interactions.</summary>
internal sealed class QuestActorOperations
{
    private readonly QuestSession _session;

    internal QuestActorOperations(QuestSession session)
    {
        _session = session;
    }

    internal bool HasPendingInteraction => _session.State.PendingInteraction is not null;

    internal bool StartPendingInteraction(
        PendingInteractionState pending,
        ScenePoint target,
        List<QuestEvent> events)
    {
        if (!MoveHeroTo(target, events))
        {
            return false;
        }

        _session.State.PendingInteraction = pending;
        return true;
    }

    internal void ApplyPendingArrival(List<QuestEvent> events)
    {
        var pending = _session.State.PendingInteraction;
        if (pending is null || IsHeroMoving())
        {
            return;
        }

        _session.State.PendingInteraction = null;
        var effects = ResolvePendingEffects(pending);
        if (effects is not null)
        {
            _session.Flow.ApplyEffects(effects, events);
        }
    }

    internal void ClearPending() => _session.State.PendingInteraction = null;

    internal void ClearAllMovementTargets()
    {
        foreach (var actor in _session.State.Actors.Values)
        {
            actor.MovementTarget = null;
        }
    }

    private IReadOnlyList<IQuestEffect>? ResolvePendingEffects(PendingInteractionState pending)
    {
        if (pending.ConnectionId is not null)
        {
            return [new NavigateScene(pending.ConnectionId.Value)];
        }

        return pending.RuleId is not null
            ? _session.Definition.FindRule(pending.RuleId.Value)?.Effects
            : null;
    }

    internal void MoveActor(ActorId actor, ScenePoint target, List<QuestEvent> events) =>
        events.AddRange(_session.Movement.MoveActor(_session.State, actor, target));

    internal bool MoveHeroTo(ScenePoint point, List<QuestEvent> events)
    {
        var moved = _session.Movement.MoveActor(_session.State, _session.State.Hero, point);
        events.AddRange(moved);
        return moved.Count > 0;
    }

    internal void PlaceActor(
        ActorId actor,
        SceneId scene,
        ScenePoint point,
        Facing? facing,
        bool? visible,
        SceneEdge? entryEdge,
        List<QuestEvent> events)
    {
        if (!_session.State.Actors.TryGetValue(actor, out var actorState))
        {
            return;
        }

        var previousScene = actorState.Scene;
        var previousPosition = actorState.Position;
        if (scene != previousScene)
        {
            var entry = ResolveEntry(scene, point, entryEdge);
            actorState.RecordSceneTransition(
                new SceneTransition(previousScene, previousPosition, scene, entry));
        }

        actorState.Scene = scene;
        actorState.Position = point;
        actorState.MovementTarget = null;
        actorState.PursuitState = null;
        if (facing is not null)
        {
            actorState.Facing = facing.Value;
        }

        events.Add(new PlaceActorEvent(actor, scene, point, facing));
        if (visible is not null)
        {
            actorState.Visible = visible.Value;
            events.Add(new SetActorVisibleEvent(actor, visible.Value));
        }

        if (scene != previousScene)
        {
            _session.Sequences.ClearPursuitMovementTowardTarget(actor);
        }
    }

    private SceneEntry ResolveEntry(SceneId sceneId, ScenePoint point, SceneEdge? entryEdge)
    {
        var scene = _session.Definition.FindScene(sceneId);
        return scene is null
            ? new SceneEntry(entryEdge ?? SceneEdge.Left, point)
            : SceneEntryResolver.Resolve(scene, point, entryEdge);
    }

    internal void SetActorVisible(ActorId actor, bool visible, List<QuestEvent> events)
    {
        if (!_session.State.Actors.TryGetValue(actor, out var actorState))
        {
            return;
        }

        actorState.Visible = visible;
        events.Add(new SetActorVisibleEvent(actor, visible));
    }

    internal bool IsHotspotVisible(HotspotDefinition hotspot)
    {
        if (_session.State.Scenes.TryGetValue(hotspot.Scene, out var runtime) &&
            runtime.Hotspots.TryGetValue(hotspot.Id, out var hotspotState) &&
            hotspotState.VisibleOverride is not null)
        {
            return hotspotState.VisibleOverride.Value;
        }

        return _session.Flow.EvaluateConditions(hotspot.VisibleWhen);
    }

    internal bool IsHotspotEnabled(HotspotDefinition hotspot)
    {
        if (_session.State.Scenes.TryGetValue(hotspot.Scene, out var runtime) &&
            runtime.Hotspots.TryGetValue(hotspot.Id, out var hotspotState) &&
            hotspotState.EnabledOverride is not null)
        {
            return hotspotState.EnabledOverride.Value;
        }

        return _session.Flow.EvaluateConditions(hotspot.EnabledWhen);
    }

    internal bool IsHeroMoving() =>
        _session.State.Actors.TryGetValue(_session.State.Hero, out var hero) && MovementService.IsMoving(hero);
}
