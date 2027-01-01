using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act II street scene.</summary>
internal static class StreetScene
{

    internal static SceneDefinition Create() => new(
        Scenes.Street,
        Texts.SceneStreetName,
        SceneGeometry.DefaultExtent,
        [
            new SpawnPointDefinition(Spawns.StreetFromHall, new ScenePoint(796, 534), Facing.Right, EntryEdge: SceneEdge.Top),
            new SpawnPointDefinition(Spawns.StreetFromShop, new ScenePoint(1067, 667), Facing.Left, EntryEdge: SceneEdge.Right),
            new SpawnPointDefinition(Spawns.StreetFromBusStop, new ScenePoint(31, 667), Facing.Right, EntryEdge: SceneEdge.Left)
        ],
        StreetHotspots.Create(),
        [
            SceneGeometry.WalkArea(
                (0, 544),
                (680, 544),
                (680, 520),
                (900, 520),
                (900, 544),
                (1100, 544),
                (1100, 800),
                (0, 800))
        ],
        StreetConnections.Create(),
        StreetEvents.Create(),
        BackgroundKey: Assets.StreetBackground,
        Sprites: Act2SceneSprites.CreateStreet());
}
