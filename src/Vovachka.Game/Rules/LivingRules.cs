using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds Act I interaction rules for the living room.</summary>
internal static class LivingRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        CabinetLookRule(),
        CabinetOpenRule(),
        CabinetAlreadyOpenRule(),
        CabinetCloseLookRule(),
        CabinetCloseRule(),
        CabinetAlreadyClosedRule(),
        KeyLookRule(),
        KeyTakeRule(),
        KeyNeedBagRule(),
        WalletLookRule(),
        WalletTakeRule(),
        WalletNeedBagRule(),
        PortraitLookRule(),
        PortraitUseRule(),
        PortraitHammerRule(),
        ClockLookRule(),
        ClockUseRule(),
        TvLookRule(),
        TvUseRule(),
        TvHammerRule(),
        TableLookRule(),
        TableUseRule(),
        TableBookLookRule(),
        TableBookUseRule(),
        FloorLookRule(),
        FloorUseRule(),
        ForegroundLeftLookRule(),
        ForegroundLeftUseRule(),
        ForegroundLeftWalkRule(),
        ForegroundRightLookRule(),
        ForegroundRightUseRule(),
        ForegroundRightWalkRule(),
        .. LivingMirrorRules.Create(),
        ExitLookRule(),
        ExitUseRule(),
        ExitWalkRule()
    ];

    private static QuestRule CabinetLookRule() =>
        MessageRule(RuleIds.LivingCabinetLook, Hotspots.LivingCabinet, Verbs.Look, Texts.LivingCabinetLook);

    private static QuestRule CabinetOpenRule() =>
        new(
            RuleIds.LivingCabinetOpen,
            RuleMatch.ForHotspot(Hotspots.LivingCabinet, Verbs.Use),
            Conditions: [new FlagClear(Flags.LivingCabinetOpen)],
            Effects: [new SetFlag(Flags.LivingCabinetOpen), new PlaySound(AudioCues.Door)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule CabinetAlreadyOpenRule() =>
        new(
            RuleIds.LivingCabinetAlreadyOpen,
            RuleMatch.ForHotspot(Hotspots.LivingCabinet, Verbs.Use),
            Conditions: [new FlagSet(Flags.LivingCabinetOpen)],
            Effects: [new ShowMessage(Texts.LivingCabinetAlreadyOpen)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule CabinetCloseLookRule() =>
        MessageRule(RuleIds.LivingCabinetCloseLook, Hotspots.LivingCabinetClose, Verbs.Look, Texts.LivingCabinetOpenLook);

    private static QuestRule CabinetCloseRule() =>
        new(
            RuleIds.LivingCabinetClose,
            RuleMatch.ForHotspot(Hotspots.LivingCabinetClose, Verbs.Use),
            Conditions: [new FlagSet(Flags.LivingCabinetOpen)],
            Effects: [new ClearFlag(Flags.LivingCabinetOpen), new PlaySound(AudioCues.Door)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule CabinetAlreadyClosedRule() =>
        new(
            RuleIds.LivingCabinetAlreadyClosed,
            RuleMatch.ForHotspot(Hotspots.LivingCabinetClose, Verbs.Use),
            Conditions: [new FlagClear(Flags.LivingCabinetOpen)],
            Effects: [new ShowMessage(Texts.LivingCabinetAlreadyClosed)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule KeyLookRule() =>
        MessageRule(RuleIds.LivingKeyLook, Hotspots.LivingKey, Verbs.Look, Texts.LivingKeyLook);

    private static QuestRule KeyTakeRule() =>
        new(
            RuleIds.LivingKeyTake,
            RuleMatch.ForHotspot(Hotspots.LivingKey, Verbs.Use),
            Conditions: [new FlagSet(Flags.BagAcquired)],
            Effects: [new StartSequence(Sequences.LivingKeyTake)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule KeyNeedBagRule() =>
        new(
            RuleIds.LivingKeyNeedBag,
            RuleMatch.ForHotspot(Hotspots.LivingKey, Verbs.Use),
            Conditions: [new FlagClear(Flags.BagAcquired)],
            Effects: [new ShowMessage(Texts.LivingKeyNeedBag)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule WalletLookRule() =>
        MessageRule(RuleIds.LivingWalletLook, Hotspots.LivingWallet, Verbs.Look, Texts.LivingWalletLook);

    private static QuestRule WalletTakeRule() =>
        new(
            RuleIds.LivingWalletTake,
            RuleMatch.ForHotspot(Hotspots.LivingWallet, Verbs.Use),
            Conditions: [new FlagSet(Flags.BagAcquired), new NotCondition(new HasItem(Items.Wallet))],
            Effects: [new StartSequence(Sequences.LivingWalletTake)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule WalletNeedBagRule() =>
        new(
            RuleIds.LivingWalletNeedBag,
            RuleMatch.ForHotspot(Hotspots.LivingWallet, Verbs.Use),
            Conditions: [new FlagClear(Flags.BagAcquired)],
            Effects: [new ShowMessage(Texts.LivingWalletNeedBag)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule PortraitLookRule() =>
        MessageRule(RuleIds.LivingPortraitLook, Hotspots.LivingPortrait, Verbs.Look, Texts.LivingPortraitLook);

    private static QuestRule PortraitUseRule() =>
        MessageRule(RuleIds.LivingPortraitUse, Hotspots.LivingPortrait, Verbs.Use, Texts.LivingPortraitUse);

    private static QuestRule PortraitHammerRule() =>
        ToolMessageRule(RuleIds.LivingPortraitHammer, Hotspots.LivingPortrait, Items.Hammer, Texts.LivingPortraitHammer);

    private static QuestRule ClockLookRule() =>
        MessageRule(RuleIds.LivingClockLook, Hotspots.LivingClock, Verbs.Look, Texts.LivingClockLook);

    private static QuestRule ClockUseRule() =>
        NoOpRule(RuleIds.LivingClockUse, Hotspots.LivingClock, Verbs.Use);

    private static QuestRule TvLookRule() =>
        MessageRule(RuleIds.LivingTvLook, Hotspots.LivingTv, Verbs.Look, Texts.LivingTvLook);

    private static QuestRule TvUseRule() =>
        MessageRule(RuleIds.LivingTvUse, Hotspots.LivingTv, Verbs.Use, Texts.LivingTvUse);

    private static QuestRule TvHammerRule() =>
        ToolMessageRule(RuleIds.LivingTvHammer, Hotspots.LivingTv, Items.Hammer, Texts.LivingTvHammer);

    private static QuestRule TableLookRule() =>
        MessageRule(RuleIds.LivingTableLook, Hotspots.LivingTable, Verbs.Look, Texts.LivingTableLook);

    private static QuestRule TableUseRule() =>
        MessageRule(RuleIds.LivingTableUse, Hotspots.LivingTable, Verbs.Use, Texts.LivingTableUse);

    private static QuestRule TableBookLookRule() =>
        MessageRule(RuleIds.LivingTableBookLook, Hotspots.LivingTableBook, Verbs.Look, Texts.LivingTableBookLook);

    private static QuestRule TableBookUseRule() =>
        MessageRule(RuleIds.LivingTableBookUse, Hotspots.LivingTableBook, Verbs.Use, Texts.LivingTableBookUse);

    private static QuestRule FloorLookRule() =>
        MessageRule(RuleIds.LivingFloorLook, Hotspots.LivingFloor, Verbs.Look, Texts.FloorLook);

    private static QuestRule FloorUseRule() =>
        MessageRule(RuleIds.LivingFloorUse, Hotspots.LivingFloor, Verbs.Use, Texts.FloorUse);

    private static QuestRule ForegroundLeftLookRule() =>
        MessageRule(RuleIds.LivingForegroundLeftLook, Hotspots.LivingForegroundLeft, Verbs.Look, Texts.FloorLook);

    private static QuestRule ForegroundLeftUseRule() =>
        MessageRule(RuleIds.LivingForegroundLeftUse, Hotspots.LivingForegroundLeft, Verbs.Use, Texts.FloorUse);

    private static QuestRule ForegroundLeftWalkRule() =>
        MessageRule(RuleIds.LivingForegroundLeftWalk, Hotspots.LivingForegroundLeft, Verbs.Walk, Texts.LivingForegroundWalk);

    private static QuestRule ForegroundRightLookRule() =>
        MessageRule(RuleIds.LivingForegroundRightLook, Hotspots.LivingForegroundRight, Verbs.Look, Texts.FloorLook);

    private static QuestRule ForegroundRightUseRule() =>
        MessageRule(RuleIds.LivingForegroundRightUse, Hotspots.LivingForegroundRight, Verbs.Use, Texts.FloorUse);

    private static QuestRule ForegroundRightWalkRule() =>
        MessageRule(RuleIds.LivingForegroundRightWalk, Hotspots.LivingForegroundRight, Verbs.Walk, Texts.LivingForegroundWalk);

    private static QuestRule ExitLookRule() =>
        MessageRule(RuleIds.LivingExitHallLook, Hotspots.LivingExitHall, Verbs.Look, Texts.LivingExitHallLook);

    private static QuestRule ExitUseRule() =>
        new(
            RuleIds.LivingExitHallUse,
            RuleMatch.ForHotspot(Hotspots.LivingExitHall, Verbs.Use),
            Effects: [new NavigateScene(Connections.LivingToHall)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule ExitWalkRule() =>
        new(
            RuleIds.LivingExitHallWalk,
            RuleMatch.ForHotspot(Hotspots.LivingExitHall, Verbs.Walk),
            Effects: [new NavigateScene(Connections.LivingToHall)],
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
