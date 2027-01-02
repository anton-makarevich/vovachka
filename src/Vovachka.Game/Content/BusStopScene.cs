using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the bus stop scene.</summary>
internal static class BusStopScene
{

    internal static SceneDefinition Create() => new(
        Scenes.BusStop,
        Texts.SceneBusStopName,
        SceneGeometry.DefaultExtent,
        [new SpawnPointDefinition(Spawns.BusStopFromStreet, new ScenePoint(1051, 661), Facing.Left, EntryEdge: SceneEdge.Right)],
        BusStopHotspots.Create(),
        [
            SceneGeometry.WalkArea(
                (0, 544),
                (1100, 544),
                (1100, 800),
                (0, 800))
        ],
        BusStopConnections.Create(),
        BusStopEvents.Create(),
        BackgroundKey: Assets.BusStopBackground,
        Sprites: Act2SceneSprites.CreateBusStop());
}
