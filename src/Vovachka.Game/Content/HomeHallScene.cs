using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the hallway scene.</summary>
internal static class HomeHallScene
{
    internal static SceneDefinition Create() => new(
        Scenes.HomeHall,
        Texts.SceneHomeHallName,
        new SceneExtent(550, 400),
        CreateSpawns(),
        HomeHallHotspots.Create(),
        [new WalkAreaDefinition(SceneGeometry.Rect(0, 0, 550, 400))],
        HomeHallConnections.Create(),
        [],
        BackgroundKey: Assets.HallwayBackground,
        AmbienceCue: AudioCues.MusicHall);

    private static IReadOnlyList<SpawnPointDefinition> CreateSpawns() =>
    [
        new SpawnPointDefinition(Spawns.HomeHallStart, new ScenePoint(294, 323), Facing.Up),
        new SpawnPointDefinition(Spawns.HomeHallFromBedroom, new ScenePoint(63, 367), Facing.Right),
        new SpawnPointDefinition(Spawns.HomeHallFromLiving, new ScenePoint(87, 384)),
        new SpawnPointDefinition(Spawns.HomeHallFromCorridor, new ScenePoint(167, 256), Facing.Left)
    ];
}
