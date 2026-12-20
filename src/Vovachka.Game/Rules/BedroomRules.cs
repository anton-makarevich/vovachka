using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds Act I interaction rules for the bedroom.</summary>
internal static class BedroomRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        HammerLookRule(),
        HammerTakeRule(),
        HammerNeedBagRule(),
        LampLookRule(),
        LampOnRule(),
        LampOffRule(),
        ExitLookRule(),
        ExitUseRule(),
        ExitWalkRule()
    ];

    private static QuestRule HammerLookRule() =>
        new(
            RuleIds.BedroomHammerLook,
            RuleMatch.ForHotspot(Hotspots.BedroomHammer, Verbs.Look),
            Effects: [new ShowMessage(Texts.BedroomHammerLook)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule HammerTakeRule() =>
        new(
            RuleIds.BedroomHammerTake,
            RuleMatch.ForHotspot(Hotspots.BedroomHammer, Verbs.Use),
            Conditions: [new FlagSet(Flags.BagAcquired)],
            Effects: [new StartSequence(Sequences.BedroomHammerTake)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule HammerNeedBagRule() =>
        new(
            RuleIds.BedroomHammerNeedBag,
            RuleMatch.ForHotspot(Hotspots.BedroomHammer, Verbs.Use),
            Conditions: [new FlagClear(Flags.BagAcquired)],
            Effects: [new ShowMessage(Texts.BedroomHammerNeedBag)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule LampLookRule() =>
        new(
            RuleIds.BedroomLampLook,
            RuleMatch.ForHotspot(Hotspots.BedroomLamp, Verbs.Look),
            Effects: [new ShowMessage(Texts.BedroomLampLook)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule LampOnRule() =>
        new(
            RuleIds.BedroomLampOn,
            RuleMatch.ForHotspot(Hotspots.BedroomLamp, Verbs.Use),
            Conditions: [new FlagClear(Flags.BedroomLampOn)],
            Effects: [new StartSequence(Sequences.BedroomLamp)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule LampOffRule() =>
        new(
            RuleIds.BedroomLampOff,
            RuleMatch.ForHotspot(Hotspots.BedroomLamp, Verbs.Use),
            Conditions: [new FlagSet(Flags.BedroomLampOn)],
            Effects: [new ClearFlag(Flags.BedroomLampOn), new ShowMessage(Texts.BedroomLampOff)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule ExitLookRule() =>
        new(
            RuleIds.BedroomExitHallLook,
            RuleMatch.ForHotspot(Hotspots.BedroomExitHall, Verbs.Look),
            Effects: [new ShowMessage(Texts.BedroomExitHallLook)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule ExitUseRule() =>
        new(
            RuleIds.BedroomExitHallUse,
            RuleMatch.ForHotspot(Hotspots.BedroomExitHall, Verbs.Use),
            Effects: [new NavigateScene(Connections.BedroomToHall)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule ExitWalkRule() =>
        new(
            RuleIds.BedroomExitHallWalk,
            RuleMatch.ForHotspot(Hotspots.BedroomExitHall, Verbs.Walk),
            Effects: [new NavigateScene(Connections.BedroomToHall)],
            Approach: InteractionApproach.WalkThenApply);
}
