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
        WardrobeDoorLookRule(),
        WardrobeCloseRule(),
        WardrobeDoorAlreadyClosedRule(),
        WardrobeInteriorLookRule(),
        BagTakeRule(),
        BagAlreadyTakenRule(),
        LetterLookRule(),
        LetterTakeRule(),
        LetterCloseWardrobeRule(),
        LetterNeedBagRule(),
        ExitBedroomLookRule(),
        ExitBedroomWalkRule(),
        ExitBedroomUseRule(),
        ExitBedroomWalkBlockedRule(),
        ExitBedroomUseBlockedRule(),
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
        ExitStreetKeyBlockedRule(),
        ExitStreetKeyRule()
    ];

    private static QuestRule WardrobeLookRule() =>
        new(
            RuleIds.HallWardrobeLook,
            RuleMatch.ForHotspot(Hotspots.HallWardrobe, Verbs.Look),
            Effects: [new ShowMessage(Texts.HallWardrobeLook)],
            Approach: InteractionApproach.Immediate);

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
            Approach: InteractionApproach.Immediate);

    private static QuestRule WardrobeAlreadyOpenRule() =>
        new(
            RuleIds.HallWardrobeAlreadyOpen,
            RuleMatch.ForHotspot(Hotspots.HallWardrobe, Verbs.Use),
            Conditions: [new FlagSet(Flags.HallWardrobeOpen)],
            Effects: [new ShowMessage(Texts.HallWardrobeAlreadyOpen)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule WardrobeDoorLookRule() =>
        new(
            RuleIds.HallWardrobeDoorLook,
            RuleMatch.ForHotspot(Hotspots.HallWardrobeDoor, Verbs.Look),
            Effects: [new ShowMessage(Texts.HallWardrobeDoorLook)],
            Approach: InteractionApproach.Immediate);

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
            Approach: InteractionApproach.Immediate);

    private static QuestRule WardrobeDoorAlreadyClosedRule() =>
        new(
            RuleIds.HallWardrobeDoorAlreadyClosed,
            RuleMatch.ForHotspot(Hotspots.HallWardrobeDoor, Verbs.Use),
            Conditions: [new FlagClear(Flags.HallWardrobeOpen)],
            Effects: [new ShowMessage(Texts.HallWardrobeDoorAlreadyClosed)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule WardrobeInteriorLookRule() =>
        new(
            RuleIds.HallWardrobeInteriorLook,
            RuleMatch.ForHotspot(Hotspots.HallWardrobeInterior, Verbs.Look),
            Effects: [new ShowMessage(Texts.HallWardrobeInteriorLook)],
            Approach: InteractionApproach.Immediate);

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
            Approach: InteractionApproach.Immediate);

    private static QuestRule BagAlreadyTakenRule() =>
        new(
            RuleIds.HallBagAlreadyTaken,
            RuleMatch.ForHotspot(Hotspots.HallWardrobeInterior, Verbs.Use),
            Conditions: [new FlagSet(Flags.BagAcquired)],
            Effects: [new ShowMessage(Texts.HallBagAlreadyTaken)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule LetterLookRule() =>
        new(
            RuleIds.HallLetterLook,
            RuleMatch.ForHotspot(Hotspots.HallLetter, Verbs.Look),
            Effects: [new ShowMessage(Texts.HallLetterLook)],
            Approach: InteractionApproach.Immediate);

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

    private static QuestRule ExitBedroomLookRule() =>
        LookRule(RuleIds.HallExitBedroomLook, Hotspots.HallExitBedroom, Texts.HallExitBedroomLook);

    private static QuestRule ExitBedroomWalkRule() =>
        ExitRule(RuleIds.HallExitBedroomWalk, Hotspots.HallExitBedroom, Verbs.Walk, Connections.HallToBedroom);

    private static QuestRule ExitBedroomUseRule() =>
        ExitRule(RuleIds.HallExitBedroomUse, Hotspots.HallExitBedroom, Verbs.Use, Connections.HallToBedroom);

    private static QuestRule ExitBedroomWalkBlockedRule() =>
        WardrobeBlockedRule(RuleIds.HallExitBedroomWalkBlocked, Hotspots.HallExitBedroom, Verbs.Walk);

    private static QuestRule ExitBedroomUseBlockedRule() =>
        WardrobeBlockedRule(RuleIds.HallExitBedroomUseBlocked, Hotspots.HallExitBedroom, Verbs.Use);

    private static QuestRule ExitLivingLookRule() =>
        LookRule(RuleIds.HallExitLivingLook, Hotspots.HallExitLiving, Texts.HallExitLivingLook);

    private static QuestRule ExitLivingWalkRule() =>
        ExitRule(RuleIds.HallExitLivingWalk, Hotspots.HallExitLiving, Verbs.Walk, Connections.HallToLiving);

    private static QuestRule ExitLivingUseRule() =>
        ExitRule(RuleIds.HallExitLivingUse, Hotspots.HallExitLiving, Verbs.Use, Connections.HallToLiving);

    private static QuestRule ExitLivingWalkBlockedRule() =>
        WardrobeBlockedRule(RuleIds.HallExitLivingWalkBlocked, Hotspots.HallExitLiving, Verbs.Walk);

    private static QuestRule ExitLivingUseBlockedRule() =>
        WardrobeBlockedRule(RuleIds.HallExitLivingUseBlocked, Hotspots.HallExitLiving, Verbs.Use);

    private static QuestRule ExitCorridorLookRule() =>
        LookRule(RuleIds.HallExitCorridorLook, Hotspots.HallExitCorridor, Texts.HallExitCorridorLook);

    private static QuestRule ExitCorridorWalkRule() =>
        ExitRule(RuleIds.HallExitCorridorWalk, Hotspots.HallExitCorridor, Verbs.Walk, Connections.HallToCorridor);

    private static QuestRule ExitCorridorUseRule() =>
        ExitRule(RuleIds.HallExitCorridorUse, Hotspots.HallExitCorridor, Verbs.Use, Connections.HallToCorridor);

    private static QuestRule ExitCorridorWalkBlockedRule() =>
        WardrobeBlockedRule(RuleIds.HallExitCorridorWalkBlocked, Hotspots.HallExitCorridor, Verbs.Walk);

    private static QuestRule ExitCorridorUseBlockedRule() =>
        WardrobeBlockedRule(RuleIds.HallExitCorridorUseBlocked, Hotspots.HallExitCorridor, Verbs.Use);

    private static QuestRule ExitStreetLookRule() =>
        LookRule(RuleIds.HallExitStreetLook, Hotspots.HallExitStreet, Texts.HallExitStreetLook);

    private static QuestRule ExitStreetUseLockedRule() =>
        new(
            RuleIds.HallExitStreetUseLocked,
            RuleMatch.ForHotspot(Hotspots.HallExitStreet, Verbs.Use),
            Effects: [new ShowMessage(Texts.HallExitStreetLocked)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule ExitStreetWalkLockedRule() =>
        new(
            RuleIds.HallExitStreetWalkLocked,
            RuleMatch.ForHotspot(Hotspots.HallExitStreet, Verbs.Walk),
            Effects: [new ShowMessage(Texts.HallExitStreetLocked)],
            Approach: InteractionApproach.Immediate);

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

    private static QuestRule LookRule(RuleId id, HotspotId hotspot, TextKey text) =>
        new(
            id,
            RuleMatch.ForHotspot(hotspot, Verbs.Look),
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
