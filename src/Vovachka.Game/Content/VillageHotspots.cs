using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Act III village hotspots from the legacy form controls.</summary>
internal static class VillageHotspots
{
    internal static IReadOnlyList<HotspotDefinition> Create() =>
    [
        SceneGeometry.NewHotspot(Hotspots.VillageStick, Scenes.Village, 208, 528, 194, 22, 200, 576, priority: 2),
        SceneGeometry.NewHotspot(Hotspots.VillageRoad, Scenes.Village, 48, 512, 1010, 288, 550, 650, priority: -10),
        SceneGeometry.NewHotspot(Hotspots.VillageExitBekish, Scenes.Village, 1056, 512, 44, 288, 1067, 667, priority: 1),
        SceneGeometry.NewHotspot(Hotspots.VillageExitGrandfather, Scenes.Village, 0, 512, 50, 288, 31, 667, priority: 1),
        SceneGeometry.NewHotspot(Hotspots.VillageFence, Scenes.Village, 0, 320, 1100, 194, 550, 560, priority: -2),
        SceneGeometry.NewHotspot(Hotspots.VillageField, Scenes.Village, 240, 240, 802, 82, 640, 580),
        SceneGeometry.NewHotspot(Hotspots.VillageFieldEdge, Scenes.Village, 0, 272, 242, 50, 120, 580),
        SceneGeometry.NewHotspot(Hotspots.VillageBushes, Scenes.Village, 0, 176, 242, 98, 120, 580),
        SceneGeometry.NewHotspot(Hotspots.VillageTower, Scenes.Village, 0, 112, 66, 66, 40, 580),
        SceneGeometry.NewHotspot(Hotspots.VillageForest, Scenes.Village, 352, 176, 674, 66, 680, 580),
        SceneGeometry.NewHotspot(Hotspots.VillagePear, Scenes.Village, 1024, 48, 76, 242, 1040, 580),
        SceneGeometry.NewHotspot(Hotspots.VillagePole, Scenes.Village, 208, 320, 66, 178, 240, 580),
        SceneGeometry.NewHotspot(Hotspots.VillageSignVaroni, Scenes.Village, 448, 328, 210, 66, 550, 580, priority: 1),
        SceneGeometry.NewHotspot(Hotspots.VillageSignBekish, Scenes.Village, 1017.3, 336, 82, 34, 1040, 580, priority: 1),
        SceneGeometry.NewHotspot(Hotspots.VillageSignGrandfather, Scenes.Village, 24, 336, 66, 34, 60, 580, priority: 1)
    ];
}
