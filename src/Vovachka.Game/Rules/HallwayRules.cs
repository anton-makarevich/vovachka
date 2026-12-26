using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds Act I interaction rules for the hallway.</summary>
internal static class HallwayRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        WardrobeLookRule(),
        WardrobeOpenRule(),
        WardrobeAlreadyOpenRule(),
        WardrobeHammerRule(),
        WardrobePanelLookRule(),
        WardrobePanelUseRule(),
        WardrobePanelHammerRule(),
        WardrobeDoorLookRule(),
        WardrobeCloseRule(),
        WardrobeDoorAlreadyClosedRule(),
        WardrobeInteriorLookRule(),
        WardrobeHangerLookRule(),
        WardrobeHangerUseRule(),
        .. HallwayMirrorRules.Create(),
        BagTakeRule(),
        BagAlreadyTakenRule(),
        LetterLookRule(),
        LetterTakeRule(),
        LetterCloseWardrobeRule(),
        LetterNeedBagRule(),
        ShelfLookRule(),
        ShelfUseRule(),
        FloorLookRule(),
        FloorUseRule(),
        ExitBedroomLookRule(),
        ExitBedroomWalkRule(),
        ExitBedroomUseRule(),
        ExitBedroomWalkBlockedRule(),
        ExitBedroomUseBlockedRule(),
        ExitBedroomKeyRule(),
        ExitLivingLookRule(),
        ExitLivingWalkRule(),
        ExitLivingUseRule(),
        ExitLivingWalkBlockedRule(),
        ExitLivingUseBlockedRule(),
        ExitCorridorLookRule(),
        ExitCorridorWalkRule(),
        ExitCorridorUseRule(),
        ExitCorridorWalkBlockedRule(),
        ExitCorridorUseBlockedRule(),
        ExitStreetLookRule(),
        ExitStreetUseLockedRule(),
        ExitStreetWalkLockedRule(),
        ExitStreetHammerRule(),
        ExitStreetKeyBlockedRule(),
        ExitStreetKeyRule()
    ];

    private static QuestRule WardrobeLookRule() =>
        MessageRule(RuleIds.HallWardrobeLook, Hotspots.HallWardrobe, Verbs.Look, Texts.HallWardrobeLook);

    private static QuestRule WardrobeOpenRule() =>
        new(
            RuleIds.HallWardrobeOpen,
            RuleMatch.ForHotspot(Hotspots.HallWardrobe, Verbs.Use),
            Conditions: [new FlagClear(Flags.HallWardrobeOpen)],
            Effects:
            [
                new SetFlag(Flags.HallWardrobeOpen),
                new EnableHotspot(Hotspots.HallWardrobeInterior),
                new PlaySound(AudioCues.Door)
            ],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule WardrobeAlreadyOpenRule() =>
        new(
            RuleIds.HallWardrobeAlreadyOpen,
            RuleMatch.ForHotspot(Hotspots.HallWardrobe, Verbs.Use),
            Conditions: [new FlagSet(Flags.HallWardrobeOpen)],
            Effects: [new ShowMessage(Texts.HallWardrobeAlreadyOpen)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule WardrobeHammerRule() =>
        ToolMessageRule(RuleIds.HallWardrobeHammer, Hotspots.HallWardrobe, Items.Hammer, Texts.WardrobeHammer);

    private static QuestRule WardrobePanelLookRule() =>
        MessageRule(RuleIds.HallWardrobePanelLook, Hotspots.HallWardrobePanel, Verbs.Look, Texts.HallWardrobePanelLook);

    private static QuestRule WardrobePanelUseRule() =>
        MessageRule(RuleIds.HallWardrobePanelUse, Hotspots.HallWardrobePanel, Verbs.Use, Texts.HallWardrobePanelUse);

    private static QuestRule WardrobePanelHammerRule() =>
        ToolMessageRule(RuleIds.HallWardrobePanelHammer, Hotspots.HallWardrobePanel, Items.Hammer, Texts.WardrobeHammer);

    private static QuestRule WardrobeDoorLookRule() =>
        MessageRule(RuleIds.HallWardrobeDoorLook, Hotspots.HallWardrobeDoor, Verbs.Look, Texts.HallWardrobeDoorLook);

    private static QuestRule WardrobeCloseRule() =>
        new(
            RuleIds.HallWardrobeClose,
            RuleMatch.ForHotspot(Hotspots.HallWardrobeDoor, Verbs.Use),
            Conditions: [new FlagSet(Flags.HallWardrobeOpen)],
            Effects:
            [
                new ClearFlag(Flags.HallWardrobeOpen),
                new DisableHotspot(Hotspots.HallWardrobeInterior),
                new PlaySound(AudioCues.Door)
            ],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule WardrobeDoorAlreadyClosedRule() =>
        new(
            RuleIds.HallWardrobeDoorAlreadyClosed,
            RuleMatch.ForHotspot(Hotspots.HallWardrobeDoor, Verbs.Use),
            Conditions: [new FlagClear(Flags.HallWardrobeOpen)],
            Effects: [new ShowMessage(Texts.HallWardrobeDoorAlreadyClosed)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule WardrobeInteriorLookRule() =>
        MessageRule(RuleIds.HallWardrobeInteriorLook, Hotspots.HallWardrobeInterior, Verbs.Look, Texts.HallWardrobeInteriorLook);

    private static QuestRule WardrobeHangerLookRule() =>
        MessageRule(RuleIds.HallWardrobeHangerLook, Hotspots.HallWardrobeHanger, Verbs.Look, Texts.HallHangerLook);

    private static QuestRule WardrobeHangerUseRule() =>
        MessageRule(RuleIds.HallWardrobeHangerUse, Hotspots.HallWardrobeHanger, Verbs.Use, Texts.HallHangerUse);

    private static QuestRule BagTakeRule() =>
        new(
            RuleIds.HallBagTake,
            RuleMatch.ForHotspot(Hotspots.HallWardrobeInterior, Verbs.Use),
            Conditions: [new FlagSet(Flags.HallWardrobeOpen), new FlagClear(Flags.BagAcquired)],
            Effects:
            [
                new SetFlag(Flags.BagAcquired),
                new HideHotspot(Hotspots.HallWardrobeInterior),
                new PlaySound(AudioCues.Item),
                new ShowMessage(Texts.HallBagTaken)
            ],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule BagAlreadyTakenRule() =>
        new(
            RuleIds.HallBagAlreadyTaken,
            RuleMatch.ForHotspot(Hotspots.HallWardrobeInterior, Verbs.Use),
            Conditions: [new FlagSet(Flags.BagAcquired)],
            Effects: [new ShowMessage(Texts.HallBagAlreadyTaken)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule LetterLookRule() =>
        MessageRule(RuleIds.HallLetterLook, Hotspots.HallLetter, Verbs.Look, Texts.HallLetterLook);

    private static QuestRule LetterTakeRule() =>
        new(
            RuleIds.HallLetterTake,
            RuleMatch.ForHotspot(Hotspots.HallLetter, Verbs.Use),
            Conditions: [new FlagSet(Flags.BagAcquired), new FlagClear(Flags.HallWardrobeOpen)],
            Effects: [new StartSequence(Sequences.HallLetterTake)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule LetterCloseWardrobeRule() =>
        new(
            RuleIds.HallLetterCloseWardrobe,
            RuleMatch.ForHotspot(Hotspots.HallLetter, Verbs.Use),
            Conditions: [new FlagSet(Flags.HallWardrobeOpen)],
            Effects: [new ShowMessage(Texts.HallCloseWardrobeFirst)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule LetterNeedBagRule() =>
        new(
            RuleIds.HallLetterNeedBag,
            RuleMatch.ForHotspot(Hotspots.HallLetter, Verbs.Use),
            Conditions: [new FlagClear(Flags.BagAcquired)],
            Effects: [new ShowMessage(Texts.HallLetterNeedBag)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule ShelfLookRule() =>
        MessageRule(RuleIds.HallShelfLook, Hotspots.HallShelf, Verbs.Look, Texts.HallShelfLook);

    private static QuestRule ShelfUseRule() =>
        MessageRule(RuleIds.HallShelfUse, Hotspots.HallShelf, Verbs.Use, Texts.HallShelfUse);

    private static QuestRule FloorLookRule() =>
        MessageRule(RuleIds.HallFloorLook, Hotspots.HallFloor, Verbs.Look, Texts.FloorLook);

    private static QuestRule FloorUseRule() =>
        MessageRule(RuleIds.HallFloorUse, Hotspots.HallFloor, Verbs.Use, Texts.FloorUse);

    private static QuestRule ExitBedroomLookRule() =>
        MessageRule(RuleIds.HallExitBedroomLook, Hotspots.HallExitBedroom, Verbs.Look, Texts.HallExitBedroomLook);

    private static QuestRule ExitBedroomWalkRule() =>
        ExitRule(RuleIds.HallExitBedroomWalk, Hotspots.HallExitBedroom, Verbs.Walk, Connections.HallToBedroom);

    private static QuestRule ExitBedroomUseRule() =>
        ExitRule(RuleIds.HallExitBedroomUse, Hotspots.HallExitBedroom, Verbs.Use, Connections.HallToBedroom);

    private static QuestRule ExitBedroomWalkBlockedRule() =>
        WardrobeBlockedRule(RuleIds.HallExitBedroomWalkBlocked, Hotspots.HallExitBedroom, Verbs.Walk);

    private static QuestRule ExitBedroomUseBlockedRule() =>
        WardrobeBlockedRule(RuleIds.HallExitBedroomUseBlocked, Hotspots.HallExitBedroom, Verbs.Use);

    private static QuestRule ExitBedroomKeyRule() =>
        ToolMessageRule(RuleIds.HallExitBedroomKey, Hotspots.HallExitBedroom, Items.Key, Texts.DoorWithoutLock);

    private static QuestRule ExitLivingLookRule() =>
        MessageRule(RuleIds.HallExitLivingLook, Hotspots.HallExitLiving, Verbs.Look, Texts.HallExitLivingLook);

    private static QuestRule ExitLivingWalkRule() =>
        ExitRule(RuleIds.HallExitLivingWalk, Hotspots.HallExitLiving, Verbs.Walk, Connections.HallToLiving);

    private static QuestRule ExitLivingUseRule() =>
        ExitRule(RuleIds.HallExitLivingUse, Hotspots.HallExitLiving, Verbs.Use, Connections.HallToLiving);

    private static QuestRule ExitLivingWalkBlockedRule() =>
        WardrobeBlockedRule(RuleIds.HallExitLivingWalkBlocked, Hotspots.HallExitLiving, Verbs.Walk);

    private static QuestRule ExitLivingUseBlockedRule() =>
        WardrobeBlockedRule(RuleIds.HallExitLivingUseBlocked, Hotspots.HallExitLiving, Verbs.Use);

    private static QuestRule ExitCorridorLookRule() =>
        MessageRule(RuleIds.HallExitCorridorLook, Hotspots.HallExitCorridor, Verbs.Look, Texts.HallExitCorridorLook);

    private static QuestRule ExitCorridorWalkRule() =>
        ExitRule(RuleIds.HallExitCorridorWalk, Hotspots.HallExitCorridor, Verbs.Walk, Connections.HallToCorridor);

    private static QuestRule ExitCorridorUseRule() =>
        ExitRule(RuleIds.HallExitCorridorUse, Hotspots.HallExitCorridor, Verbs.Use, Connections.HallToCorridor);

    private static QuestRule ExitCorridorWalkBlockedRule() =>
        WardrobeBlockedRule(RuleIds.HallExitCorridorWalkBlocked, Hotspots.HallExitCorridor, Verbs.Walk);

    private static QuestRule ExitCorridorUseBlockedRule() =>
        WardrobeBlockedRule(RuleIds.HallExitCorridorUseBlocked, Hotspots.HallExitCorridor, Verbs.Use);

    private static QuestRule ExitStreetLookRule() =>
        MessageRule(RuleIds.HallExitStreetLook, Hotspots.HallExitStreet, Verbs.Look, Texts.HallExitStreetLook);

    private static QuestRule ExitStreetUseLockedRule() =>
        MessageRule(RuleIds.HallExitStreetUseLocked, Hotspots.HallExitStreet, Verbs.Use, Texts.HallExitStreetLocked);

    private static QuestRule ExitStreetWalkLockedRule() =>
        MessageRule(RuleIds.HallExitStreetWalkLocked, Hotspots.HallExitStreet, Verbs.Walk, Texts.HallExitStreetLocked);

    private static QuestRule ExitStreetHammerRule() =>
        ToolMessageRule(RuleIds.HallExitStreetHammer, Hotspots.HallExitStreet, Items.Hammer, Texts.HallExitStreetHammer);

    private static QuestRule ExitStreetKeyBlockedRule() =>
        new(
            RuleIds.HallExitStreetKeyBlocked,
            RuleMatch.ForHotspot(Hotspots.HallExitStreet, tool: Items.Key),
            Conditions: [new FlagSet(Flags.HallWardrobeOpen)],
            Effects: [new ShowMessage(Texts.HallCloseWardrobeFirst)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule ExitStreetKeyRule() =>
        new(
            RuleIds.HallExitStreetKey,
            RuleMatch.ForHotspot(Hotspots.HallExitStreet, tool: Items.Key),
            Conditions: [new FlagClear(Flags.HallWardrobeOpen)],
            Effects: [new NavigateScene(Connections.HallToStreet)],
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

    private static QuestRule ExitRule(
        RuleId id,
        HotspotId hotspot,
        VerbId verb,
        SceneConnectionId connection) =>
        new(
            id,
            RuleMatch.ForHotspot(hotspot, verb),
            Conditions: [new FlagClear(Flags.HallWardrobeOpen)],
            Effects: [new NavigateScene(connection)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule WardrobeBlockedRule(RuleId id, HotspotId hotspot, VerbId verb) =>
        new(
            id,
            RuleMatch.ForHotspot(hotspot, verb),
            Conditions: [new FlagSet(Flags.HallWardrobeOpen)],
            Effects: [new ShowMessage(Texts.HallCloseWardrobeFirst)],
            Approach: InteractionApproach.Immediate);
}
