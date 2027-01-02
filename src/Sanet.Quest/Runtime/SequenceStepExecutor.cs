using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Quest.Runtime;

/// <summary>Executes synchronous sequence steps against a session.</summary>
internal sealed class SequenceStepExecutor
{
    private readonly QuestSession _session;

    internal SequenceStepExecutor(QuestSession session)
    {
        _session = session;
    }

    internal void Execute(SequenceStep step, List<QuestEvent> events)
    {
        if (ExecuteMovementStep(step, events) ||
            ExecutePresentationStep(step, events) ||
            ExecuteEffectsStep(step, events))
        {
            return;
        }

        ExecuteFlowStep(step, events);
    }

    private bool ExecuteMovementStep(SequenceStep step, List<QuestEvent> events)
    {
        switch (step)
        {
            case MoveActorStep move:
                _session.Actors.MoveActor(move.Actor, move.Target, events);
                return true;
            case PlaceActorStep place:
                _session.Actors.PlaceActor(
                    place.Actor,
                    place.Scene,
                    place.Point,
                    place.Facing,
                    place.Visible,
                    place.EntryEdge,
                    events);
                return true;
            case SetActorVisibleStep visible:
                _session.Actors.SetActorVisible(visible.Actor, visible.Visible, events);
                return true;
            case PlayAnimationStep animation:
                events.Add(new PlayAnimationEvent(animation.Cue, animation.Actor));
                return true;
            default:
                return false;
        }
    }

    private static bool ExecutePresentationStep(SequenceStep step, List<QuestEvent> events)
    {
        switch (step)
        {
            case ShowMessageStep message:
                events.Add(new ShowMessageEvent(message.Text, message.Speaker));
                return true;
            case PlaySoundStep sound:
                events.Add(new PlaySoundEvent(sound.Cue, sound.Loop));
                return true;
            case PlayMusicStep music:
                events.Add(new PlayMusicEvent(music.Cue));
                return true;
            default:
                return false;
        }
    }

    private bool ExecuteEffectsStep(SequenceStep step, List<QuestEvent> events)
    {
        if (step is not ApplyEffectsStep apply)
        {
            return false;
        }

        _session.Flow.ApplyEffects(apply.Effects, events);
        return true;
    }

    private void ExecuteFlowStep(SequenceStep step, List<QuestEvent> events)
    {
        switch (step)
        {
            case NavigateSceneStep navigate:
                _session.Flow.NavigateConnection(navigate.Connection, events, SceneNavigationCause.Scripted);
                break;
            case ChangeSceneStep change:
                _session.Flow.NavigateTo(change.Scene, change.Spawn, change.Style, change.Cause, events);
                break;
            case StartChapterStep startChapter:
                _session.Chapters.StartChapter(startChapter.Chapter, events);
                break;
            case EndChapterStep:
                _session.Chapters.EndChapter(events);
                break;
            case EndGameStep endGame:
                _session.Chapters.EndGame(endGame.Ending, events);
                break;
            case RestartChapterStep:
                _session.Chapters.RestartChapter(events);
                break;
        }
    }
}
