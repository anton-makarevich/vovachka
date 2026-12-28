using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;

namespace Sanet.Quest.Validation;

/// <summary>Validates condition references and structure.</summary>
internal static class QuestConditionValidator
{
    internal static void Validate(
        IQuestCondition? condition,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (condition is null)
        {
            Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: condition is null.", owner);
            return;
        }

        if (!ValidateBasic(condition, definition, errors, owner) &&
            !ValidateComposite(condition, definition, errors, owner) &&
            !ValidateVisited(condition, definition, errors, owner))
        {
            // Custom IQuestCondition implementations are opaque to the engine validator.
        }
    }

    internal static void ValidateList(
        IReadOnlyList<IQuestCondition>? conditions,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (conditions is null)
        {
            return;
        }

        foreach (var condition in conditions)
        {
            Validate(condition, definition, errors, owner);
        }
    }

    private static bool ValidateBasic(
        IQuestCondition condition,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        switch (condition)
        {
            case FlagSet flagSet:
                RequireIdentifier(flagSet.Flag.Value, "flag", errors, owner);
                return true;
            case FlagClear flagClear:
                RequireIdentifier(flagClear.Flag.Value, "flag", errors, owner);
                return true;
            case VariableEquals equals:
                RequireIdentifier(equals.Variable.Value, "variable", errors, owner);
                return true;
            case VariableAtLeast atLeast:
                RequireIdentifier(atLeast.Variable.Value, "variable", errors, owner);
                return true;
            case VariableAtMost atMost:
                RequireIdentifier(atMost.Variable.Value, "variable", errors, owner);
                return true;
            case HasItem hasItem:
                ValidateHasItem(hasItem, definition, errors, owner);
                return true;
            case ItemVariableEquals equals:
                ValidateItemVariable(equals.Item, equals.Variable, definition, errors, owner);
                return true;
            case ItemVariableAtLeast atLeast:
                ValidateItemVariable(atLeast.Item, atLeast.Variable, definition, errors, owner);
                return true;
            case ItemVariableAtMost atMost:
                ValidateItemVariable(atMost.Item, atMost.Variable, definition, errors, owner);
                return true;
            case SceneIs sceneIs:
                ValidateSceneIs(sceneIs, definition, errors, owner);
                return true;
            case ChapterIs chapterIs:
                ValidateChapterIs(chapterIs, definition, errors, owner);
                return true;
            default:
                return false;
        }
    }

    private static bool ValidateComposite(
        IQuestCondition condition,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        switch (condition)
        {
            case AllOf allOf:
                ValidateCompositeChildren(allOf.Conditions, definition, errors, owner, "AllOf");
                return true;
            case AnyOf anyOf:
                ValidateCompositeChildren(anyOf.Conditions, definition, errors, owner, "AnyOf");
                return true;
            case NotCondition not:
                Validate(not.Condition, definition, errors, owner);
                return true;
            default:
                return false;
        }
    }

    private static bool ValidateVisited(
        IQuestCondition condition,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (condition is not Visited visited)
        {
            return false;
        }

        if (visited.Scene is null && visited.Hotspot is null)
        {
            Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: Visited requires a scene or hotspot.", owner);
        }

        if (visited.Scene is not null && definition.FindScene(visited.Scene.Value) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown scene '{visited.Scene.Value}'.", owner);
        }

        if (visited.Hotspot is not null && definition.FindHotspot(visited.Hotspot.Value) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown hotspot '{visited.Hotspot.Value}'.", owner);
        }

        return true;
    }

    private static void ValidateHasItem(
        HasItem hasItem,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindItem(hasItem.Item) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown item '{hasItem.Item}'.", owner);
        }

        if (hasItem.MinCount < 0)
        {
            Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: HasItem min count cannot be negative.", owner);
        }
    }

    private static void ValidateItemVariable(
        ItemId item,
        VariableId variable,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindItem(item) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown item '{item}'.", owner);
        }

        RequireIdentifier(variable.Value, "item variable", errors, owner);
    }

    private static void ValidateSceneIs(
        SceneIs sceneIs,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindScene(sceneIs.Scene) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown scene '{sceneIs.Scene}'.", owner);
        }
    }

    private static void ValidateChapterIs(
        ChapterIs chapterIs,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindChapter(chapterIs.Chapter) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown chapter '{chapterIs.Chapter}'.", owner);
        }
    }

    private static void ValidateCompositeChildren(
        IReadOnlyList<IQuestCondition>? conditions,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner,
        string kind)
    {
        if (conditions is null || conditions.Count == 0)
        {
            Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: {kind} requires conditions.", owner);
            return;
        }

        ValidateList(conditions, definition, errors, owner);
    }

    private static void RequireIdentifier(
        string? value,
        string kind,
        List<QuestValidationError> errors,
        string owner)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            Add(errors, QuestValidationErrorCode.InvalidOrDuplicateId, $"{owner}: {kind} id is empty.", owner);
        }
    }

    private static void Add(
        List<QuestValidationError> errors,
        QuestValidationErrorCode code,
        string message,
        string owner) =>
        errors.Add(new QuestValidationError(code, message, owner));
}
