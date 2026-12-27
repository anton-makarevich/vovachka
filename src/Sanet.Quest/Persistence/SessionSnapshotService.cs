using Sanet.Quest.Definitions;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Creates and reads save snapshots for a session.</summary>
internal static class SessionSnapshotService
{
    internal static SaveGame Create(QuestState state, QuestClock clock)
    {
        var save = SaveGameMetadataWriter.Create(state, clock.UtcNow);
        save = SaveGameStateWriter.Apply(save, state);
        save = SaveGameRuntimeWriter.Apply(save, state);
        return SavePendingInteractionWriter.Apply(save, state);
    }

    internal static bool TryRead(
        QuestDefinition definition,
        SaveGame save,
        out QuestState? state,
        out SaveGameValidationError? error)
    {
        state = null;
        error = null;
        if (save is null)
        {
            error = new SaveGameValidationError(SaveGameErrorCode.InvalidSnapshot, "Save snapshot is null.");
            return false;
        }

        error = SaveGameValidator.Validate(definition, save);
        if (error is not null)
        {
            return false;
        }

        state = SaveGameReader.ToState(save);
        return true;
    }
}
