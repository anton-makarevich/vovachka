using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Tests.Fixtures;

internal static class Act1TestDriver
{
    internal static readonly DateTimeOffset FixedNow = new(2026, 2, 3, 4, 5, 6, TimeSpan.Zero);

    internal static QuestSession NewSession(DateTimeOffset? now = null, bool dismissIntro = true)
    {
        var session = new QuestSession(VovachkaWorld.Create(), new QuestClock(now ?? FixedNow));
        if (dismissIntro)
        {
            DismissIntro(session);
        }

        return session;
    }

    internal static void DismissIntro(QuestSession session)
    {
        if (session.State.ActiveDialogue?.Dialogue != Dialogues.GrandfatherLetter)
        {
            return;
        }

        session.ContinueDialogue();
    }

    internal static InteractionOutcome Act(
        QuestSession session,
        VerbId verb,
        InteractionTarget target,
        ItemId? tool = null,
        List<QuestEvent>? events = null)
    {
        var outcome = session.Interact(new InteractionRequest(verb, tool, target));
        events?.AddRange(outcome.Events);
        var driven = Drive(session);
        events?.AddRange(driven);
        return outcome;
    }

    internal static List<QuestEvent> Drive(QuestSession session, int maxSteps = 32)
    {
        var events = new List<QuestEvent>();
        for (var step = 0;
             step < maxSteps && session.Status == QuestStatus.Running && (session.IsBusy || session.InputLocked);
             step++)
        {
            events.AddRange(session.Update(TimeSpan.FromSeconds(5)));
        }

        return events;
    }

    internal static void Walk(QuestSession session, ScenePoint point, List<QuestEvent>? events = null)
    {
        var outcome = session.WalkTo(point);
        events?.AddRange(outcome.Events);
        events?.AddRange(Drive(session));
    }

    internal static void AcquireBagAndCloseWardrobe(QuestSession session)
    {
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallWardrobe));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallWardrobeInterior));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallWardrobeDoor));
    }

    internal static void AcquirePencil(QuestSession session)
    {
        AcquireBagAndCloseWardrobe(session);
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitBedroom));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomPencil));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomExitHall));
    }

    internal static void CompleteAct1ToStreet(QuestSession session)
    {
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitLiving));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingDoor));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingKey));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingDoorClose));
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.LivingExitHall));
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitCorridor));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorToilet));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorToiletSeat));
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.CorridorExitHall));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitStreet), tool: Items.Key);
    }

    internal static void AcquireHammer(QuestSession session)
    {
        AcquireBagAndCloseWardrobe(session);
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitBedroom));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomHammer));
    }

    internal static void AcquireKey(QuestSession session)
    {
        AcquireBagAndCloseWardrobe(session);
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitLiving));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingDoor));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingKey));
    }

    internal static void ReturnFromLivingToHall(QuestSession session)
    {
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.LivingExitHall));
    }

    internal static void ReturnFromBedroomToHall(QuestSession session)
    {
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomExitHall));
    }
}
