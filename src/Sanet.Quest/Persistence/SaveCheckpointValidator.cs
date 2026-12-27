using Sanet.Quest.Definitions;

namespace Sanet.Quest.Persistence;

/// <summary>Validates the nested chapter checkpoint in a save snapshot.</summary>
internal static class SaveCheckpointValidator
{
    internal static SaveGameValidationError? Validate(
        QuestDefinition definition,
        SaveChapterCheckpoint? checkpoint)
    {
        if (checkpoint is null)
        {
            return null;
        }

        if (definition.FindChapter(checkpoint.Chapter) is null)
        {
            return Invalid($"Save checkpoint references unknown chapter '{checkpoint.Chapter}'.");
        }

        if (definition.FindScene(checkpoint.Scene) is null)
        {
            return Invalid($"Save checkpoint references unknown scene '{checkpoint.Scene}'.");
        }

        if (definition.FindSpawn(checkpoint.Scene, checkpoint.Spawn) is null)
        {
            return Invalid($"Save checkpoint references unknown spawn '{checkpoint.Spawn}' in scene '{checkpoint.Scene}'.");
        }

        if (definition.FindActor(checkpoint.Hero) is null)
        {
            return Invalid($"Save checkpoint references unknown hero actor '{checkpoint.Hero}'.");
        }

        var error = SaveSnapshotValueValidator.ValidateFlags(checkpoint.Flags, "checkpoint");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateVariables(checkpoint.Variables, "checkpoint");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateInventory(checkpoint.Inventory, definition, "checkpoint");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateJournal(checkpoint.Journal, "checkpoint");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateActors(checkpoint.Actors, definition, "checkpoint");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateSceneRuntime(checkpoint.SceneRuntime, definition, "checkpoint");
        if (error is not null)
        {
            return error;
        }

        error = SaveSnapshotValueValidator.ValidateSceneList(checkpoint.VisitedScenes, definition, "checkpoint");
        if (error is not null)
        {
            return error;
        }

        return SaveSnapshotValueValidator.ValidateHotspotList(checkpoint.VisitedHotspots, definition, "checkpoint");
    }

    private static SaveGameValidationError Invalid(string message) =>
        new(SaveGameErrorCode.InvalidSnapshot, message);
}
