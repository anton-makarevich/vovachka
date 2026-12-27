using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Shared reference checks for effect validators.</summary>
internal static class EffectValidationHelpers
{
    internal static void Add(
        List<QuestValidationError> errors,
        QuestValidationErrorCode code,
        string message,
        string owner) =>
        errors.Add(new QuestValidationError(code, message, owner));

    internal static void RequireIdentifier(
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

    internal static void RequireText(
        TextKey text,
        string kind,
        List<QuestValidationError> errors,
        string owner)
    {
        if (string.IsNullOrWhiteSpace(text.Value))
        {
            Add(errors, QuestValidationErrorCode.MissingTextKey, $"{owner}: {kind} key is empty.", owner);
        }
    }

    internal static void RequireItem(
        ItemId item,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindItem(item) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown item '{item}'.", owner);
        }
    }

    internal static void RequireItemCount(
        ItemId item,
        int count,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        RequireItem(item, definition, errors, owner);
        if (count < 1)
        {
            Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: item count must be positive.", owner);
        }
    }

    internal static void RequireHotspot(
        HotspotId hotspot,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindHotspot(hotspot) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown hotspot '{hotspot}'.", owner);
        }
    }

    internal static void RequireActor(
        ActorId actor,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindActor(actor) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown actor '{actor}'.", owner);
        }
    }

    internal static void RequireSceneAndSpawn(
        SceneId sceneId,
        SpawnId spawnId,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindScene(sceneId) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown scene '{sceneId}'.", owner);
            return;
        }

        if (definition.FindSpawn(sceneId, spawnId) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown spawn '{spawnId}' in scene '{sceneId}'.", owner);
        }
    }

    internal static void RequireConnection(
        SceneConnectionId connection,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindConnection(connection) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown connection '{connection}'.", owner);
        }
    }

    internal static void RequireDialogue(
        DialogueId dialogue,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindDialogue(dialogue) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown dialogue '{dialogue}'.", owner);
        }
    }

    internal static void RequireSequence(
        SequenceId sequence,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindSequence(sequence) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown sequence '{sequence}'.", owner);
        }
    }

    internal static void RequireChapter(
        ChapterId chapter,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindChapter(chapter) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown chapter '{chapter}'.", owner);
        }
    }

    internal static void RequireEnding(
        EndingId ending,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindEnding(ending) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown ending '{ending}'.", owner);
        }
    }

    internal static void RequireRule(
        RuleId rule,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindRule(rule) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown rule '{rule}'.", owner);
        }
    }
}
