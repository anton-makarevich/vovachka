using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Maps chapter checkpoint snapshot records back into state.</summary>
internal static class SaveCheckpointReader
{
    internal static ChapterCheckpoint ToCheckpoint(SaveChapterCheckpoint save)
    {
        var checkpoint = new ChapterCheckpoint
        {
            Chapter = save.Chapter,
            Scene = save.Scene,
            Spawn = save.Spawn,
            Hero = save.Hero,
            Score = save.Score
        };
        foreach (var flag in save.Flags)
        {
            checkpoint.Flags.Add(flag);
        }

        CopyVariables(save, checkpoint);
        CopyInventory(save, checkpoint);
        CopyActors(save, checkpoint);
        CopyScenes(save, checkpoint);
        checkpoint.VisitedScenes.UnionWith(save.VisitedScenes);
        checkpoint.VisitedHotspots.UnionWith(save.VisitedHotspots);
        foreach (var entry in save.Journal)
        {
            checkpoint.Journal.Add(entry);
        }

        return checkpoint;
    }

    private static void CopyVariables(SaveChapterCheckpoint save, ChapterCheckpoint checkpoint)
    {
        foreach (var variable in save.Variables)
        {
            checkpoint.Variables[variable.Key] = variable.Value;
        }
    }

    private static void CopyInventory(SaveChapterCheckpoint save, ChapterCheckpoint checkpoint)
    {
        foreach (var item in save.Inventory)
        {
            checkpoint.Inventory[item.Id] = item.Count;
            if (item.Variables is null || item.Variables.Count == 0)
            {
                continue;
            }

            checkpoint.InventoryVariables[item.Id] = item.Variables.ToDictionary(
                entry => entry.Key,
                entry => entry.Value);
        }
    }

    private static void CopyActors(SaveChapterCheckpoint save, ChapterCheckpoint checkpoint)
    {
        foreach (var actor in save.Actors)
        {
            checkpoint.Actors[actor.Key] = SaveActorMapper.ToState(actor.Value);
        }
    }

    private static void CopyScenes(SaveChapterCheckpoint save, ChapterCheckpoint checkpoint)
    {
        foreach (var scene in save.SceneRuntime)
        {
            checkpoint.Scenes[scene.Key] = SaveSceneRuntimeMapper.ToState(scene.Value);
        }
    }
}
