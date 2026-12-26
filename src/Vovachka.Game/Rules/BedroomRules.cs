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
        LampUseRule(),
        LampHammerRule(),
        LampSwitchLookRule(),
        LampSwitchUseRule(),
        LampSwitchAlreadyOnRule(),
        WardrobeLookRule(),
        WardrobeUseRule(),
        WardrobeHammerRule(),
        TableLookRule(),
        TableUseRule(),
        TableHammerRule(),
        BookLookRule(),
        BookUseRule(),
        FloorLookRule(),
        FloorUseRule(),
        ExitLookRule(),
        ExitUseRule(),
        ExitWalkRule()
    ];

    private static QuestRule HammerLookRule() =>
        MessageRule(RuleIds.BedroomHammerLook, Hotspots.BedroomHammer, Verbs.Look, Texts.BedroomHammerLook);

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
        MessageRule(RuleIds.BedroomLampLook, Hotspots.BedroomLamp, Verbs.Look, Texts.BedroomLampLook);

    private static QuestRule LampUseRule() =>
        NoOpRule(RuleIds.BedroomLampUse, Hotspots.BedroomLamp, Verbs.Use);

    private static QuestRule LampHammerRule() =>
        ToolMessageRule(RuleIds.BedroomLampHammer, Hotspots.BedroomLamp, Items.Hammer, Texts.BedroomLampHammer);

    private static QuestRule LampSwitchLookRule() =>
        NoOpRule(RuleIds.BedroomLampSwitchLook, Hotspots.BedroomLampSwitch, Verbs.Look);

    private static QuestRule LampSwitchUseRule() =>
        new(
            RuleIds.BedroomLampSwitchUse,
            RuleMatch.ForHotspot(Hotspots.BedroomLampSwitch, Verbs.Use),
            Conditions: [new FlagClear(Flags.BedroomLampOn)],
            Effects: [new StartSequence(Sequences.BedroomLamp)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule LampSwitchAlreadyOnRule() =>
        new(
            RuleIds.BedroomLampSwitchAlreadyOn,
            RuleMatch.ForHotspot(Hotspots.BedroomLampSwitch, Verbs.Use),
            Conditions: [new FlagSet(Flags.BedroomLampOn)],
            Effects: [new ShowMessage(Texts.BedroomLampAlreadyOn)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule WardrobeLookRule() =>
        MessageRule(RuleIds.BedroomWardrobeLook, Hotspots.BedroomWardrobe, Verbs.Look, Texts.BedroomWardrobeLook);

    private static QuestRule WardrobeUseRule() =>
        MessageRule(RuleIds.BedroomWardrobeUse, Hotspots.BedroomWardrobe, Verbs.Use, Texts.BedroomWardrobeUse);

    private static QuestRule WardrobeHammerRule() =>
        ToolMessageRule(RuleIds.BedroomWardrobeHammer, Hotspots.BedroomWardrobe, Items.Hammer, Texts.WardrobeHammer);

    private static QuestRule TableLookRule() =>
        MessageRule(RuleIds.BedroomTableLook, Hotspots.BedroomTable, Verbs.Look, Texts.BedroomTableLook);

    private static QuestRule TableUseRule() =>
        MessageRule(RuleIds.BedroomTableUse, Hotspots.BedroomTable, Verbs.Use, Texts.BedroomTableUse);

    private static QuestRule TableHammerRule() =>
        ToolMessageRule(RuleIds.BedroomTableHammer, Hotspots.BedroomTable, Items.Hammer, Texts.BedroomTableHammer);

    private static QuestRule BookLookRule() =>
        MessageRule(RuleIds.BedroomBookLook, Hotspots.BedroomBook, Verbs.Look, Texts.BedroomBookLook);

    private static QuestRule BookUseRule() =>
        MessageRule(RuleIds.BedroomBookUse, Hotspots.BedroomBook, Verbs.Use, Texts.BedroomBookUse);

    private static QuestRule FloorLookRule() =>
        MessageRule(RuleIds.BedroomFloorLook, Hotspots.BedroomFloor, Verbs.Look, Texts.FloorLook);

    private static QuestRule FloorUseRule() =>
        MessageRule(RuleIds.BedroomFloorUse, Hotspots.BedroomFloor, Verbs.Use, Texts.FloorUse);

    private static QuestRule ExitLookRule() =>
        MessageRule(RuleIds.BedroomExitHallLook, Hotspots.BedroomExitHall, Verbs.Look, Texts.BedroomExitHallLook);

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

    private static QuestRule MessageRule(RuleId id, HotspotId hotspot, VerbId verb, TextKey text) =>
        new(
            id,
            RuleMatch.ForHotspot(hotspot, verb),
            Effects: [new ShowMessage(text)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule ToolMessageRule(RuleId id, HotspotId hotspot, ItemId tool, TextKey text) =>
        new(
            id,
            RuleMatch.ForHotspot(hotspot, tool: tool),
            Effects: [new ShowMessage(text)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule NoOpRule(RuleId id, HotspotId hotspot, VerbId verb) =>
        new(
            id,
            RuleMatch.ForHotspot(hotspot, verb),
            Effects: [],
            Approach: InteractionApproach.Immediate);
}
