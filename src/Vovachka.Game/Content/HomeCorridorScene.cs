using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the corridor scene.</summary>
internal static class HomeCorridorScene
{
    internal static SceneDefinition Create() => new(
        Scenes.HomeCorridor,
        Texts.SceneHomeCorridorName,
        SceneGeometry.DefaultExtent,
        [new SpawnPointDefinition(Spawns.HomeCorridorFromHall, new ScenePoint(876, 758), Facing.Down)],
        [
            SceneGeometry.NewHotspot(Hotspots.CorridorToilet, Scenes.HomeCorridor, 160, 160, 210, 402, 352, 576),
            SceneGeometry.NewHotspot(Hotspots.CorridorBath, Scenes.HomeCorridor, 576, 160, 210, 402, 680, 600),
            SceneGeometry.NewHotspot(Hotspots.CorridorKitchen, Scenes.HomeCorridor, 0, 144, 114, 450, 58, 600),
            SceneGeometry.NewHotspot(Hotspots.CorridorExitHall, Scenes.HomeCorridor, 704, 768, 370, 32, 894, 766)
        ],
        [new WalkAreaDefinition(SceneGeometry.FullBounds)],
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
