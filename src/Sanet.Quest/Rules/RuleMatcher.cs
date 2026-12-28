using Sanet.Quest.Core;

namespace Sanet.Quest.Rules;

/// <summary>Matches interaction rules and computes their ordering key.</summary>
internal static class RuleMatcher
{
    internal static bool Matches(QuestRule rule, InteractionRequest request, SceneId currentScene)
    {
        var match = rule.Match;
        if (match.Scene is not null && match.Scene.Value != currentScene)
        {
            return false;
        }

        if (!MatchesTarget(match, request.Target))
        {
            return false;
        }

        if (match.Verb is not null && request.Verb != match.Verb)
        {
            return false;
        }

        if (match.Tool is not null && request.Tool != match.Tool)
        {
            return false;
        }

        if (match.Tool is null && match.Verb is not null && request.Tool is not null)
        {
            return false;
        }

        return true;
    }

    internal static RuleSpecificity Specificity(RuleMatch match)
    {
        var hasTarget = match.Hotspot is not null || match.Actor is not null || match.InventoryItem is not null;
        if (hasTarget)
        {
            if (match.Tool is not null)
            {
                return RuleSpecificity.TargetTool;
            }

            return match.Verb is not null ? RuleSpecificity.TargetVerb : RuleSpecificity.TargetDefault;
        }

        if (match.Tool is not null)
        {
            return RuleSpecificity.SceneTool;
        }

        if (match.Verb is not null)
        {
            return RuleSpecificity.SceneVerb;
        }

        return match.Scene is not null ? RuleSpecificity.SceneDefault : RuleSpecificity.WorldDefault;
    }

    private static bool MatchesTarget(RuleMatch match, InteractionTarget target)
    {
        if (target is InteractionTarget.Hotspot hotspot)
        {
            return MatchesHotspot(match, hotspot.Id);
        }

        if (target is InteractionTarget.Actor actor)
        {
            return MatchesActor(match, actor.Id);
        }

        if (target is InteractionTarget.InventoryItem item)
        {
            return MatchesInventoryItem(match, item.Id);
        }

        return target is InteractionTarget.Scene && HasNoTarget(match);
    }

    private static bool MatchesHotspot(RuleMatch match, HotspotId id) =>
        match.Actor is null && match.InventoryItem is null &&
        (match.Hotspot is null || match.Hotspot == id);

    private static bool MatchesActor(RuleMatch match, ActorId id) =>
        match.Hotspot is null && match.InventoryItem is null &&
        (match.Actor is null || match.Actor == id);

    private static bool MatchesInventoryItem(RuleMatch match, ItemId id) =>
        match.Hotspot is null && match.Actor is null &&
        (match.InventoryItem is null || match.InventoryItem == id);

    private static bool HasNoTarget(RuleMatch match) =>
        match.Hotspot is null && match.Actor is null && match.InventoryItem is null;
}
