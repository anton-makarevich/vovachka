using Sanet.Quest.Core;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Captures and restores the complete mutable quest state for atomic transitions.</summary>
internal sealed class QuestStateSnapshot
{
    private readonly ChapterId _chapter;
    private readonly SceneId _currentScene;
    private readonly SpawnId _currentSpawn;
    private readonly HashSet<FlagId> _flags;
    private readonly Dictionary<VariableId, int> _variables;
    private readonly InventoryState _inventory;
    private readonly Dictionary<ActorId, ActorState> _actors;
    private readonly Dictionary<SceneId, SceneRuntimeState> _scenes;
    private readonly Dictionary<SequenceId, ActiveSequenceState> _activeSequences;
    private readonly ChapterCheckpoint? _chapterStart;
    private readonly ItemId? _quickItemId;
    private readonly HashSet<SceneId> _visitedScenes;
    private readonly HashSet<HotspotId> _visitedHotspots;
    private readonly int _score;
    private readonly JournalState _journal;
    private readonly ActiveDialogueState? _activeDialogue;
    private readonly PendingInteractionState? _pendingInteraction;
    private readonly EndingId? _ending;

    private QuestStateSnapshot(QuestState state)
    {
        _chapter = state.Chapter;
        _currentScene = state.CurrentScene;
        _currentSpawn = state.CurrentSpawn;
        _flags = [.. state.Flags];
        _variables = state.Variables.ToDictionary(entry => entry.Key, entry => entry.Value);
        _inventory = state.Inventory.Clone();
        _actors = CloneActors(state.Actors);
        _scenes = CloneScenes(state.Scenes);
        _activeSequences = CloneSequences(state.ActiveSequences);
        _chapterStart = state.ChapterStart;
        _quickItemId = state.QuickItemId;
        _visitedScenes = [.. state.VisitedScenes];
        _visitedHotspots = [.. state.VisitedHotspots];
        _score = state.Score;
        _journal = state.Journal.Clone();
        _activeDialogue = state.ActiveDialogue is null
            ? null
            : new ActiveDialogueState
            {
                Dialogue = state.ActiveDialogue.Dialogue,
                NodeId = state.ActiveDialogue.NodeId
            };
        _pendingInteraction = state.PendingInteraction;
        _ending = state.Ending;
    }

    internal static QuestStateSnapshot Capture(QuestState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return new QuestStateSnapshot(state);
    }

    internal void Restore(QuestState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        state.Chapter = _chapter;
        state.CurrentScene = _currentScene;
        state.CurrentSpawn = _currentSpawn;
        state.Flags.Clear();
        state.Flags.UnionWith(_flags);
        state.Variables.Clear();
        CopyVariables(state);
        state.Inventory.Clear();
        foreach (var item in _inventory.Items)
        {
            state.Inventory.SetCount(item.Key, item.Value);
            foreach (var variable in _inventory.GetVariables(item.Key))
            {
                state.Inventory.SetVariable(item.Key, variable.Key, variable.Value);
            }
        }

        state.RestoreQuickItem(_quickItemId);
        state.Actors.Clear();
        foreach (var actor in _actors)
        {
            state.Actors[actor.Key] = actor.Value.Clone();
        }

        state.Scenes.Clear();
        foreach (var scene in _scenes)
        {
            state.Scenes[scene.Key] = scene.Value.Clone();
        }

        state.ActiveSequences.Clear();
        foreach (var sequence in _activeSequences)
        {
            state.ActiveSequences[sequence.Key] = CloneSequence(sequence.Value);
        }

        state.ChapterStart = _chapterStart;
        state.VisitedScenes.Clear();
        state.VisitedScenes.UnionWith(_visitedScenes);
        state.VisitedHotspots.Clear();
        state.VisitedHotspots.UnionWith(_visitedHotspots);
        state.Score = _score;
        state.Journal.Clear();
        foreach (var entry in _journal.Entries)
        {
            state.Journal.Add(entry);
        }

        state.ActiveDialogue = _activeDialogue is null
            ? null
            : new ActiveDialogueState
            {
                Dialogue = _activeDialogue.Dialogue,
                NodeId = _activeDialogue.NodeId
            };
        state.PendingInteraction = _pendingInteraction;
        state.Ending = _ending;
    }

    private void CopyVariables(QuestState state)
    {
        foreach (var variable in _variables)
        {
            state.Variables[variable.Key] = variable.Value;
        }
    }

    private static Dictionary<ActorId, ActorState> CloneActors(Dictionary<ActorId, ActorState> actors)
    {
        var clone = new Dictionary<ActorId, ActorState>();
        foreach (var actor in actors)
        {
            clone[actor.Key] = actor.Value.Clone();
        }

        return clone;
    }

    private static Dictionary<SceneId, SceneRuntimeState> CloneScenes(Dictionary<SceneId, SceneRuntimeState> scenes)
    {
        var clone = new Dictionary<SceneId, SceneRuntimeState>();
        foreach (var scene in scenes)
        {
            clone[scene.Key] = scene.Value.Clone();
        }

        return clone;
    }

    private static Dictionary<SequenceId, ActiveSequenceState> CloneSequences(
        Dictionary<SequenceId, ActiveSequenceState> sequences)
    {
        var clone = new Dictionary<SequenceId, ActiveSequenceState>();
        foreach (var sequence in sequences)
        {
            clone[sequence.Key] = CloneSequence(sequence.Value);
        }

        return clone;
    }

    private static ActiveSequenceState CloneSequence(ActiveSequenceState sequence) => new()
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
