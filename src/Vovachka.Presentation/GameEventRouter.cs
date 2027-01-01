using Sanet.Quest.Core;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal static class GameEventRouter
{
    private const double StepIntervalSeconds = 0.25;

    internal static void ProcessOutcome(GameViewModel game, InteractionOutcome outcome)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(outcome);
        ProcessEvents(game, outcome.Events);
        ReopenInventoryAfterDialogue(game);
        game.RefreshFromSession();
        UpdateSceneAmbience(game);
        game.NotifyChapterScope();
    }

    internal static void Update(GameViewModel game, TimeSpan delta)
    {
        ArgumentNullException.ThrowIfNull(game);
        var session = game.Quest.Session;
        var sequenceProgress = ComputeSequenceProgress(session.State);
        var events = session.Update(delta);
        if (!session.IsPaused && session.Status != QuestStatus.Ended)
        {
            game.MessageLog.Update(delta);
        }

        var requiresFullRefresh = RequiresFullRefresh(events) ||
                                  sequenceProgress != ComputeSequenceProgress(session.State);
        ProcessEvents(game, events);
        ReopenInventoryAfterDialogue(game);
        if (requiresFullRefresh)
        {
            game.RefreshFromSession();
        }
        else
        {
            game.RefreshFrameState();
        }

        UpdateSceneAmbience(game);
        game.NotifyChapterScope();
        UpdateWalkingStep(game, delta);
    }

    internal static void UpdateSceneAmbience(GameViewModel game)
    {
        if (!game.HasHostCueSubscribers)
        {
            game.ActiveAmbienceCue = null;
            return;
        }

        if (game.Session.Status == QuestStatus.Ended)
        {
            game.ActiveAmbienceCue = null;
            return;
        }

        var definition = game.Quest.Definition;
        var state = game.Session.State;
        var scene = definition.FindScene(state.CurrentScene);
        var chapter = definition.FindChapter(state.Chapter);
        var cue = scene?.AmbienceCue ?? chapter?.AmbienceCue;
        var cueValue = cue?.Value;
        if (string.Equals(cueValue, game.ActiveAmbienceCue, StringComparison.Ordinal))
        {
            return;
        }

        game.ActiveAmbienceCue = cueValue;
        if (cue is { } activeCue)
        {
            game.RaiseHostCue(new MusicHostCue(activeCue));
        }
        else
        {
            game.RaiseHostCue(new StopMusicHostCue());
        }
    }

    private static void UpdateWalkingStep(GameViewModel game, TimeSpan delta)
    {
        var session = game.Session;
        var state = session.State;
        if (session.IsPaused ||
            session.Status != QuestStatus.Running ||
            !state.Actors.TryGetValue(state.Hero, out var hero) ||
            !hero.Visible ||
            hero.MovementTarget is null)
        {
            game.StepElapsedSeconds = 0;
            return;
        }

        game.StepElapsedSeconds += delta.TotalSeconds;
        while (game.StepElapsedSeconds >= StepIntervalSeconds)
        {
            game.StepElapsedSeconds -= StepIntervalSeconds;
            game.RaiseHostCue(new SoundHostCue(AudioCues.Step, false));
        }
    }

    internal static void ProcessStartupEvents(GameViewModel game)
    {
        ArgumentNullException.ThrowIfNull(game);
        ProcessEvents(game, game.Quest.Session.StartupEvents);
    }

    private static void ProcessEvents(GameViewModel game, IReadOnlyList<QuestEvent> events)
    {
        for (var index = 0; index < events.Count; index++)
        {
            ProcessEvent(game, events[index], HasEndGameEventAfter(events, index));
        }
    }

    private static void ProcessEvent(
        GameViewModel game,
        QuestEvent questEvent,
        bool logMessageDuringDialogue = false)
    {
        if (questEvent is SnapshotChangedEvent)
        {
            game.RefreshFromSession();
        }

        SceneEventProjector.Process(game.Quest, game.Scene, questEvent);
        game.Dialogue.ProcessEvent(questEvent);
        if (questEvent is not ShowMessageEvent message ||
            message.FeedOnly ||
            logMessageDuringDialogue ||
            !game.Dialogue.IsActive)
        {
            game.MessageLog.ProcessEvent(questEvent);
        }

        if (HostCueTranslator.Translate(questEvent) is { } cue)
        {
            game.RaiseHostCue(cue);
        }
    }

    private static void ReopenInventoryAfterDialogue(GameViewModel game)
    {
        if (!game.Dialogue.IsActive)
        {
            game.Inventory.ReopenAfterDialogueIfNeeded();
        }
    }

    private static bool HasEndGameEventAfter(IReadOnlyList<QuestEvent> events, int index)
    {
        for (var next = index + 1; next < events.Count; next++)
        {
            if (events[next] is EndGameEvent)
            {
                return true;
            }
        }

        return false;
    }

    private static bool RequiresFullRefresh(IReadOnlyList<QuestEvent> events)
    {
        foreach (var questEvent in events)
        {
            if (questEvent is not (MoveActorEvent or PlaceActorEvent or SetActorVisibleEvent or ActorArrivedEvent or SceneSpriteMovedEvent))
            {
                return true;
            }
        }

        return false;
    }

    private static int ComputeSequenceProgress(QuestState state)
    {
        var hash = state.ActiveSequences.Count;
        foreach (var entry in state.ActiveSequences)
        {
            hash = unchecked((hash * 397) ^ StringComparer.Ordinal.GetHashCode(entry.Key.Value));
            hash = unchecked((hash * 397) ^ entry.Value.StepIndex);
            hash = unchecked((hash * 397) ^ (entry.Value.WaitingForDialogue ? 1 : 0));
        }

        return hash;
    }
}
