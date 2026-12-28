using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Validation;

/// <summary>Validates state and inventory effects.</summary>
internal static class StateEffectValidator
{
    internal static bool Validate(
        IQuestEffect effect,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        switch (effect)
        {
            case SetFlag flag:
                EffectValidationHelpers.RequireIdentifier(flag.Flag.Value, "flag", errors, owner);
                return true;
            case ClearFlag flag:
                EffectValidationHelpers.RequireIdentifier(flag.Flag.Value, "flag", errors, owner);
                return true;
            case SetVariable variable:
                EffectValidationHelpers.RequireIdentifier(variable.Variable.Value, "variable", errors, owner);
                return true;
            case AddVariable variable:
                EffectValidationHelpers.RequireIdentifier(variable.Variable.Value, "variable", errors, owner);
                return true;
            case AddScore:
                return true;
            case GiveItem give:
                EffectValidationHelpers.RequireItemCount(give.Item, give.Count, definition, errors, owner);
                return true;
            case RemoveItem remove:
                EffectValidationHelpers.RequireItemCount(remove.Item, remove.Count, definition, errors, owner);
                return true;
            case SetItemCount set:
                ValidateSetCount(set, definition, errors, owner);
                return true;
            case TransformItem transform:
                ValidateTransform(transform, definition, errors, owner);
                return true;
            case SetItemVariable setItemVariable:
                ValidateItemVariable(setItemVariable.Item, setItemVariable.Variable, definition, errors, owner);
                return true;
            case AddItemVariable addItemVariable:
                ValidateItemVariable(addItemVariable.Item, addItemVariable.Variable, definition, errors, owner);
                return true;
            default:
                return false;
        }
    }

    private static void ValidateSetCount(
        SetItemCount set,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireItem(set.Item, definition, errors, owner);
        if (set.Count < 0)
        {
            EffectValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: item count cannot be negative.", owner);
        }
    }

    private static void ValidateTransform(
        TransformItem transform,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireItemCount(transform.From, transform.FromCount, definition, errors, owner);
        EffectValidationHelpers.RequireItemCount(transform.To, transform.ToCount, definition, errors, owner);
    }

    private static void ValidateItemVariable(
        ItemId item,
        VariableId variable,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireItem(item, definition, errors, owner);
        EffectValidationHelpers.RequireIdentifier(variable.Value, "item variable", errors, owner);
    }
}
