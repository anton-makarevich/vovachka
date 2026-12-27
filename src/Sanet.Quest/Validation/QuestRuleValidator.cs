using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;

namespace Sanet.Quest.Validation;

/// <summary>Validates interaction rules and fallback coverage.</summary>
internal static class QuestRuleValidator
{
    internal static void Validate(QuestDefinition definition, List<QuestValidationError> errors)
    {
        var ruleIds = new HashSet<RuleId>();
        var allRules = new List<QuestRule>();
        ValidateRuleSet(definition.Rules, definition, errors, ruleIds, allRules);
        foreach (var scene in definition.Scenes)
        {
            foreach (var hotspot in scene.Hotspots)
            {
                if (hotspot.DefaultRules is not null)
                {
                    ValidateRuleSet(hotspot.DefaultRules, definition, errors, ruleIds, allRules);
                }
            }
        }

        ValidateFallbacks(allRules, errors);
    }

    private static void ValidateRuleSet(
        IReadOnlyList<QuestRule> rules,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        HashSet<RuleId> ruleIds,
        List<QuestRule> allRules)
    {
        foreach (var rule in rules)
        {
            ValidateRule(rule, definition, errors, ruleIds);
            allRules.Add(rule);
        }
    }

    private static void ValidateRule(
        QuestRule rule,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        HashSet<RuleId> ruleIds)
    {
        var owner = rule.Id.Value;
        if (string.IsNullOrWhiteSpace(owner))
        {
            Add(errors, QuestValidationErrorCode.InvalidOrDuplicateId, "Rule id is empty.", owner);
        }
        else if (!ruleIds.Add(rule.Id))
        {
            Add(errors, QuestValidationErrorCode.InvalidOrDuplicateId, $"Duplicate rule id '{owner}'.", owner);
        }

        if (rule.Match is null)
        {
            Add(errors, QuestValidationErrorCode.InvalidRuleMatch, $"Rule '{owner}' has no match.", owner);
        }
        else
        {
            ValidateMatch(rule.Match, definition, errors, owner);
        }

        QuestConditionValidator.ValidateList(rule.Conditions, definition, errors, owner);
        QuestEffectValidator.ValidateList(rule.Effects, definition, errors, owner);
        if (!Enum.IsDefined(rule.Approach))
        {
            Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Rule '{owner}' has an unknown approach.", owner);
        }
    }

    private static void ValidateMatch(
        RuleMatch match,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        var targetCount = (match.Hotspot is null ? 0 : 1) +
                          (match.Actor is null ? 0 : 1) +
                          (match.InventoryItem is null ? 0 : 1);
        if (targetCount > 1)
        {
            Add(errors, QuestValidationErrorCode.InvalidRuleMatch, $"Rule '{owner}' matches multiple target kinds.", owner);
        }

        if (match.Scene is not null && definition.FindScene(match.Scene.Value) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"Rule '{owner}' references unknown scene '{match.Scene.Value}'.", owner);
        }

        ValidateHotspotMatch(match, definition, errors, owner);
        if (match.Actor is not null && definition.FindActor(match.Actor.Value) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"Rule '{owner}' references unknown actor '{match.Actor.Value}'.", owner);
        }

        if (match.InventoryItem is not null && definition.FindItem(match.InventoryItem.Value) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"Rule '{owner}' references unknown inventory item '{match.InventoryItem.Value}'.", owner);
        }

        if (match.Verb is not null && definition.FindVerb(match.Verb.Value) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"Rule '{owner}' references unknown verb '{match.Verb.Value}'.", owner);
        }

        if (match.Tool is not null && definition.FindItem(match.Tool.Value) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"Rule '{owner}' references unknown tool '{match.Tool.Value}'.", owner);
        }
    }

    private static void ValidateHotspotMatch(
        RuleMatch match,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (match.Hotspot is null)
        {
            return;
        }

        var hotspot = definition.FindHotspot(match.Hotspot.Value);
        if (hotspot is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"Rule '{owner}' references unknown hotspot '{match.Hotspot.Value}'.", owner);
            return;
        }

        if (match.Scene is not null && hotspot.Scene != match.Scene.Value)
        {
            Add(errors, QuestValidationErrorCode.InvalidRuleMatch, $"Rule '{owner}' hotspot is not in the matched scene.", owner);
        }
    }

    private static void ValidateFallbacks(List<QuestRule> rules, List<QuestValidationError> errors)
    {
        var hasWorldDefault = rules.Exists(rule => rule.Match is not null && IsWorldDefault(rule.Match));
        foreach (var rule in rules)
        {
            if (rule.Match is null || !IsSpecific(rule.Match))
            {
                continue;
            }

            if (hasWorldDefault)
            {
                continue;
            }

            if (HasTargetFallback(rule.Match, rules) || HasSceneFallback(rule.Match, rules))
            {
                continue;
            }

            Add(
                errors,
                QuestValidationErrorCode.MissingFallbackRule,
                $"Rule '{rule.Id}' has no target, scene or world fallback rule.",
                rule.Id.Value);
        }
    }

    private static bool HasTargetFallback(RuleMatch match, List<QuestRule> rules)
    {
        if (match.Hotspot is null && match.Actor is null && match.InventoryItem is null)
        {
            return false;
        }

        return rules.Exists(candidate =>
            candidate.Match is not null &&
            candidate.Match.Hotspot == match.Hotspot &&
            candidate.Match.Actor == match.Actor &&
            candidate.Match.InventoryItem == match.InventoryItem &&
            candidate.Match.Verb is null &&
            candidate.Match.Tool is null);
    }

    private static bool HasSceneFallback(RuleMatch match, List<QuestRule> rules)
    {
        if (match.Scene is null)
        {
            return false;
        }

        return rules.Exists(candidate =>
            candidate.Match is not null &&
            candidate.Match.Scene == match.Scene &&
            candidate.Match.Hotspot is null &&
            candidate.Match.Actor is null &&
            candidate.Match.InventoryItem is null &&
            candidate.Match.Verb is null &&
            candidate.Match.Tool is null);
    }

    private static bool IsWorldDefault(RuleMatch match) =>
        match.Scene is null &&
        match.Hotspot is null &&
        match.Actor is null &&
        match.InventoryItem is null &&
        match.Verb is null &&
        match.Tool is null;

    private static bool IsSpecific(RuleMatch match) => match.Verb is not null || match.Tool is not null;

    private static void Add(
        List<QuestValidationError> errors,
        QuestValidationErrorCode code,
        string message,
        string owner) =>
        errors.Add(new QuestValidationError(code, message, owner));
}
