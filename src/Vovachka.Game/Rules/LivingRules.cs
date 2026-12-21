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
        ExitLookRule(),
        ExitUseRule(),
        ExitWalkRule()
    ];

    private static QuestRule CabinetLookRule() =>
        new(
            RuleIds.LivingCabinetLook,
            RuleMatch.ForHotspot(Hotspots.LivingCabinet, Verbs.Look),
            Effects: [new ShowMessage(Texts.LivingCabinetLook)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule CabinetOpenRule() =>
        new(
            RuleIds.LivingCabinetOpen,
            RuleMatch.ForHotspot(Hotspots.LivingCabinet, Verbs.Use),
            Conditions: [new FlagClear(Flags.LivingCabinetOpen)],
            Effects: [new SetFlag(Flags.LivingCabinetOpen)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule CabinetAlreadyOpenRule() =>
        new(
            RuleIds.LivingCabinetAlreadyOpen,
            RuleMatch.ForHotspot(Hotspots.LivingCabinet, Verbs.Use),
            Conditions: [new FlagSet(Flags.LivingCabinetOpen)],
            Effects: [new ShowMessage(Texts.LivingCabinetAlreadyOpen)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule CabinetCloseLookRule() =>
        new(
            RuleIds.LivingCabinetCloseLook,
            RuleMatch.ForHotspot(Hotspots.LivingCabinetClose, Verbs.Look),
            Effects: [new ShowMessage(Texts.LivingCabinetOpenLook)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule CabinetCloseRule() =>
        new(
            RuleIds.LivingCabinetClose,
            RuleMatch.ForHotspot(Hotspots.LivingCabinetClose, Verbs.Use),
            Conditions: [new FlagSet(Flags.LivingCabinetOpen)],
            Effects: [new ClearFlag(Flags.LivingCabinetOpen)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule CabinetAlreadyClosedRule() =>
        new(
            RuleIds.LivingCabinetAlreadyClosed,
            RuleMatch.ForHotspot(Hotspots.LivingCabinetClose, Verbs.Use),
            Conditions: [new FlagClear(Flags.LivingCabinetOpen)],
            Effects: [new ShowMessage(Texts.LivingCabinetAlreadyClosed)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule KeyLookRule() =>
        new(
            RuleIds.LivingKeyLook,
            RuleMatch.ForHotspot(Hotspots.LivingKey, Verbs.Look),
            Effects: [new ShowMessage(Texts.LivingKeyLook)],
            Approach: InteractionApproach.Immediate);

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
        new(
            RuleIds.LivingWalletLook,
            RuleMatch.ForHotspot(Hotspots.LivingWallet, Verbs.Look),
            Effects: [new ShowMessage(Texts.LivingWalletLook)],
            Approach: InteractionApproach.Immediate);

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

    private static QuestRule ExitLookRule() =>
        new(
            RuleIds.LivingExitHallLook,
            RuleMatch.ForHotspot(Hotspots.LivingExitHall, Verbs.Look),
            Effects: [new ShowMessage(Texts.LivingExitHallLook)],
            Approach: InteractionApproach.Immediate);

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
}
