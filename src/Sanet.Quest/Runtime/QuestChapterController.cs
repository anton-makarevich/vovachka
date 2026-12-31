using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Handles chapter lifecycle, endings and chapter restart.</summary>
internal sealed class QuestChapterController
{
    private readonly QuestSession _session;

    internal QuestChapterController(QuestSession session)
    {
        _session = session;
    }

    internal void CaptureCheckpoint() =>
        _session.State.ChapterStart = ChapterCheckpointStore.Capture(_session.State);

    internal void StartChapter(ChapterId chapterId, List<QuestEvent> events)
    {
        if (_session.Status == QuestStatus.Ended)
        {
            return;
        }

        var chapter = _session.Definition.FindChapter(chapterId);
        var startScene = chapter is null ? null : _session.Definition.FindScene(chapter.StartScene);
        if (chapter is null || startScene is null)
        {
            return;
        }

        var spawn = QuestStateInitializer.ResolveStartSpawn(_session.Definition, chapter, startScene);
        if (spawn is null || !_session.Flow.EvaluateConditions(spawn.Conditions))
        {
            return;
        }

        var needsNavigation = _session.State.CurrentScene != startScene.Id ||
                              _session.State.CurrentSpawn != spawn.Id;
        var snapshot = needsNavigation ? QuestStateSnapshot.Capture(_session.State) : null;
        var previousChapter = _session.State.Chapter;
        _session.State.Chapter = chapterId;
        if (previousChapter != chapterId)
        {
            _session.Sequences.CancelChapterScoped();
        }

        if (needsNavigation &&
            !_session.Navigation.NavigateToInternal(
                startScene.Id,
                spawn.Id,
                SceneTransitionStyle.Fade,
                SceneNavigationCause.ChapterTransition,
                events))
        {
            snapshot!.Restore(_session.State);
            return;
        }

        _session.Flow.ApplyEffects(chapter.StartEffects, events);
        CaptureCheckpoint();
    }

    internal void EndChapter(List<QuestEvent> events)
    {
        var chapter = _session.Definition.FindChapter(_session.State.Chapter);
        if (chapter?.NextChapter is not null)
        {
            StartChapter(chapter.NextChapter.Value, events);
        }
    }

    internal void EndGame(EndingId endingId, List<QuestEvent> events)
    {
        var ending = _session.Definition.FindEnding(endingId);
        if (ending?.TextSequence is not null)
        {
            foreach (var text in ending.TextSequence)
            {
                events.Add(new ShowMessageEvent(text));
            }
        }

        events.Add(new EndGameEvent(endingId, ending?.Kind ?? EndingKind.Success));
        _session.State.Ending = endingId;
        _session.SetStatus(QuestStatus.Ended);
        _session.Actors.ClearPending();
        _session.State.ActiveDialogue = null;
        _session.State.ActiveSequences.Clear();
        if (_session.State.Actors.TryGetValue(_session.State.Hero, out var hero))
        {
            hero.MovementTarget = null;
        }
    }

    internal void RestartChapter(List<QuestEvent> events)
    {
        var checkpoint = _session.State.ChapterStart;
        if (checkpoint is null)
        {
            return;
        }

        _session.SetStatus(QuestStatus.Restarting);
        var previousScene = _session.State.CurrentScene;
        var previousSpawn = _session.State.CurrentSpawn;
        ChapterCheckpointStore.Restore(_session.State, checkpoint);
        QuestStateInitializer.AddMissingActors(_session.Definition, _session.State);
        _session.Actors.ClearPending();
        _session.State.ActiveSequences.Clear();
        _session.State.ActiveDialogue = null;
        _session.State.Ending = null;
        _session.SetStatus(QuestStatus.Running);
        if (previousScene != _session.State.CurrentScene || previousSpawn != _session.State.CurrentSpawn)
        {
            events.Add(new SceneChangedEvent(
                previousScene,
                _session.State.CurrentScene,
                _session.State.CurrentSpawn,
                SceneTransitionStyle.Instant,
                SceneNavigationCause.Restart));
            _session.Flow.IncrementSceneChangeEpoch();
        }
    }
}
