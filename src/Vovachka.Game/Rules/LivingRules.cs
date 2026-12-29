using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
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
        HotspotRuleHelpers.MessageRule(RuleIds.LivingDoorLook, Hotspots.LivingDoor, Verbs.Look, Texts.LivingDoorLook);

    private static QuestRule CabinetOpenRule() =>
        new(
            RuleIds.LivingDoorOpen,
            RuleMatch.ForHotspot(Hotspots.LivingDoor, Verbs.Use),
            Conditions: [new FlagClear(Flags.LivingDoorOpen)],
            Effects: [new SetFlag(Flags.LivingDoorOpen), new PlaySound(AudioCues.Door)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule CabinetAlreadyOpenRule() =>
        new(
            RuleIds.LivingDoorAlreadyOpen,
            RuleMatch.ForHotspot(Hotspots.LivingDoor, Verbs.Use),
            Conditions: [new FlagSet(Flags.LivingDoorOpen)],
            Effects: [new ShowMessage(Texts.LivingDoorAlreadyOpen)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule CabinetCloseLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingDoorCloseLook, Hotspots.LivingDoorClose, Verbs.Look, Texts.LivingDoorOpenLook);

    private static QuestRule CabinetCloseRule() =>
        new(
            RuleIds.LivingDoorClose,
            RuleMatch.ForHotspot(Hotspots.LivingDoorClose, Verbs.Use),
            Conditions: [new FlagSet(Flags.LivingDoorOpen)],
            Effects: [new ClearFlag(Flags.LivingDoorOpen), new PlaySound(AudioCues.Door)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule CabinetAlreadyClosedRule() =>
        new(
            RuleIds.LivingDoorAlreadyClosed,
            RuleMatch.ForHotspot(Hotspots.LivingDoorClose, Verbs.Use),
            Conditions: [new FlagClear(Flags.LivingDoorOpen)],
            Effects: [new ShowMessage(Texts.LivingDoorAlreadyClosed)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule KeyLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingKeyLook, Hotspots.LivingKey, Verbs.Look, Texts.LivingKeyLook);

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
        HotspotRuleHelpers.MessageRule(RuleIds.LivingWalletLook, Hotspots.LivingWallet, Verbs.Look, Texts.LivingWalletLook);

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
        HotspotRuleHelpers.MessageRule(RuleIds.LivingPortraitLook, Hotspots.LivingPortrait, Verbs.Look, Texts.LivingPortraitLook);

    private static QuestRule PortraitUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingPortraitUse, Hotspots.LivingPortrait, Verbs.Use, Texts.LivingPortraitUse);

    private static QuestRule PortraitHammerRule() =>
        HotspotRuleHelpers.ToolMessageRule(RuleIds.LivingPortraitHammer, Hotspots.LivingPortrait, Items.Hammer, Texts.LivingPortraitHammer);

    private static QuestRule ClockLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingClockLook, Hotspots.LivingClock, Verbs.Look, Texts.LivingClockLook);

    private static QuestRule ClockUseRule() =>
        HotspotRuleHelpers.NoOpRule(RuleIds.LivingClockUse, Hotspots.LivingClock, Verbs.Use);

    private static QuestRule TvLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingTvLook, Hotspots.LivingTv, Verbs.Look, Texts.LivingTvLook);

    private static QuestRule TvUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingTvUse, Hotspots.LivingTv, Verbs.Use, Texts.LivingTvUse);

    private static QuestRule TvHammerRule() =>
        HotspotRuleHelpers.ToolMessageRule(RuleIds.LivingTvHammer, Hotspots.LivingTv, Items.Hammer, Texts.LivingTvHammer);

    private static QuestRule TableLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingTableLook, Hotspots.LivingTable, Verbs.Look, Texts.LivingTableLook);

    private static QuestRule TableUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingTableUse, Hotspots.LivingTable, Verbs.Use, Texts.LivingTableUse);

    private static QuestRule TableBookLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingTableBookLook, Hotspots.LivingTableBook, Verbs.Look, Texts.LivingTableBookLook);

    private static QuestRule TableBookUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingTableBookUse, Hotspots.LivingTableBook, Verbs.Use, Texts.LivingTableBookUse);

    private static QuestRule FloorLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingFloorLook, Hotspots.LivingFloor, Verbs.Look, Texts.FloorLook);

    private static QuestRule FloorUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingFloorUse, Hotspots.LivingFloor, Verbs.Use, Texts.FloorUse);

    private static QuestRule ForegroundLeftLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingForegroundLeftLook, Hotspots.LivingForegroundLeft, Verbs.Look, Texts.FloorLook);

    private static QuestRule ForegroundLeftUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingForegroundLeftUse, Hotspots.LivingForegroundLeft, Verbs.Use, Texts.FloorUse);

    private static QuestRule ForegroundLeftWalkRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingForegroundLeftWalk, Hotspots.LivingForegroundLeft, Verbs.Walk, Texts.LivingForegroundWalk);

    private static QuestRule ForegroundRightLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingForegroundRightLook, Hotspots.LivingForegroundRight, Verbs.Look, Texts.FloorLook);

    private static QuestRule ForegroundRightUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingForegroundRightUse, Hotspots.LivingForegroundRight, Verbs.Use, Texts.FloorUse);

    private static QuestRule ForegroundRightWalkRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingForegroundRightWalk, Hotspots.LivingForegroundRight, Verbs.Walk, Texts.LivingForegroundWalk);

    private static QuestRule ExitLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.LivingExitHallLook, Hotspots.LivingExitHall, Verbs.Look, Texts.LivingExitHallLook);

    private static QuestRule ExitUseRule() =>
        HotspotRuleHelpers.NoOpRule(RuleIds.LivingExitHallUse, Hotspots.LivingExitHall, Verbs.Use);

    private static QuestRule ExitWalkRule() =>
        new(
            RuleIds.LivingExitHallWalk,
            RuleMatch.ForHotspot(Hotspots.LivingExitHall, Verbs.Walk),
            Effects: [new NavigateScene(Connections.LivingToHall)],
            Approach: InteractionApproach.WalkThenApply);

}
