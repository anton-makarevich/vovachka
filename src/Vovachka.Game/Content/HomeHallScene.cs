using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the hallway scene.</summary>
internal static class HomeHallScene
{
    internal static SceneDefinition Create() => new(
        Scenes.HomeHall,
        Texts.SceneHomeHallName,
        SceneGeometry.DefaultExtent,
        CreateSpawns(),
        HomeHallHotspots.Create(),
        [HallFloor()],
        HomeHallConnections.Create(),
        [],
        BackgroundKey: Assets.HallwayBackground,
        Sprites: Act1SceneSprites.CreateHallway());

    private static WalkAreaDefinition HallFloor() =>
        SceneGeometry.WalkArea(
            (252, 420),
            (408, 420),
            (480, 440),
            (500, 480),
            (512, 510),
            (976, 514),
            (1086, 770),
            (8, 770),
            (164, 516),
            (188, 440));

    private static IReadOnlyList<SpawnPointDefinition> CreateSpawns() =>
    [
        new SpawnPointDefinition(Spawns.HomeHallStart, new ScenePoint(588, 646), Facing.Up),
        new SpawnPointDefinition(Spawns.HomeHallFromBedroom, new ScenePoint(126, 734), Facing.Right),
        new SpawnPointDefinition(Spawns.HomeHallFromLiving, new ScenePoint(174, 768)),
        new SpawnPointDefinition(Spawns.HomeHallFromCorridor, new ScenePoint(334, 512), Facing.Left)
    ];
}
