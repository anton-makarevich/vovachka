using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Validation;

/// <summary>Validates conditional effects.</summary>
internal static class ControlEffectValidator
{
    internal static bool Validate(
        IQuestEffect effect,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (effect is not Conditional conditional)
        {
            return false;
        }

        QuestConditionValidator.Validate(conditional.Condition, definition, errors, owner);
        QuestEffectValidator.ValidateList(conditional.ThenEffects, definition, errors, owner);
        QuestEffectValidator.ValidateList(conditional.ElseEffects, definition, errors, owner);
        return true;
    }
}
