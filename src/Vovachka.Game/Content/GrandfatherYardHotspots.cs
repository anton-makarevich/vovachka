using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds grandfather yard hotspots from the legacy form controls.</summary>
internal static class GrandfatherYardHotspots
{
    internal static IReadOnlyList<HotspotDefinition> Create() =>
    [
        SceneGeometry.NewHotspot(Hotspots.GrandfatherYardPath, Scenes.GrandfatherYard, 464, 512, 578, 288, 750, 650, priority: -10),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherYardExitVillage, Scenes.GrandfatherYard, 1040, 512, 60, 288, 1067, 667, priority: 1),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherHouseEntrance, Scenes.GrandfatherYard, 0, 256, 114, 194, 60, 560),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherHouse, Scenes.GrandfatherYard, 112, 0, 450, 322, 337, 560),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherHouseRight, Scenes.GrandfatherYard, 608, 0, 274, 322, 745, 580),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherHouseRoof, Scenes.GrandfatherYard, 0, 0, 114, 258, 60, 560),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherAntenna, Scenes.GrandfatherYard, 560, 0, 50, 322, 585, 580),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherBushes, Scenes.GrandfatherYard, 880, 176, 220, 82, 990, 580),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherField, Scenes.GrandfatherYard, 880, 256, 220, 66, 990, 580),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherTower, Scenes.GrandfatherYard, 896, 112, 66, 66, 930, 580),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherFence, Scenes.GrandfatherYard, 896, 320, 204, 194, 1000, 650),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherYardLeft, Scenes.GrandfatherYard, 0, 464, 466, 258, 233, 620),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherYardMiddle, Scenes.GrandfatherYard, 464, 464, 130, 50, 500, 560),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherRoadMiddle, Scenes.GrandfatherYard, 704, 368, 194, 146, 800, 580),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherRoadConnector, Scenes.GrandfatherYard, 592, 448, 114, 66, 650, 580),
        SceneGeometry.NewHotspot(Hotspots.GrandfatherFlowers, Scenes.GrandfatherYard, 112, 320, 594, 130, 400, 560)
    ];
}
