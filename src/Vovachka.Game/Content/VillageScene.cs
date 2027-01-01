using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act III village scene.</summary>
internal static class VillageScene
{
    internal static SceneDefinition Create() => new(
        Scenes.Village,
        Texts.SceneVillageName,
        SceneGeometry.DefaultExtent,
        [
            new SpawnPointDefinition(Spawns.VillageFromBus, new ScenePoint(603, 725), Facing.Down, EntryEdge: SceneEdge.Bottom),
            new SpawnPointDefinition(Spawns.VillageFromBekishYard, new ScenePoint(1067, 667), Facing.Left, EntryEdge: SceneEdge.Right),
            new SpawnPointDefinition(Spawns.VillageFromGrandfatherYard, new ScenePoint(31, 667), Facing.Right, EntryEdge: SceneEdge.Left)
        ],
        VillageHotspots.Create(),
        [
            SceneGeometry.WalkArea(
                (0, 512),
                (1100, 512),
                (1100, 800),
                (0, 800))
        ],
        VillageConnections.Create(),
        VillageEvents.Create(),
        BackgroundKey: Assets.VillageBackground,
        Sprites: Act3SceneSprites.CreateVillage(),
        Labels: Act3SceneLabels.CreateVillage());
}
