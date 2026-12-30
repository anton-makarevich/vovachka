using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds pharmacy exterior interaction rules.</summary>
internal static class PharmacyExteriorRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        Act2Rules.Message("pharmacy-exterior.sidewalk.look", Hotspots.PharmacyExteriorSidewalk, Verbs.Look, Texts.StreetSidewalkLook),
        Act2Rules.Message("pharmacy-exterior.sidewalk.use", Hotspots.PharmacyExteriorSidewalk, Verbs.Use, Texts.StreetSidewalkUse),
        StreetRules.ExitRule("pharmacy-exterior.exit.shop.walk", Hotspots.PharmacyExteriorExitShop, Verbs.Walk, Connections.PharmacyExteriorToShopExterior),
        Act2Rules.Message("pharmacy-exterior.exit.shop.look", Hotspots.PharmacyExteriorExitShop, Verbs.Look, Texts.StreetSidewalkLook),
        Act2Rules.Message("pharmacy-exterior.exit.shop.use", Hotspots.PharmacyExteriorExitShop, Verbs.Use, Texts.StreetSidewalkUse),
        Act2Rules.Message("pharmacy-exterior.entrance.look", Hotspots.PharmacyExteriorEntrance, Verbs.Look, Texts.PharmacyExteriorEntranceLook),
        StreetRules.ExitRule("pharmacy-exterior.entrance.use", Hotspots.PharmacyExteriorEntrance, Verbs.Use, Connections.PharmacyExteriorToPharmacyInterior),
        Act2Rules.NoOp("pharmacy-exterior.entrance.walk", Hotspots.PharmacyExteriorEntrance, Verbs.Walk),
        .. WindowRules(),
        Act2Rules.Message("pharmacy-exterior.sign.look", Hotspots.PharmacyExteriorSign, Verbs.Look, Texts.PharmacyExteriorSignLook),
        Act2Rules.Message("pharmacy-exterior.sign.use", Hotspots.PharmacyExteriorSign, Verbs.Use, Texts.PharmacyExteriorSignUse),
        Act2Rules.Message("pharmacy-exterior.notice.look", Hotspots.PharmacyExteriorNotice, Verbs.Look, Texts.ShopExteriorNoticeLook),
        Act2Rules.Message("pharmacy-exterior.notice.use", Hotspots.PharmacyExteriorNotice, Verbs.Use, Texts.ShopExteriorNoticeUse),
        .. BuildingRules("pharmacy-exterior.building", Hotspots.PharmacyExteriorBuilding),
        .. BuildingRules("pharmacy-exterior.building-middle", Hotspots.PharmacyExteriorBuildingMiddle),
        .. BuildingRules("pharmacy-exterior.building-side", Hotspots.PharmacyExteriorBuildingSide)
    ];

    private static IEnumerable<QuestRule> WindowRules()
    {
        yield return Act2Rules.Message("pharmacy-exterior.window.look", Hotspots.PharmacyExteriorWindow, Verbs.Look, Texts.PharmacyExteriorWindowLook);
        yield return Act2Rules.Message("pharmacy-exterior.window.use", Hotspots.PharmacyExteriorWindow, Verbs.Use, Texts.PharmacyExteriorWindowUse);
        yield return new QuestRule(
            Act2Rules.Id("pharmacy-exterior.window.hammer"),
            RuleMatch.ForHotspot(Hotspots.PharmacyExteriorWindow, tool: Items.Hammer),
            Effects:
            [
                new PlaySound(AudioCues.Glass),
                new SetFlag(Flags.PharmacyWindowBroken),
                new RemoveItem(Items.Hammer),
                new ShowMessage(Texts.ShopExteriorWindowBreak),
                new StartSequence(Sequences.AlarmDelay)
            ],
            Approach: InteractionApproach.Immediate);
        yield return Act2Rules.Message("pharmacy-exterior.window.broken.look", Hotspots.PharmacyExteriorWindowBroken, Verbs.Look, Texts.StreetWindowBrokenLook);
        yield return Act2Rules.Message("pharmacy-exterior.window.broken.use", Hotspots.PharmacyExteriorWindowBroken, Verbs.Use, Texts.StreetWindowBrokenUse);
    }

    private static IEnumerable<QuestRule> BuildingRules(string prefix, HotspotId hotspot)
    {
        yield return Act2Rules.Message($"{prefix}.look", hotspot, Verbs.Look, Texts.PharmacyExteriorBuildingLook);
        yield return Act2Rules.Message($"{prefix}.use", hotspot, Verbs.Use, Texts.PharmacyExteriorBuildingUse);
    }
}
