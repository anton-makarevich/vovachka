using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Restores the chapter-start checkpoint for a chapter restart.</summary>
internal sealed class ChapterRestartRunner
{
    private readonly QuestSession _session;

    internal ChapterRestartRunner(QuestSession session)
    {
        _session = session;
    }

    internal void Restart(List<QuestEvent> events)
    {
        var checkpoint = _session.State.ChapterStart;
        if (checkpoint is null)
        {
            return;
        }

        _session.SetStatus(QuestStatus.Restarting);
        var previousScene = _session.State.CurrentScene;
        var previousSpawn = _session.State.CurrentSpawn;
        var previousPosition = _session.State.HeroState.Position;
        ChapterCheckpointStore.Restore(_session.State, checkpoint);
        QuestStateInitializer.AddMissingActors(_session.Definition, _session.State);
        _session.Actors.ClearPending();
        _session.State.ActiveSequences.Clear();
        _session.State.ActiveDialogue = null;
        _session.State.Ending = null;
        _session.SetStatus(QuestStatus.Running);
        if (previousScene != _session.State.CurrentScene ||
            previousSpawn != _session.State.CurrentSpawn)
        {
            events.Add(_session.Navigation.CreateRestartSceneChangedEvent(previousScene, previousPosition));
            _session.Flow.IncrementSceneChangeEpoch();
        }
    }
}
