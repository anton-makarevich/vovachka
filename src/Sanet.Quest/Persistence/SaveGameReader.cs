using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Reads snapshot records back into mutable quest state.</summary>
internal static class SaveGameReader
{
    internal static QuestState ToState(SaveGame save)
    {
        var state = CreateState(save);
        SaveGameTransientStateReader.Copy(save, state);
        CopyCollections(save, state);
        state.RestoreQuickItem(save.QuickItemId);
        CopyActors(save, state);
        CopyScenes(save, state);
        CopySequences(save, state);
        state.ChapterStart = save.ChapterCheckpoint is null
            ? null
            : SaveCheckpointReader.ToCheckpoint(save.ChapterCheckpoint);
        CopyVisited(save, state);
        return state;
    }

    private static QuestState CreateState(SaveGame save) => new()
    {
        WorldId = save.WorldId,
        WorldVersion = save.WorldVersion,
        Chapter = save.Chapter,
        CurrentScene = save.Scene,
        CurrentSpawn = save.Spawn,
        Hero = save.Hero!.Actor,
        Score = save.Score,
        Ending = save.Ending
    };

    private static void CopyCollections(SaveGame save, QuestState state)
    {
        foreach (var flag in save.Flags)
        {
            state.Flags.Add(flag);
        }

        foreach (var variable in save.Variables)
        {
            state.Variables[variable.Key] = variable.Value;
        }

        foreach (var item in save.Inventory)
        {
            state.Inventory.SetCount(item.Id, item.Count);
            if (item.Variables is null)
            {
                continue;
            }

            foreach (var variable in item.Variables)
            {
                state.Inventory.SetVariable(item.Id, variable.Key, variable.Value);
            }
        }

        foreach (var entry in save.Journal)
        {
            state.Journal.Add(entry);
        }
    }

    private static void CopyActors(SaveGame save, QuestState state)
    {
        state.Actors[save.Hero!.Actor] = SaveActorMapper.ToState(save.Hero);
        foreach (var actor in save.Actors)
        {
            state.Actors[actor.Key] = SaveActorMapper.ToState(actor.Value);
        }
    }

    private static void CopyScenes(SaveGame save, QuestState state)
    {
        foreach (var scene in save.SceneRuntime)
        {
            state.Scenes[scene.Key] = SaveSceneRuntimeMapper.ToState(scene.Value);
        }
    }

    private static void CopySequences(SaveGame save, QuestState state)
    {
        foreach (var sequence in save.ActiveSequences)
        {
            state.ActiveSequences[sequence.Id] = new ActiveSequenceState
            {
                Id = sequence.Id,
                StepIndex = sequence.StepIndex,
                Scope = sequence.Scope,
                OriginScene = sequence.OriginScene,
                StepElapsed = sequence.StepElapsed,
                StartOrder = sequence.StartOrder,
                WaitingForDialogue = sequence.WaitingForDialogue
            };
        }
    }

    private static void CopyVisited(SaveGame save, QuestState state)
    {
        foreach (var scene in save.VisitedScenes)
        {
            state.VisitedScenes.Add(scene);
        }

        foreach (var hotspot in save.VisitedHotspots)
        {
            state.VisitedHotspots.Add(hotspot);
        }
    }
}
