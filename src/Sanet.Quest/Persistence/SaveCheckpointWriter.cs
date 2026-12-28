using Sanet.Quest.Core;
using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Maps chapter checkpoints into snapshot records.</summary>
internal static class SaveCheckpointWriter
{
    internal static SaveChapterCheckpoint ToSave(ChapterCheckpoint checkpoint)
    {
        var actors = new Dictionary<ActorId, SaveActor>();
        foreach (var entry in checkpoint.Actors)
        {
            actors[entry.Key] = SaveActorMapper.ToSave(entry.Key, entry.Value);
        }

        var scenes = new Dictionary<SceneId, SaveSceneRuntime>();
        foreach (var entry in checkpoint.Scenes)
        {
            scenes[entry.Key] = SaveSceneRuntimeMapper.ToSave(entry.Value);
        }

        return new SaveChapterCheckpoint(
            checkpoint.Chapter,
            checkpoint.Scene,
            checkpoint.Spawn,
            checkpoint.Hero,
            checkpoint.Flags.OrderBy(flag => flag.Value, StringComparer.Ordinal).ToList(),
            checkpoint.Variables.ToDictionary(entry => entry.Key, entry => entry.Value),
            checkpoint.Inventory
                .OrderBy(entry => entry.Key.Value, StringComparer.Ordinal)
                .Select(entry => SaveInventoryWriter.ToSave(
                    entry.Key,
                    entry.Value,
                    checkpoint.InventoryVariables.GetValueOrDefault(entry.Key)))
                .ToList(),
            actors,
            scenes,
            checkpoint.VisitedScenes.OrderBy(scene => scene.Value, StringComparer.Ordinal).ToList(),
            checkpoint.VisitedHotspots.OrderBy(hotspot => hotspot.Value, StringComparer.Ordinal).ToList(),
            checkpoint.Score,
            [.. checkpoint.Journal.Entries]);
    }
}
