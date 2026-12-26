using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Validation;

/// <summary>Validates effect references and structure.</summary>
internal static class QuestEffectValidator
{
    internal static void Validate(
        IQuestEffect? effect,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (effect is null)
        {
            EffectValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: effect is null.", owner);
            return;
        }

        if (StateEffectValidator.Validate(effect, definition, errors, owner) ||
            WorldEffectValidator.Validate(effect, definition, errors, owner) ||
            PresentationEffectValidator.Validate(effect, definition, errors, owner) ||
            ControlEffectValidator.Validate(effect, definition, errors, owner) ||
            FlowEffectValidator.Validate(effect, definition, errors, owner))
        {
            return;
        }
    }

    internal static void ValidateList(
        IReadOnlyList<IQuestEffect>? effects,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (effects is null)
        {
            return;
        }

        foreach (var effect in effects)
        {
            Validate(effect, definition, errors, owner);
        }
    }
}
