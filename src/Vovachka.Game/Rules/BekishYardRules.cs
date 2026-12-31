using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds Act III Bekish yard interaction rules.</summary>
internal static class BekishYardRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        Act3Rules.Message("bekish.floor.look", Hotspots.BekishYardFloor, Verbs.Look, Texts.VillagePathLook),
        Act3Rules.Message("bekish.floor.use", Hotspots.BekishYardFloor, Verbs.Use, Texts.VillagePathUse),
        Act3Rules.Message("bekish.exit.village.look", Hotspots.BekishYardExitVillage, Verbs.Look, Texts.VillagePathLook),
        Act3Rules.Message("bekish.exit.village.use", Hotspots.BekishYardExitVillage, Verbs.Use, Texts.VillagePathUse),
        new(
            Act3Rules.Id("bekish.exit.village.walk"),
            RuleMatch.ForHotspot(Hotspots.BekishYardExitVillage, Verbs.Walk),
            Effects: [new NavigateScene(Connections.BekishYardToVillage)],
            Approach: InteractionApproach.WalkThenApply),
        Act3Rules.Message("bekish.gate.look", Hotspots.BekishGate, Verbs.Look, Texts.BekishGateLook),
        Act3Rules.Message("bekish.gate.use", Hotspots.BekishGate, Verbs.Use, Texts.BekishGateUse),
        Act3Rules.Message("bekish.cellar.look", Hotspots.BekishCellar, Verbs.Look, Texts.BekishCellarLook),
        Act3Rules.Message("bekish.cellar.use", Hotspots.BekishCellar, Verbs.Use, Texts.BekishCellarUse),
        Act3Rules.Message("bekish.fence.look", Hotspots.BekishFence, Verbs.Look, Texts.VillageFenceLook),
        Act3Rules.Message("bekish.fence.use", Hotspots.BekishFence, Verbs.Use, Texts.VillageFenceUse),
        Act3Rules.Message("bekish.pear.look", Hotspots.BekishPear, Verbs.Look, Texts.VillagePearLook),
        Act3Rules.Message("bekish.pear.use", Hotspots.BekishPear, Verbs.Use, Texts.VillagePearUse),
        Act3Rules.Message("bekish.yas-house.look", Hotspots.BekishYasHouse, Verbs.Look, Texts.BekishYasHouseLook),
        Act3Rules.NoOp("bekish.yas-house.use", Hotspots.BekishYasHouse, Verbs.Use),
        Act3Rules.Message("bekish.yas-house.walk", Hotspots.BekishYasHouse, Verbs.Walk, Texts.BekishYasHouseWalk),
        Act3Rules.Message("bekish.house.look", Hotspots.BekishHouse, Verbs.Look, Texts.BekishHouseLook),
        Act3Rules.Message("bekish.house.use", Hotspots.BekishHouse, Verbs.Use, Texts.BekishHouseUse),
        Act3Rules.Message("bekish.house-door.look", Hotspots.BekishHouseDoor, Verbs.Look, Texts.BekishHouseLook),
        Act3Rules.Message("bekish.house-door.use", Hotspots.BekishHouseDoor, Verbs.Use, Texts.BekishHouseUse)
    ];
}
