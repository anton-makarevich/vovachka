using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds Act II street interaction rules.</summary>
internal static class StreetRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        Act2Rules.Message("street.sidewalk.look", Hotspots.StreetSidewalk, Verbs.Look, Texts.StreetSidewalkLook),
        Act2Rules.Message("street.sidewalk.use", Hotspots.StreetSidewalk, Verbs.Use, Texts.StreetSidewalkUse),
        .. NeighborWindowRules("street.window.left", RuleIds.StreetWindowLeftHammer, Hotspots.StreetWindowLeft, Hotspots.StreetWindowLeftBroken, Flags.StreetWindowLeftBroken),
        .. NeighborWindowRules("street.window.middle", RuleIds.StreetWindowMiddleHammer, Hotspots.StreetWindowMiddle, Hotspots.StreetWindowMiddleBroken, Flags.StreetWindowMiddleBroken),
        .. NeighborWindowRules("street.window.right", RuleIds.StreetWindowRightHammer, Hotspots.StreetWindowRight, Hotspots.StreetWindowRightBroken, Flags.RightNeighborWindowBroken),
        .. HouseRules("street.house", Hotspots.StreetHouse),
        .. HouseRules("street.house-wall", Hotspots.StreetHouseWall),
        .. HouseRules("street.house-detail", Hotspots.StreetHouseDetail),
        Act2Rules.Message("street.home-entrance.look", Hotspots.StreetHomeEntrance, Verbs.Look, Texts.StreetHomeEntranceLook),
        Act2Rules.Message("street.home-entrance.use", Hotspots.StreetHomeEntrance, Verbs.Use, Texts.StreetHomeEntranceUse),
        Act2Rules.ToolMessage("street.home-entrance.hammer", Hotspots.StreetHomeEntrance, Items.Hammer, Texts.StreetHomeEntranceHammer),
        Act2Rules.NoOp("street.home-entrance.walk", Hotspots.StreetHomeEntrance, Verbs.Walk),
        ExitRule("street.exit.shop", Hotspots.StreetExitShop, Verbs.Walk, Connections.StreetToShopExterior),
        Act2Rules.Message("street.exit.shop.look", Hotspots.StreetExitShop, Verbs.Look, Texts.StreetSidewalkLook),
        Act2Rules.Message("street.exit.shop.use", Hotspots.StreetExitShop, Verbs.Use, Texts.StreetSidewalkUse),
        ExitRule("street.exit.bus-stop", Hotspots.StreetExitBusStop, Verbs.Walk, Connections.StreetToBusStop),
        Act2Rules.Message("street.exit.bus-stop.look", Hotspots.StreetExitBusStop, Verbs.Look, Texts.StreetSidewalkLook),
        Act2Rules.Message("street.exit.bus-stop.use", Hotspots.StreetExitBusStop, Verbs.Use, Texts.StreetSidewalkUse)
    ];

    internal static IEnumerable<QuestRule> NeighborWindowRules(
        string prefix,
        RuleId hammerRuleId,
        HotspotId window,
        HotspotId broken,
        FlagId brokenFlag)
    {
        yield return Act2Rules.Message($"{prefix}.look", window, Verbs.Look, Texts.StreetNeighborWindowLook);
        yield return Act2Rules.Message($"{prefix}.use", window, Verbs.Use, Texts.StreetNeighborWindowUse);
        yield return new QuestRule(
            hammerRuleId,
            RuleMatch.ForHotspot(window, tool: Items.Hammer),
            Effects:
            [
                new PlaySound(AudioCues.Glass),
                new SetFlag(brokenFlag),
                new RemoveItem(Items.Hammer),
                new ShowMessage(Texts.StreetWindowBreak),
                new StartSequence(Sequences.AlarmDelay)
            ],
            Approach: InteractionApproach.Immediate);
        yield return Act2Rules.Message($"{prefix}.broken.look", broken, Verbs.Look, Texts.StreetWindowBrokenLook);
        yield return Act2Rules.Message($"{prefix}.broken.use", broken, Verbs.Use, Texts.StreetWindowBrokenUse);
    }

    internal static IEnumerable<QuestRule> HouseRules(string prefix, HotspotId hotspot)
    {
        yield return Act2Rules.Message($"{prefix}.look", hotspot, Verbs.Look, Texts.StreetHouseLook);
        yield return Act2Rules.NoOp($"{prefix}.use", hotspot, Verbs.Use);
        yield return Act2Rules.ToolMessage($"{prefix}.hammer", hotspot, Items.Hammer, Texts.StreetHouseHammer);
    }

    internal static QuestRule ExitRule(string id, HotspotId hotspot, VerbId verb, SceneConnectionId connection) =>
        new(
            Act2Rules.Id(id),
            RuleMatch.ForHotspot(hotspot, verb),
            Effects: [new NavigateScene(connection)],
            Approach: InteractionApproach.WalkThenApply);
}
