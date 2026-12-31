using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds Act III grandfather yard interaction rules.</summary>
internal static class GrandfatherYardRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        Act3Rules.Message("grandfather.path.look", Hotspots.GrandfatherYardPath, Verbs.Look, Texts.VillagePathLook),
        Act3Rules.Message("grandfather.path.use", Hotspots.GrandfatherYardPath, Verbs.Use, Texts.VillagePathUse),
        Act3Rules.Message("grandfather.exit.village.look", Hotspots.GrandfatherYardExitVillage, Verbs.Look, Texts.VillagePathLook),
        Act3Rules.Message("grandfather.exit.village.use", Hotspots.GrandfatherYardExitVillage, Verbs.Use, Texts.VillagePathUse),
        new(
            Act3Rules.Id("grandfather.exit.village.walk"),
            RuleMatch.ForHotspot(Hotspots.GrandfatherYardExitVillage, Verbs.Walk),
            Effects: [new NavigateScene(Connections.GrandfatherYardToVillage)],
            Approach: InteractionApproach.WalkThenApply),
        Act3Rules.Message("grandfather.house-entrance.look", Hotspots.GrandfatherHouseEntrance, Verbs.Look, Texts.GrandfatherHouseEntranceLook),
        Act3Rules.Message("grandfather.house-entrance.use", Hotspots.GrandfatherHouseEntrance, Verbs.Use, Texts.GrandfatherHouseEntranceUse),
        Act3Rules.Message("grandfather.house.look", Hotspots.GrandfatherHouse, Verbs.Look, Texts.GrandfatherHouseLook),
        Act3Rules.Message("grandfather.house.use", Hotspots.GrandfatherHouse, Verbs.Use, Texts.GrandfatherHouseUse),
        Act3Rules.Message("grandfather.house-right.look", Hotspots.GrandfatherHouseRight, Verbs.Look, Texts.GrandfatherHouseLook),
        Act3Rules.Message("grandfather.house-right.use", Hotspots.GrandfatherHouseRight, Verbs.Use, Texts.GrandfatherHouseUse),
        Act3Rules.Message("grandfather.roof.look", Hotspots.GrandfatherHouseRoof, Verbs.Look, Texts.GrandfatherHouseLook),
        Act3Rules.Message("grandfather.roof.use", Hotspots.GrandfatherHouseRoof, Verbs.Use, Texts.GrandfatherRoofUse),
        Act3Rules.Message("grandfather.antenna.look", Hotspots.GrandfatherAntenna, Verbs.Look, Texts.GrandfatherAntennaLook),
        Act3Rules.Message("grandfather.antenna.use", Hotspots.GrandfatherAntenna, Verbs.Use, Texts.GrandfatherAntennaUse),
        Act3Rules.Message("grandfather.bushes.look", Hotspots.GrandfatherBushes, Verbs.Look, Texts.VillageBushesLook),
        Act3Rules.NoOp("grandfather.bushes.use", Hotspots.GrandfatherBushes, Verbs.Use),
        Act3Rules.Message("grandfather.bushes.walk", Hotspots.GrandfatherBushes, Verbs.Walk, Texts.VillageBushesWalk),
        Act3Rules.Message("grandfather.field.look", Hotspots.GrandfatherField, Verbs.Look, Texts.VillageFieldLook),
        Act3Rules.NoOp("grandfather.field.use", Hotspots.GrandfatherField, Verbs.Use),
        Act3Rules.Message("grandfather.field.walk", Hotspots.GrandfatherField, Verbs.Walk, Texts.VillageFieldWalk),
        Act3Rules.Message("grandfather.tower.look", Hotspots.GrandfatherTower, Verbs.Look, Texts.VillageTowerLook),
        Act3Rules.Message("grandfather.tower.use", Hotspots.GrandfatherTower, Verbs.Use, Texts.GrandfatherTowerUse),
        Act3Rules.Message("grandfather.fence.look", Hotspots.GrandfatherFence, Verbs.Look, Texts.VillageFenceLook),
        Act3Rules.Message("grandfather.fence.use", Hotspots.GrandfatherFence, Verbs.Use, Texts.VillageFenceUse),
        Act3Rules.Message("grandfather.yard-left.look", Hotspots.GrandfatherYardLeft, Verbs.Look, Texts.GrandfatherYardLook),
        Act3Rules.Message("grandfather.yard-left.use", Hotspots.GrandfatherYardLeft, Verbs.Use, Texts.GrandfatherYardUse),
        Act3Rules.Message("grandfather.yard-middle.look", Hotspots.GrandfatherYardMiddle, Verbs.Look, Texts.GrandfatherYardLook),
        Act3Rules.Message("grandfather.yard-middle.use", Hotspots.GrandfatherYardMiddle, Verbs.Use, Texts.GrandfatherYardUse),
        Act3Rules.Message("grandfather.road-middle.look", Hotspots.GrandfatherRoadMiddle, Verbs.Look, Texts.VillagePathLook),
        Act3Rules.Message("grandfather.road-middle.use", Hotspots.GrandfatherRoadMiddle, Verbs.Use, Texts.VillagePathUse),
        Act3Rules.Message("grandfather.road-connector.look", Hotspots.GrandfatherRoadConnector, Verbs.Look, Texts.VillagePathLook),
        Act3Rules.Message("grandfather.road-connector.use", Hotspots.GrandfatherRoadConnector, Verbs.Use, Texts.VillagePathUse),
        Act3Rules.Message("grandfather.flowers.look", Hotspots.GrandfatherFlowers, Verbs.Look, Texts.GrandfatherFlowersLook),
        Act3Rules.Message("grandfather.flowers.use", Hotspots.GrandfatherFlowers, Verbs.Use, Texts.VillageFenceUse)
    ];
}
