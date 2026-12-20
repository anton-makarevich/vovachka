using Sanet.Quest;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal static class GameEventRouter
{
    internal static void ProcessOutcome(GameViewModel game, InteractionOutcome outcome)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(outcome);
        foreach (var questEvent in outcome.Events)
        {
            ProcessEvent(game, questEvent);
        }

        game.RefreshFromSession();
    }

    internal static void Update(GameViewModel game, TimeSpan delta)
    {
        ArgumentNullException.ThrowIfNull(game);
        var events = game.Quest.Session.Update(delta);
        foreach (var questEvent in events)
        {
            ProcessEvent(game, questEvent);
        }

        game.RefreshFromSession();
    }

    private static void ProcessEvent(GameViewModel game, QuestEvent questEvent)
    {
        if (questEvent is SnapshotChangedEvent)
        {
            game.RefreshFromSession();
        }

        SceneEventProjector.Process(game, game.Scene, questEvent);
        game.MessageLog.ProcessEvent(questEvent);
        game.Dialogue.ProcessEvent(questEvent);
        if (HostCueTranslator.Translate(questEvent) is { } cue)
        {
            game.RaiseHostCue(cue);
        }
    }
}
