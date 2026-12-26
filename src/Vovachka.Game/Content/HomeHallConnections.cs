using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds hallway scene connections.</summary>
internal static class HomeHallConnections
{
    internal static IReadOnlyList<SceneConnectionDefinition> Create() =>
    [
        InternalConnection(Connections.HallToBedroom, Scenes.HomeBedroom, Spawns.HomeBedroomFromHall, SceneTransitionStyle.WalkThrough, Hotspots.HallExitBedroom),
        InternalConnection(Connections.HallToLiving, Scenes.HomeLiving, Spawns.HomeLivingFromHall, SceneTransitionStyle.WalkThrough, Hotspots.HallExitLiving),
        InternalConnection(Connections.HallToCorridor, Scenes.HomeCorridor, Spawns.HomeCorridorFromHall, SceneTransitionStyle.WalkThrough, Hotspots.HallExitCorridor),
        StreetConnection()
    ];

    private static SceneConnectionDefinition InternalConnection(
        SceneConnectionId id,
        SceneId to,
        SpawnId spawn,
        SceneTransitionStyle style,
        HotspotId hotspot) =>
        new(
            id,
            Scenes.HomeHall,
            to,
            spawn,
            SceneConnectionTrigger.Hotspot,
            style,
            Conditions: [new FlagClear(Flags.HallWardrobeOpen)],
            TriggerHotspot: hotspot);

    private static SceneConnectionDefinition StreetConnection() =>
        new(
            Connections.HallToStreet,
            Scenes.HomeHall,
            Scenes.Street,
            Spawns.StreetFromHall,
            SceneConnectionTrigger.Hotspot,
            SceneTransitionStyle.Fade,
            Conditions: [new FlagClear(Flags.HallWardrobeOpen), new HasItem(Items.Key)],
            Effects: [new RemoveItem(Items.Key), new StartChapter(Chapters.Act2)],
            TriggerHotspot: Hotspots.HallExitStreet);
}
