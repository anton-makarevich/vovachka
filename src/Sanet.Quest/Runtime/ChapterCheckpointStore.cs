using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Captures and restores chapter checkpoint state.</summary>
internal static class ChapterCheckpointStore
{
    internal static ChapterCheckpoint Capture(QuestState state)
    {
        var checkpoint = new ChapterCheckpoint
        {
            Chapter = state.Chapter,
            Scene = state.CurrentScene,
            Spawn = state.CurrentSpawn,
            Hero = state.Hero,
            Score = state.Score,
            Journal = state.Journal.Clone()
        };
        checkpoint.Flags.UnionWith(state.Flags);
        CopyVariables(state, checkpoint);
        CopyInventory(state, checkpoint);
        CopyActors(state, checkpoint);
        CopyScenes(state, checkpoint);
        checkpoint.VisitedScenes.UnionWith(state.VisitedScenes);
        checkpoint.VisitedHotspots.UnionWith(state.VisitedHotspots);
        return checkpoint;
    }

    internal static void Restore(QuestState state, ChapterCheckpoint checkpoint)
    {
        state.Chapter = checkpoint.Chapter;
        state.CurrentScene = checkpoint.Scene;
        state.CurrentSpawn = checkpoint.Spawn;
        state.Flags.Clear();
        state.Flags.UnionWith(checkpoint.Flags);
        RestoreVariables(state, checkpoint);
        RestoreInventory(state, checkpoint);
        RestoreActors(state, checkpoint);
        RestoreScenes(state, checkpoint);
        state.VisitedScenes.Clear();
        state.VisitedScenes.UnionWith(checkpoint.VisitedScenes);
        state.VisitedHotspots.Clear();
        state.VisitedHotspots.UnionWith(checkpoint.VisitedHotspots);
        state.Score = checkpoint.Score;
        state.Journal.Clear();
        foreach (var entry in checkpoint.Journal.Entries)
        {
            state.Journal.Add(entry);
        }
    }

    private static void CopyVariables(QuestState state, ChapterCheckpoint checkpoint)
    {
        foreach (var variable in state.Variables)
        {
            checkpoint.Variables[variable.Key] = variable.Value;
        }
    }

    private static void CopyInventory(QuestState state, ChapterCheckpoint checkpoint)
    {
        foreach (var item in state.Inventory.Items)
        {
            checkpoint.Inventory[item.Key] = item.Value;
            var variables = state.Inventory.GetVariables(item.Key);
            if (variables.Count == 0)
            {
                continue;
            }

            checkpoint.InventoryVariables[item.Key] = variables.ToDictionary(
                entry => entry.Key,
                entry => entry.Value);
        }
    }

    private static void CopyActors(QuestState state, ChapterCheckpoint checkpoint)
    {
        foreach (var actor in state.Actors)
        {
            checkpoint.Actors[actor.Key] = actor.Value.Clone();
        }
    }

    private static void CopyScenes(QuestState state, ChapterCheckpoint checkpoint)
    {
        foreach (var scene in state.Scenes)
        {
            checkpoint.Scenes[scene.Key] = scene.Value.Clone();
        }
    }

    private static void RestoreVariables(QuestState state, ChapterCheckpoint checkpoint)
    {
        state.Variables.Clear();
        foreach (var variable in checkpoint.Variables)
        {
            state.Variables[variable.Key] = variable.Value;
        }
    }

    private static void RestoreInventory(QuestState state, ChapterCheckpoint checkpoint)
    {
        var quickItemId = state.QuickItemId;
        state.Inventory.Clear();
        foreach (var item in checkpoint.Inventory)
        {
            state.Inventory.SetCount(item.Key, item.Value);
            if (!checkpoint.InventoryVariables.TryGetValue(item.Key, out var variables))
            {
                continue;
            }

            foreach (var variable in variables)
            {
                state.Inventory.SetVariable(item.Key, variable.Key, variable.Value);
            }
        }

        state.RestoreQuickItem(quickItemId);
    }

    private static void RestoreActors(QuestState state, ChapterCheckpoint checkpoint)
    {
        state.Actors.Clear();
        foreach (var actor in checkpoint.Actors)
        {
            state.Actors[actor.Key] = actor.Value.Clone();
        }
    }

    private static void RestoreScenes(QuestState state, ChapterCheckpoint checkpoint)
    {
        state.Scenes.Clear();
        foreach (var scene in checkpoint.Scenes)
        {
            state.Scenes[scene.Key] = scene.Value.Clone();
        }
    }
}
