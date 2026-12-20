using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the corridor scene.</summary>
internal static class HomeCorridorScene
{
    internal static SceneDefinition Create() => new(
        Scenes.HomeCorridor,
        Texts.SceneHomeCorridorName,
        new SceneExtent(800, 600),
        [new SpawnPointDefinition(Spawns.HomeCorridorFromHall, new ScenePoint(400, 300), Facing.Down)],
        [
            SceneGeometry.NewHotspot(Hotspots.CorridorToilet, Scenes.HomeCorridor, 560, 100, 100, 160, 540, 320),
            SceneGeometry.NewHotspot(Hotspots.CorridorBath, Scenes.HomeCorridor, 140, 100, 120, 160, 220, 320),
            SceneGeometry.NewHotspot(Hotspots.CorridorKitchen, Scenes.HomeCorridor, 340, 100, 120, 100, 400, 260),
            SceneGeometry.NewHotspot(Hotspots.CorridorExitHall, Scenes.HomeCorridor, 340, 560, 120, 40, 400, 500)
        ],
        [new WalkAreaDefinition(SceneGeometry.Rect(0, 0, 800, 600))],
        [
            new SceneConnectionDefinition(
                Connections.CorridorToHall,
                Scenes.HomeCorridor,
                Scenes.HomeHall,
                Spawns.HomeHallFromCorridor,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.WalkThrough,
                TriggerHotspot: Hotspots.CorridorExitHall)
        ],
        [],
        BackgroundKey: Assets.CorridorBackground);
}
