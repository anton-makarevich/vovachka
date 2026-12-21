using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the hallway scene.</summary>
internal static class HomeHallScene
{
    internal static SceneDefinition Create() => new(
        Scenes.HomeHall,
        Texts.SceneHomeHallName,
        new SceneExtent(800, 600),
        CreateSpawns(),
        HomeHallHotspots.Create(),
        [new WalkAreaDefinition(SceneGeometry.Rect(0, 0, 800, 600))],
        HomeHallConnections.Create(),
        [],
        BackgroundKey: Assets.HallwayBackground,
        AmbienceCue: AudioCues.MusicHall);

    private static IReadOnlyList<SpawnPointDefinition> CreateSpawns() =>
    [
        new SpawnPointDefinition(Spawns.HomeHallStart, new ScenePoint(400, 300), Facing.Up),
        new SpawnPointDefinition(Spawns.HomeHallFromBedroom, new ScenePoint(120, 300), Facing.Right),
        new SpawnPointDefinition(Spawns.HomeHallFromLiving, new ScenePoint(400, 500)),
        new SpawnPointDefinition(Spawns.HomeHallFromCorridor, new ScenePoint(680, 300), Facing.Left)
    ];
}
