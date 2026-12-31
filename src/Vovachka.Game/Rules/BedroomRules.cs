using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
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
        PencilLookRule(),
        PencilTakeRule(),
        PencilNeedBagRule(),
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
        BookDrawRule(),
        BookDrawAlreadyRule(),
        FloorLookRule(),
        FloorUseRule(),
        ExitLookRule(),
        ExitUseRule(),
        ExitWalkRule()
    ];

    private static QuestRule HammerLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.BedroomHammerLook, Hotspots.BedroomHammer, Verbs.Look, Texts.BedroomHammerLook);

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

    private static QuestRule PencilLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.BedroomPencilLook, Hotspots.BedroomPencil, Verbs.Look, Texts.BedroomPencilLook);

    private static QuestRule PencilTakeRule() =>
        new(
            RuleIds.BedroomPencilTake,
            RuleMatch.ForHotspot(Hotspots.BedroomPencil, Verbs.Use),
            Conditions: [new FlagSet(Flags.BagAcquired)],
            Effects: [new StartSequence(Sequences.BedroomPencilTake)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule PencilNeedBagRule() =>
        new(
            RuleIds.BedroomPencilNeedBag,
            RuleMatch.ForHotspot(Hotspots.BedroomPencil, Verbs.Use),
            Conditions: [new FlagClear(Flags.BagAcquired)],
            Effects: [new ShowMessage(Texts.BedroomPencilNeedBag)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule LampLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.BedroomLampLook, Hotspots.BedroomLamp, Verbs.Look, Texts.BedroomLampLook);

    private static QuestRule LampUseRule() =>
        HotspotRuleHelpers.NoOpRule(RuleIds.BedroomLampUse, Hotspots.BedroomLamp, Verbs.Use);

    private static QuestRule LampHammerRule() =>
        HotspotRuleHelpers.ToolMessageRule(RuleIds.BedroomLampHammer, Hotspots.BedroomLamp, Items.Hammer, Texts.BedroomLampHammer);

    private static QuestRule LampSwitchLookRule() =>
        HotspotRuleHelpers.NoOpRule(RuleIds.BedroomLampSwitchLook, Hotspots.BedroomLampSwitch, Verbs.Look);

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
        HotspotRuleHelpers.MessageRule(RuleIds.BedroomWardrobeLook, Hotspots.BedroomWardrobe, Verbs.Look, Texts.BedroomWardrobeLook);

    private static QuestRule WardrobeUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.BedroomWardrobeUse, Hotspots.BedroomWardrobe, Verbs.Use, Texts.BedroomWardrobeUse);

    private static QuestRule WardrobeHammerRule() =>
        HotspotRuleHelpers.ToolMessageRule(RuleIds.BedroomWardrobeHammer, Hotspots.BedroomWardrobe, Items.Hammer, Texts.WardrobeHammer);

    private static QuestRule TableLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.BedroomTableLook, Hotspots.BedroomTable, Verbs.Look, Texts.BedroomTableLook);

    private static QuestRule TableUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.BedroomTableUse, Hotspots.BedroomTable, Verbs.Use, Texts.BedroomTableUse);

    private static QuestRule TableHammerRule() =>
        HotspotRuleHelpers.ToolMessageRule(RuleIds.BedroomTableHammer, Hotspots.BedroomTable, Items.Hammer, Texts.BedroomTableHammer);

    private static QuestRule BookLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.BedroomBookLook, Hotspots.BedroomBook, Verbs.Look, Texts.BedroomBookLook);

    private static QuestRule BookUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.BedroomBookUse, Hotspots.BedroomBook, Verbs.Use, Texts.BedroomBookUse);

    private static QuestRule BookDrawRule() =>
        new(
            RuleIds.BedroomBookDraw,
            RuleMatch.ForHotspot(Hotspots.BedroomBook, tool: Items.Pencil),
            Conditions: [new FlagClear(Flags.BedroomBookDrawn)],
            Effects:
            [
                new SetFlag(Flags.BedroomBookDrawn),
                new ShowMessage(Texts.BedroomBookDrawn)
            ],
            Approach: InteractionApproach.Immediate);

    private static QuestRule BookDrawAlreadyRule() =>
        new(
            RuleIds.BedroomBookDrawAlready,
            RuleMatch.ForHotspot(Hotspots.BedroomBook, tool: Items.Pencil),
            Conditions: [new FlagSet(Flags.BedroomBookDrawn)],
            Effects: [new ShowMessage(Texts.BedroomBookDrawAlready)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule FloorLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.BedroomFloorLook, Hotspots.BedroomFloor, Verbs.Look, Texts.FloorLook);

    private static QuestRule FloorUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.BedroomFloorUse, Hotspots.BedroomFloor, Verbs.Use, Texts.FloorUse);

    private static QuestRule ExitLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.BedroomExitHallLook, Hotspots.BedroomExitHall, Verbs.Look, Texts.BedroomExitHallLook);

    private static QuestRule ExitUseRule() =>
        new(
            RuleIds.BedroomExitHallUse,
            RuleMatch.ForHotspot(Hotspots.BedroomExitHall, Verbs.Use),
            Effects: [new PlaySound(AudioCues.Door), new NavigateScene(Connections.BedroomToHall)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule ExitWalkRule() =>
        HotspotRuleHelpers.NoOpRule(RuleIds.BedroomExitHallWalk, Hotspots.BedroomExitHall, Verbs.Walk);

}
