using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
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
        ToiletKeyJokeRule(),
        ToiletDoorLookRule(),
        ToiletDoorCloseRule(),
        ToiletSeatLookRule(),
        ToiletSeatUseRule(),
        BathLookRule(),
        BathUseRule(),
        BathKeyJokeRule(),
        KitchenLookRule(),
        KitchenUseRule(),
        KitchenKeyJokeRule(),
        LightSwitchLookRule(),
        LightSwitchUseRule(),
        FloorLookRule(),
        FloorUseRule(),
        ExitLookRule(),
        ExitUseRule(),
        ExitWalkRule()
    ];

    private static QuestRule ToiletLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.CorridorToiletLook, Hotspots.CorridorToilet, Verbs.Look, Texts.CorridorToiletLook);

    private static QuestRule ToiletUseRule() =>
        new(
            RuleIds.CorridorToiletUse,
            RuleMatch.ForHotspot(Hotspots.CorridorToilet, Verbs.Use),
            Conditions: [new FlagClear(Flags.ToiletDone)],
            Effects: [new SetFlag(Flags.CorridorToiletOpen), new PlaySound(AudioCues.Door)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule ToiletAlreadyDoneRule() =>
        new(
            RuleIds.CorridorToiletAlreadyDone,
            RuleMatch.ForHotspot(Hotspots.CorridorToilet, Verbs.Use),
            Conditions: [new FlagSet(Flags.ToiletDone)],
            Effects: [new ShowMessage(Texts.CorridorToiletAlreadyDone)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule ToiletKeyJokeRule() =>
        HotspotRuleHelpers.ToolMessageRule(RuleIds.CorridorToiletKeyJoke, Hotspots.CorridorToilet, Items.Key, Texts.CorridorToiletKeyJoke);

    private static QuestRule ToiletDoorLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.CorridorToiletDoorLook, Hotspots.CorridorToiletDoor, Verbs.Look, Texts.CorridorToiletDoorLook);

    private static QuestRule ToiletDoorCloseRule() =>
        new(
            RuleIds.CorridorToiletDoorClose,
            RuleMatch.ForHotspot(Hotspots.CorridorToiletDoor, Verbs.Use),
            Conditions: [new FlagSet(Flags.CorridorToiletOpen)],
            Effects: [new ClearFlag(Flags.CorridorToiletOpen), new PlaySound(AudioCues.Door)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule ToiletSeatLookRule() =>
        new(
            RuleIds.CorridorToiletSeatLook,
            RuleMatch.ForHotspot(Hotspots.CorridorToiletSeat, Verbs.Look),
            Effects: [],
            Approach: InteractionApproach.Immediate);

    private static QuestRule ToiletSeatUseRule() =>
        new(
            RuleIds.CorridorToiletSeatUse,
            RuleMatch.ForHotspot(Hotspots.CorridorToiletSeat, Verbs.Use),
            Effects: [new StartSequence(Sequences.CorridorToilet)],
            Approach: InteractionApproach.WalkThenApply);

    private static QuestRule BathLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.CorridorBathLook, Hotspots.CorridorBath, Verbs.Look, Texts.CorridorBathLook);

    private static QuestRule BathUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.CorridorBathUse, Hotspots.CorridorBath, Verbs.Use, Texts.CorridorBathUse);

    private static QuestRule BathKeyJokeRule() =>
        HotspotRuleHelpers.ToolMessageRule(RuleIds.CorridorBathKeyJoke, Hotspots.CorridorBath, Items.Key, Texts.CorridorBathKeyJoke);

    private static QuestRule KitchenLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.CorridorKitchenLook, Hotspots.CorridorKitchen, Verbs.Look, Texts.CorridorKitchenLook);

    private static QuestRule KitchenUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.CorridorKitchenUse, Hotspots.CorridorKitchen, Verbs.Use, Texts.CorridorKitchenUse);

    private static QuestRule KitchenKeyJokeRule() =>
        HotspotRuleHelpers.ToolMessageRule(RuleIds.CorridorKitchenKeyJoke, Hotspots.CorridorKitchen, Items.Key, Texts.CorridorKitchenKeyJoke);

    private static QuestRule LightSwitchLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.CorridorLightSwitchLook, Hotspots.CorridorLightSwitch, Verbs.Look, Texts.CorridorLightSwitchLook);

    private static QuestRule LightSwitchUseRule() =>
        HotspotRuleHelpers.NoOpRule(RuleIds.CorridorLightSwitchUse, Hotspots.CorridorLightSwitch, Verbs.Use);

    private static QuestRule FloorLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.CorridorFloorLook, Hotspots.CorridorFloor, Verbs.Look, Texts.FloorLook);

    private static QuestRule FloorUseRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.CorridorFloorUse, Hotspots.CorridorFloor, Verbs.Use, Texts.FloorUse);

    private static QuestRule ExitLookRule() =>
        HotspotRuleHelpers.MessageRule(RuleIds.CorridorExitHallLook, Hotspots.CorridorExitHall, Verbs.Look, Texts.CorridorExitHallLook);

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
