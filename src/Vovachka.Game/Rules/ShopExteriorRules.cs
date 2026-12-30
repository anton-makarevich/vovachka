using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds shop exterior interaction rules.</summary>
internal static class ShopExteriorRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        Act2Rules.Message("shop-exterior.sidewalk.look", Hotspots.ShopExteriorSidewalk, Verbs.Look, Texts.StreetSidewalkLook),
        Act2Rules.Message("shop-exterior.sidewalk.use", Hotspots.ShopExteriorSidewalk, Verbs.Use, Texts.StreetSidewalkUse),
        StreetRules.ExitRule("shop-exterior.exit.street.walk", Hotspots.ShopExteriorExitStreet, Verbs.Walk, Connections.ShopExteriorToStreet),
        Act2Rules.Message("shop-exterior.exit.street.look", Hotspots.ShopExteriorExitStreet, Verbs.Look, Texts.StreetSidewalkLook),
        Act2Rules.Message("shop-exterior.exit.street.use", Hotspots.ShopExteriorExitStreet, Verbs.Use, Texts.StreetSidewalkUse),
        StreetRules.ExitRule("shop-exterior.exit.pharmacy.walk", Hotspots.ShopExteriorExitPharmacy, Verbs.Walk, Connections.ShopExteriorToPharmacyExterior),
        Act2Rules.Message("shop-exterior.exit.pharmacy.look", Hotspots.ShopExteriorExitPharmacy, Verbs.Look, Texts.StreetSidewalkLook),
        Act2Rules.Message("shop-exterior.exit.pharmacy.use", Hotspots.ShopExteriorExitPharmacy, Verbs.Use, Texts.StreetSidewalkUse),
        Act2Rules.Message("shop-exterior.entrance.look", Hotspots.ShopExteriorEntrance, Verbs.Look, Texts.ShopExteriorEntranceLook),
        StreetRules.ExitRule("shop-exterior.entrance.use", Hotspots.ShopExteriorEntrance, Verbs.Use, Connections.ShopExteriorToShopInterior),
        Act2Rules.NoOp("shop-exterior.entrance.walk", Hotspots.ShopExteriorEntrance, Verbs.Walk),
        Act2Rules.Message("shop-exterior.notice.look", Hotspots.ShopExteriorNotice, Verbs.Look, Texts.ShopExteriorNoticeLook),
        Act2Rules.Message("shop-exterior.notice.use", Hotspots.ShopExteriorNotice, Verbs.Use, Texts.ShopExteriorNoticeUse),
        .. WindowRules(),
        .. ShopWindowRules(),
        .. StreetRules.HouseRules("shop-exterior.house", Hotspots.ShopExteriorHouse),
        .. StreetRules.HouseRules("shop-exterior.side", Hotspots.ShopExteriorSide),
        .. StreetRules.HouseRules("shop-exterior.wall", Hotspots.ShopExteriorWall),
        Act2Rules.Message("shop-exterior.goods.look", Hotspots.ShopExteriorGoods, Verbs.Look, Texts.ShopExteriorGoodsLook),
        Act2Rules.Message("shop-exterior.goods.use", Hotspots.ShopExteriorGoods, Verbs.Use, Texts.ShopExteriorGoodsUse)
    ];

    private static IEnumerable<QuestRule> WindowRules()
    {
        yield return Act2Rules.Message("shop-exterior.window.look", Hotspots.ShopExteriorWindow, Verbs.Look, Texts.StreetNeighborWindowLook);
        yield return Act2Rules.Message("shop-exterior.window.use", Hotspots.ShopExteriorWindow, Verbs.Use, Texts.StreetNeighborWindowUse);
        yield return new QuestRule(
            Act2Rules.Id("shop-exterior.window.hammer"),
            RuleMatch.ForHotspot(Hotspots.ShopExteriorWindow, tool: Items.Hammer),
            Effects:
            [
                new PlaySound(AudioCues.Glass),
                new SetFlag(Flags.RightNeighborWindowBroken),
                new RemoveItem(Items.Hammer),
                new ShowMessage(Texts.StreetWindowBreak),
                new StartSequence(Sequences.AlarmDelay)
            ],
            Approach: InteractionApproach.Immediate);
        yield return Act2Rules.Message("shop-exterior.window.broken.look", Hotspots.ShopExteriorWindowBroken, Verbs.Look, Texts.StreetWindowBrokenLook);
        yield return Act2Rules.Message("shop-exterior.window.broken.use", Hotspots.ShopExteriorWindowBroken, Verbs.Use, Texts.StreetWindowBrokenUse);
    }

    private static IEnumerable<QuestRule> ShopWindowRules()
    {
        yield return Act2Rules.Message("shop-exterior.shop-window.look", Hotspots.ShopExteriorShopWindow, Verbs.Look, Texts.ShopExteriorShopWindowLook);
        yield return Act2Rules.Message("shop-exterior.shop-window.use", Hotspots.ShopExteriorShopWindow, Verbs.Use, Texts.ShopExteriorShopWindowUse);
        yield return new QuestRule(
            Act2Rules.Id("shop-exterior.shop-window.hammer"),
            RuleMatch.ForHotspot(Hotspots.ShopExteriorShopWindow, tool: Items.Hammer),
            Effects:
            [
                new PlaySound(AudioCues.Glass),
                new SetFlag(Flags.ShopWindowBroken),
                new RemoveItem(Items.Hammer),
                new ShowMessage(Texts.ShopExteriorWindowBreak),
                new StartSequence(Sequences.AlarmDelay)
            ],
            Approach: InteractionApproach.Immediate);
        yield return Act2Rules.Message("shop-exterior.shop-window.broken.look", Hotspots.ShopExteriorShopWindowBroken, Verbs.Look, Texts.StreetWindowBrokenLook);
        yield return Act2Rules.Message("shop-exterior.shop-window.broken.use", Hotspots.ShopExteriorShopWindowBroken, Verbs.Use, Texts.StreetWindowBrokenUse);
    }
}
