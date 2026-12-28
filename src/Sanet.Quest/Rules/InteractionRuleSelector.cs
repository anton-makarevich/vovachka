using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Rules;

/// <summary>Builds and orders candidate rules for an interaction request.</summary>
internal sealed class InteractionRuleSelector
{
    private readonly QuestSession _session;

    internal InteractionRuleSelector(QuestSession session)
    {
        _session = session;
    }

    internal RuleCandidate? Select(InteractionRequest request, HotspotDefinition? hotspot, bool pureWalk)
    {
        var candidates = BuildCandidates(request, hotspot);
        candidates.Sort(CompareCandidates);
        foreach (var candidate in candidates)
        {
            if (pureWalk && candidate.Specificity is RuleSpecificity.SceneDefault or RuleSpecificity.WorldDefault)
            {
                continue;
            }

            if (_session.Flow.EvaluateConditions(candidate.Rule.Conditions))
            {
                return candidate;
            }
        }

        return null;
    }

    private List<RuleCandidate> BuildCandidates(InteractionRequest request, HotspotDefinition? hotspot)
    {
        var candidates = new List<RuleCandidate>();
        var order = 0;
        var scene = _session.State.CurrentScene;
        foreach (var rule in _session.Definition.Rules)
        {
            AddIfMatches(candidates, rule, request, scene, order++);
        }

        if (hotspot?.DefaultRules is not null)
        {
            foreach (var rule in hotspot.DefaultRules)
            {
                AddIfMatches(candidates, rule, request, scene, order++);
            }
        }

        AddConnectionCandidates(candidates, request, hotspot, scene, ref order);
        return candidates;
    }

    private void AddConnectionCandidates(
        List<RuleCandidate> candidates,
        InteractionRequest request,
        HotspotDefinition? hotspot,
        SceneId sceneId,
        ref int order)
    {
        var scene = _session.Definition.FindScene(sceneId);
        if (scene is null)
        {
            return;
        }

        foreach (var connection in scene.Connections)
        {
            if (request.Tool is null && IsHotspotConnection(connection, hotspot))
            {
                AddIfMatches(
                    candidates,
                    CreateConnectionRule(connection, RuleMatch.ForHotspot(hotspot!.Id)),
                    request,
                    sceneId,
                    order++,
                    connection.Id);
            }

            if (IsPortalCandidate(connection, request))
            {
                var portalMatch = request.Verb is null
                    ? RuleMatch.ForScene(sceneId)
                    : RuleMatch.ForScene(sceneId, verb: request.Verb);
                AddIfMatches(
                    candidates,
                    CreateConnectionRule(connection, portalMatch),
                    request,
                    sceneId,
                    order++,
                    connection.Id);
            }
        }
    }

    private static bool IsHotspotConnection(SceneConnectionDefinition connection, HotspotDefinition? hotspot) =>
        connection.Trigger == SceneConnectionTrigger.Hotspot &&
        hotspot is not null &&
        connection.TriggerHotspot == hotspot.Id;

    private static QuestRule CreateConnectionRule(
        SceneConnectionDefinition connection,
        RuleMatch match) =>
        new(
            new RuleId($"implicit.{connection.Id.Value}"),
            match,
            connection.Conditions,
            [new NavigateScene(connection.Id)]);

    private bool IsPortalCandidate(SceneConnectionDefinition connection, InteractionRequest request)
    {
        if (request.Tool is not null ||
            connection.Trigger != SceneConnectionTrigger.Portal ||
            connection.TriggerArea is null ||
            request.Target is not InteractionTarget.Scene sceneTarget)
        {
            return false;
        }

        if (request.Verb is not null &&
            _session.Definition.FindVerb(request.Verb.Value)?.AcceptsScenePosition != true)
        {
            return false;
        }

        return connection.TriggerArea.Contains(sceneTarget.Point);
    }

    private static void AddIfMatches(
        List<RuleCandidate> candidates,
        QuestRule rule,
        InteractionRequest request,
        SceneId sceneId,
        int order,
        SceneConnectionId? connectionId = null)
    {
        if (rule.Match is not null && RuleMatcher.Matches(rule, request, sceneId))
        {
            candidates.Add(new RuleCandidate(rule, RuleMatcher.Specificity(rule.Match), order, connectionId));
        }
    }

    private static int CompareCandidates(RuleCandidate left, RuleCandidate right)
    {
        var specificity = ((int)left.Specificity).CompareTo((int)right.Specificity);
        if (specificity != 0)
        {
            return specificity;
        }

        var priority = right.Rule.Priority.CompareTo(left.Rule.Priority);
        return priority != 0 ? priority : left.Order.CompareTo(right.Order);
    }
}
