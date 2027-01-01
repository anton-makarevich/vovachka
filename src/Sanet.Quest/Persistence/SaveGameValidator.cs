using Sanet.Quest.Definitions;

namespace Sanet.Quest.Persistence;

/// <summary>Validates save snapshot version, world compatibility and snapshot integrity.</summary>
internal static class SaveGameValidator
{
    internal static SaveGameValidationError? Validate(QuestDefinition definition, SaveGame save)
    {
        var metadataError = ValidateMetadata(definition, save);
        if (metadataError is not null)
        {
            return metadataError;
        }

        var referenceError = ValidateReferences(definition, save);
        if (referenceError is not null)
        {
            return referenceError;
        }

        var dialogueError = ValidateActiveDialogue(definition, save.ActiveDialogue);
        if (dialogueError is not null)
        {
            return dialogueError;
        }

        return ValidateCollections(definition, save);
    }

    private static SaveGameValidationError? ValidateMetadata(QuestDefinition definition, SaveGame save)
    {
        if (save.FormatVersion != SaveGame.CurrentFormatVersion)
        {
            return new SaveGameValidationError(
                SaveGameErrorCode.UnsupportedFormatVersion,
                $"Unsupported save format version {save.FormatVersion}.");
        }

        if (!string.Equals(save.WorldId, definition.WorldId, StringComparison.Ordinal))
        {
            return new SaveGameValidationError(
                SaveGameErrorCode.WorldMismatch,
                $"Save world '{save.WorldId}' does not match world '{definition.WorldId}'.");
        }

        if (save.WorldVersion != definition.FormatVersion)
        {
            return new SaveGameValidationError(
                SaveGameErrorCode.UnsupportedWorldVersion,
                $"Unsupported world version {save.WorldVersion}; expected {definition.FormatVersion}.");
        }

        return null;
    }

    private static SaveGameValidationError? ValidateReferences(QuestDefinition definition, SaveGame save)
    {
        if (save.Hero is null)
        {
            return Invalid("Save snapshot does not contain hero state.");
        }

        if (definition.FindActor(save.Hero.Actor) is null)
        {
            return Invalid($"Save snapshot references unknown hero actor '{save.Hero.Actor}'.");
        }

        if (definition.FindScene(save.Hero.Scene) is null)
        {
            return Invalid($"Save snapshot hero references unknown scene '{save.Hero.Scene}'.");
        }

        var heroStateError = SaveSnapshotValueValidator.ValidateActorState(
            save.Hero,
            save.Hero.Actor,
            definition,
            "save hero");
        if (heroStateError is not null)
        {
            return heroStateError;
        }

        if (definition.FindChapter(save.Chapter) is null)
        {
            return Invalid($"Save snapshot references unknown chapter '{save.Chapter}'.");
        }

        if (definition.FindScene(save.Scene) is null)
        {
            return Invalid($"Save snapshot references unknown scene '{save.Scene}'.");
        }

        if (definition.FindSpawn(save.Scene, save.Spawn) is null)
        {
            return Invalid($"Save snapshot references unknown spawn '{save.Spawn}' in scene '{save.Scene}'.");
        }

        return save.Ending is not null && definition.FindEnding(save.Ending.Value) is null
            ? Invalid($"Save snapshot references unknown ending '{save.Ending.Value}'.")
            : null;
    }

    private static SaveGameValidationError? ValidateActiveDialogue(
        QuestDefinition definition,
        SaveActiveDialogue? activeDialogue)
    {
        if (activeDialogue is null)
        {
            return null;
        }

        var dialogue = definition.FindDialogue(activeDialogue.Dialogue);
        if (dialogue is null)
        {
            return Invalid($"Save snapshot references unknown active dialogue '{activeDialogue.Dialogue}'.");
        }

        if (string.IsNullOrWhiteSpace(activeDialogue.NodeId))
        {
            return Invalid("Save snapshot active dialogue node id is empty.");
        }

        return dialogue.Nodes.Any(node => node.Id == activeDialogue.NodeId)
            ? null
            : Invalid($"Save snapshot active dialogue references unknown node '{activeDialogue.NodeId}'.");
    }

    private static SaveGameValidationError? ValidateCollections(QuestDefinition definition, SaveGame save)
    {
        var error = SaveSnapshotValueValidator.ValidateFlags(save.Flags, "save");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateVariables(save.Variables, "save");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateInventory(save.Inventory, definition, "save");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateQuickItem(save.QuickItemId, save.Inventory, definition, "save");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateJournal(save.Journal, "save");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateActors(save.Actors, definition, "save");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateSceneRuntime(save.SceneRuntime, definition, "save");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateActiveSequences(save.ActiveSequences, definition, "save");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateSceneList(save.VisitedScenes, definition, "save");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateHotspotList(save.VisitedHotspots, definition, "save");
        if (error is not null)
        {
            return error;
        }

        error = SavePendingInteractionValidator.Validate(save.PendingInteraction, definition);
        if (error is not null)
        {
            return error;
        }

        return SaveCheckpointValidator.Validate(definition, save.ChapterCheckpoint);
    }

    private static SaveGameValidationError Invalid(string message) =>
        new(SaveGameErrorCode.InvalidSnapshot, message);
}
