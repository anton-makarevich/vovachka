using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Bekish yard hotspots from the legacy form controls.</summary>
internal static class BekishYardHotspots
{
    internal static IReadOnlyList<HotspotDefinition> Create() =>
    [
        SceneGeometry.NewHotspot(Hotspots.BekishYardFloor, Scenes.BekishYard, 48, 528, 1026, 272, 550, 650, priority: -10),
        SceneGeometry.NewHotspot(Hotspots.BekishYardExitVillage, Scenes.BekishYard, 0, 528, 50, 272, 31, 667, priority: 1),
        SceneGeometry.NewHotspot(Hotspots.BekishGate, Scenes.BekishYard, 880, 336, 130, 194, 945, 570),
        SceneGeometry.NewHotspot(Hotspots.BekishCellar, Scenes.BekishYard, 224, 288, 642, 258, 550, 580),
        SceneGeometry.NewHotspot(Hotspots.BekishFence, Scenes.BekishYard, 0, 320, 242, 194, 120, 600),
        SceneGeometry.NewHotspot(Hotspots.BekishPear, Scenes.BekishYard, 16, 16, 290, 290, 160, 580),
        SceneGeometry.NewHotspot(Hotspots.BekishYasHouse, Scenes.BekishYard, 480, 96, 130, 146, 545, 580),
        SceneGeometry.NewHotspot(Hotspots.BekishHouse, Scenes.BekishYard, 784, 80, 316, 210, 940, 580),
        SceneGeometry.NewHotspot(Hotspots.BekishHouseDoor, Scenes.BekishYard, 896, 288, 204, 50, 1000, 570, priority: 1)
    ];
}
