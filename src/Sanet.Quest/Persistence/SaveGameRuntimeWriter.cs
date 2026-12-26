using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Writes actors, scene runtime, sequences and dialogue into a snapshot.</summary>
internal static class SaveGameRuntimeWriter
{
    internal static SaveGame Apply(SaveGame save, QuestState state) => save with
    {
        Actors = SaveActorCollectionWriter.ToSave(state),
        SceneRuntime = SaveSceneRuntimeCollectionWriter.ToSave(state),
        ActiveSequences = SaveSequenceWriter.ToSave(state),
        ChapterCheckpoint = state.ChapterStart is null ? null : SaveCheckpointWriter.ToSave(state.ChapterStart),
        ActiveDialogue = state.ActiveDialogue is null
            ? null
            : new SaveActiveDialogue(state.ActiveDialogue.Dialogue, state.ActiveDialogue.NodeId)
    };
}
