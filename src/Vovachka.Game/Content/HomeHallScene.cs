using Sanet.Quest;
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
        [new WalkAreaDefinition(SceneGeometry.FullBounds)],
        HomeHallConnections.Create(),
        [],
        BackgroundKey: Assets.HallwayBackground,
        AmbienceCue: AudioCues.MusicHall,
        Sprites: Act1SceneSprites.CreateHallway());

    private static IReadOnlyList<SpawnPointDefinition> CreateSpawns() =>
    [
        new SpawnPointDefinition(Spawns.HomeHallStart, new ScenePoint(588, 646), Facing.Up),
        new SpawnPointDefinition(Spawns.HomeHallFromBedroom, new ScenePoint(126, 734), Facing.Right),
        new SpawnPointDefinition(Spawns.HomeHallFromLiving, new ScenePoint(174, 768)),
        new SpawnPointDefinition(Spawns.HomeHallFromCorridor, new ScenePoint(334, 512), Facing.Left)
    ];
}
