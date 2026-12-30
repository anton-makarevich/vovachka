using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Validation;

/// <summary>Validates flow and rule-composition effects.</summary>
internal static class FlowEffectValidator
{
    internal static bool Validate(
        IQuestEffect effect,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        switch (effect)
        {
            case NavigateScene navigate:
                EffectValidationHelpers.RequireConnection(navigate.Connection, definition, errors, owner);
                return true;
            case ChangeScene change:
                ValidateChangeScene(change, definition, errors, owner);
                return true;
            case StartDialogue dialogue:
                EffectValidationHelpers.RequireDialogue(dialogue.Dialogue, definition, errors, owner);
                return true;
            case StartSequence sequence:
                EffectValidationHelpers.RequireSequence(sequence.Sequence, definition, errors, owner);
                return true;
            case StartChapter chapter:
                EffectValidationHelpers.RequireChapter(chapter.Chapter, definition, errors, owner);
                return true;
            case EndChapter:
                return true;
            case EndGame ending:
                EffectValidationHelpers.RequireEnding(ending.Ending, definition, errors, owner);
                return true;
            case RestartChapter:
                return true;
            case StopAllSequences:
                return true;
            case RunRule rule:
                EffectValidationHelpers.RequireRule(rule.Rule, definition, errors, owner);
                return true;
            case RunRules rules:
                ValidateRules(rules.Rules, definition, errors, owner);
                return true;
            default:
                return false;
        }
    }

    private static void ValidateChangeScene(
        ChangeScene change,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireSceneAndSpawn(change.Scene, change.Spawn, definition, errors, owner);
        if (!Enum.IsDefined(change.Style))
        {
            EffectValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: unknown scene transition style.", owner);
        }

        if (!Enum.IsDefined(change.Cause))
        {
            EffectValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: unknown navigation cause.", owner);
        }
    }

    private static void ValidateRules(
        IReadOnlyList<RuleId>? rules,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (rules is null)
        {
            return;
        }

        foreach (var rule in rules)
        {
            EffectValidationHelpers.RequireRule(rule, definition, errors, owner);
        }
    }
}
