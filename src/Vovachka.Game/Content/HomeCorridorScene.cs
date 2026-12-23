using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the corridor scene.</summary>
internal static class HomeCorridorScene
{
    internal static SceneDefinition Create() => new(
        Scenes.HomeCorridor,
        Texts.SceneHomeCorridorName,
        new SceneExtent(550, 400),
        [new SpawnPointDefinition(Spawns.HomeCorridorFromHall, new ScenePoint(438, 379), Facing.Down)],
        [
            SceneGeometry.NewHotspot(Hotspots.CorridorToilet, Scenes.HomeCorridor, 80, 80, 105, 201, 176, 288),
            SceneGeometry.NewHotspot(Hotspots.CorridorBath, Scenes.HomeCorridor, 288, 80, 105, 201, 340, 300),
            SceneGeometry.NewHotspot(Hotspots.CorridorKitchen, Scenes.HomeCorridor, 0, 72, 57, 225, 29, 300),
            SceneGeometry.NewHotspot(Hotspots.CorridorExitHall, Scenes.HomeCorridor, 352, 384, 185, 16, 447, 383)
        ],
        [new WalkAreaDefinition(SceneGeometry.Rect(0, 0, 550, 400))],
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
