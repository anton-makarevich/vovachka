using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;

namespace Sanet.Quest.Rules;

/// <summary>Validates interaction requests and resolves them to the first matching rule.</summary>
public sealed class InteractionResolver
{
    private const double RangeEpsilon = 0.0001;
    private readonly QuestSession _session;
    private readonly InteractionRuleSelector _selector;

    internal InteractionResolver(QuestSession session)
    {
        _session = session;
        _selector = new InteractionRuleSelector(session);
    }

    /// <summary>Resolves an interaction request into events, pending work or a rejection.</summary>
    public InteractionOutcome Resolve(InteractionRequest request)
    {
        _session.Flow.BeginCommand();
        if (request is null)
        {
            return _session.CompleteOutcome([], false, "request is null");
        }

        if (_session.Status == QuestStatus.Ended)
        {
            return _session.CompleteOutcome([], false, "game ended");
        }

        return _session.InputLocked
            ? _session.CompleteOutcome([], false, "input locked")
            : ResolveValidated(request);
    }

    /// <summary>Walks the hero to a scene point.</summary>
    public InteractionOutcome WalkTo(ScenePoint point)
    {
        _session.Flow.BeginCommand();
        if (_session.Status == QuestStatus.Ended)
        {
            return _session.CompleteOutcome([], false, "game ended");
        }

        if (_session.InputLocked)
        {
            return _session.CompleteOutcome([], false, "input locked");
        }

        return MoveToPoint(point);
    }

    private InteractionOutcome ResolveValidated(InteractionRequest request)
    {
        var error = ValidateRequest(
            request,
            out var hotspot,
            out var actorDefinition,
            out var actorState,
            out var verb);
        if (error is not null)
        {
            return _session.CompleteOutcome([], false, error);
        }

        var pureWalk = IsPureWalk(request, verb);
        var selected = _selector.Select(request, hotspot, pureWalk);
        if (selected is null)
        {
            if (!pureWalk)
            {
                return _session.CompleteOutcome([], false, "no matching rule");
            }

            return request.Target switch
            {
                InteractionTarget.Scene sceneTarget => MoveToPoint(sceneTarget.Point),
                InteractionTarget.Hotspot when request.Position is { } position => MoveToPoint(position),
                _ => _session.CompleteOutcome([], false, "no matching rule")
            };
        }

        return ApplySelected(request, selected, verb, hotspot, actorDefinition, actorState);
    }

    private string? ValidateRequest(
        InteractionRequest request,
        out HotspotDefinition? hotspot,
        out ActorDefinition? actorDefinition,
        out ActorState? actorState,
        out VerbDefinition? verb)
    {
        var targetError = InteractionTargetValidator.Validate(
            _session,
            request,
            out hotspot,
            out actorDefinition,
            out actorState);
        if (targetError is not null)
        {
            verb = null;
            return targetError;
        }

        verb = request.Verb is null ? null : _session.Definition.FindVerb(request.Verb.Value);
        if (request.Verb is not null && verb is null)
        {
            return "unknown verb";
        }

        var toolError = ValidateTool(request);
        return toolError;
    }

    private string? ValidateTool(InteractionRequest request)
    {
        if (request.Tool is null)
        {
            return null;
        }

        if (_session.Definition.FindItem(request.Tool.Value) is null)
        {
            return "unknown tool item";
        }

        return _session.State.Inventory.Contains(request.Tool.Value) ? null : "tool item is not owned";
    }

    private static bool IsPureWalk(InteractionRequest request, VerbDefinition? verb)
    {
        if (request.Tool is not null ||
            (request.Verb is not null && verb?.AcceptsScenePosition != true))
        {
            return false;
        }

        return request.Target is InteractionTarget.Scene ||
               (request.Target is InteractionTarget.Hotspot && request.Position is not null);
    }

    private InteractionOutcome ApplySelected(
        InteractionRequest request,
        RuleCandidate selected,
        VerbDefinition? verb,
        HotspotDefinition? hotspot,
        ActorDefinition? actorDefinition,
        ActorState? actorState)
    {
        var approach = ResolveApproach(request, selected.Rule.Approach, verb, hotspot, actorDefinition);
        if (approach == InteractionApproach.WalkOnly)
        {
            return HandleWalkOnly(request, hotspot, actorDefinition, actorState);
        }

        if (approach == InteractionApproach.WalkThenApply &&
            NeedsApproach(request.Target, hotspot, actorDefinition))
        {
            var walkResult = TryWalkThenApply(request, hotspot, actorDefinition, actorState, selected);
            if (walkResult is not null)
            {
                return walkResult;
            }
        }

        MarkHotspotVisited(request);
        var events = new List<QuestEvent>();
        _session.Flow.ApplyEffects(selected.Rule.Effects, events);
        return _session.CompleteOutcome(events, true);
    }

    private static InteractionApproach ResolveApproach(
        InteractionRequest request,
        InteractionApproach ruleApproach,
        VerbDefinition? verb,
        HotspotDefinition? hotspot,
        ActorDefinition? actor)
    {
        if (request.Approach != InteractionApproach.Auto)
        {
            return request.Approach;
        }

        if (ruleApproach != InteractionApproach.Auto)
        {
            return ruleApproach;
        }

        if (verb is not null && verb.DefaultApproach != InteractionApproach.Auto)
        {
            return verb.DefaultApproach;
        }

        return request.Tool is not null && (actor is not null || hotspot is not null)
            ? InteractionApproach.WalkThenApply
            : InteractionApproach.Immediate;
    }

    private static bool NeedsApproach(
        InteractionTarget target,
        HotspotDefinition? hotspot,
        ActorDefinition? actor) =>
        target switch
        {
            InteractionTarget.InventoryItem => false,
            InteractionTarget.Scene => true,
            InteractionTarget.Hotspot => hotspot?.ApproachPoint is not null,
            InteractionTarget.Actor => actor is not null,
            _ => false
        };

    private InteractionOutcome? TryWalkThenApply(
        InteractionRequest request,
        HotspotDefinition? hotspot,
        ActorDefinition? actorDefinition,
        ActorState? actorState,
        RuleCandidate selected)
    {
        var approachPoint = GetApproachPoint(request.Target, hotspot, actorDefinition, actorState);
        if (approachPoint is null)
        {
            return _session.CompleteOutcome([], false, "target has no approach point");
        }

        var range = GetInteractionRange(request.Target, hotspot, actorDefinition);
        var heroPosition = _session.State.HeroState.Position;
        if (heroPosition.DistanceTo(approachPoint.Value) <= range + RangeEpsilon)
        {
            return null;
        }

        var scene = _session.Definition.FindScene(_session.State.CurrentScene);
        if (scene is null ||
            MovementService.ClipToWalkable(scene, heroPosition, approachPoint.Value)
                .DistanceTo(approachPoint.Value) > range + RangeEpsilon)
        {
            return _session.CompleteOutcome([], false, "cannot move to target");
        }

        var events = new List<QuestEvent>();
        if (!_session.Actors.StartPendingInteraction(CreatePendingInteraction(selected), approachPoint.Value, events))
        {
            return _session.CompleteOutcome([], false, "cannot move to target");
        }

        MarkHotspotVisited(request);
        return _session.CompleteOutcome(events, true);
    }

    private static PendingInteractionState CreatePendingInteraction(RuleCandidate selected) =>
        selected.ConnectionId is not null
            ? new PendingInteractionState(ConnectionId: selected.ConnectionId)
            : new PendingInteractionState(RuleId: selected.Rule.Id);

    private InteractionOutcome HandleWalkOnly(
        InteractionRequest request,
        HotspotDefinition? hotspot,
        ActorDefinition? actorDefinition,
        ActorState? actorState)
    {
        if (request.Target is InteractionTarget.InventoryItem)
        {
            return _session.CompleteOutcome([], false, "cannot walk to an inventory item");
        }

        var point = GetApproachPoint(request.Target, hotspot, actorDefinition, actorState);
        if (point is null)
        {
            return _session.CompleteOutcome([], false, "target has no approach point");
        }

        var outcome = MoveToPoint(point.Value);
        if (outcome.Accepted)
        {
            MarkHotspotVisited(request);
        }

        return outcome;
    }

    private void MarkHotspotVisited(InteractionRequest request)
    {
        if (request.Target is InteractionTarget.Hotspot hotspot)
        {
            _session.State.VisitedHotspots.Add(hotspot.Id);
        }
    }

    private InteractionOutcome MoveToPoint(ScenePoint point)
    {
        var scene = _session.Definition.FindScene(_session.State.CurrentScene);
        if (scene is null || !scene.Extent.Contains(point))
        {
            return _session.CompleteOutcome([], false, "scene point is out of bounds");
        }

        if (!SceneWalkability.IsWalkable(scene, point))
        {
            return _session.CompleteOutcome([], false, "scene point is not walkable");
        }

        var events = new List<QuestEvent>();
        if (!_session.Actors.MoveHeroTo(point, events))
        {
            return _session.CompleteOutcome([], false, "cannot move to target");
        }

        return _session.CompleteOutcome(events, true);
    }

    private static ScenePoint? GetApproachPoint(
        InteractionTarget target,
        HotspotDefinition? hotspot,
        ActorDefinition? actorDefinition,
        ActorState? actorState) =>
        target switch
        {
            InteractionTarget.Hotspot => hotspot?.ApproachPoint,
            InteractionTarget.Actor => actorDefinition?.InteractionPoint ?? actorState?.Position,
            InteractionTarget.Scene scene => scene.Point,
            _ => null
        };

    private static double GetInteractionRange(
        InteractionTarget target,
        HotspotDefinition? hotspot,
        ActorDefinition? actorDefinition) =>
        target switch
        {
            InteractionTarget.Hotspot => hotspot?.InteractionRange ?? 0,
            InteractionTarget.Actor => actorDefinition?.InteractionRange ?? 0,
            _ => 0
        };
}
