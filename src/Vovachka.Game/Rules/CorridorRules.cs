using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds Act I interaction rules for the corridor.</summary>
internal static class CorridorRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        ToiletLookRule(),
        ToiletUseRule(),
        ToiletAlreadyDoneRule(),
        BathLookRule(),
        BathUseRule(),
        KitchenLookRule(),
        KitchenUseRule(),
        ExitLookRule(),
        ExitUseRule(),
        ExitWalkRule()
    ];

    private static QuestRule ToiletLookRule() =>
        new(
            RuleIds.CorridorToiletLook,
            RuleMatch.ForHotspot(Hotspots.CorridorToilet, Verbs.Look),
            Effects: [new ShowMessage(Texts.CorridorToiletLook)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule ToiletUseRule() =>
        new(
            RuleIds.CorridorToiletUse,
            RuleMatch.ForHotspot(Hotspots.CorridorToilet, Verbs.Use),
            Conditions: [new FlagClear(Flags.ToiletDone)],
            Effects: [new StartSequence(Sequences.CorridorToilet)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule ToiletAlreadyDoneRule() =>
        new(
            RuleIds.CorridorToiletAlreadyDone,
            RuleMatch.ForHotspot(Hotspots.CorridorToilet, Verbs.Use),
            Conditions: [new FlagSet(Flags.ToiletDone)],
            Effects: [new ShowMessage(Texts.CorridorToiletAlreadyDone)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule BathLookRule() =>
        new(
            RuleIds.CorridorBathLook,
            RuleMatch.ForHotspot(Hotspots.CorridorBath, Verbs.Look),
            Effects: [new ShowMessage(Texts.CorridorBathLook)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule BathUseRule() =>
        new(
            RuleIds.CorridorBathUse,
            RuleMatch.ForHotspot(Hotspots.CorridorBath, Verbs.Use),
            Effects: [new ShowMessage(Texts.CorridorBathUse)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule KitchenLookRule() =>
        new(
            RuleIds.CorridorKitchenLook,
            RuleMatch.ForHotspot(Hotspots.CorridorKitchen, Verbs.Look),
            Effects: [new ShowMessage(Texts.CorridorKitchenLook)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule KitchenUseRule() =>
        new(
            RuleIds.CorridorKitchenUse,
            RuleMatch.ForHotspot(Hotspots.CorridorKitchen, Verbs.Use),
            Effects: [new ShowMessage(Texts.CorridorKitchenUse)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule ExitLookRule() =>
        new(
            RuleIds.CorridorExitHallLook,
            RuleMatch.ForHotspot(Hotspots.CorridorExitHall, Verbs.Look),
            Effects: [new ShowMessage(Texts.CorridorExitHallLook)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule ExitUseRule() =>
        new(
            RuleIds.CorridorExitHallUse,
            RuleMatch.ForHotspot(Hotspots.CorridorExitHall, Verbs.Use),
            Effects: [new NavigateScene(Connections.CorridorToHall)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule ExitWalkRule() =>
        new(
            RuleIds.CorridorExitHallWalk,
            RuleMatch.ForHotspot(Hotspots.CorridorExitHall, Verbs.Walk),
            Effects: [new NavigateScene(Connections.CorridorToHall)],
            Approach: InteractionApproach.WalkThenApply);
}
