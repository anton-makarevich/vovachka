using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds village scene connections.</summary>
internal static class VillageConnections
{
    internal static IReadOnlyList<SceneConnectionDefinition> Create() =>
    [
        new SceneConnectionDefinition(
            Connections.VillageToBekishYard,
            Scenes.Village,
            Scenes.BekishYard,
            Spawns.BekishYardFromVillage,
            SceneConnectionTrigger.Hotspot,
            SceneTransitionStyle.WalkThrough,
            TriggerHotspot: Hotspots.VillageExitBekish),
        new SceneConnectionDefinition(
            Connections.VillageToGrandfatherYard,
            Scenes.Village,
            Scenes.GrandfatherYard,
            Spawns.GrandfatherYardFromVillage,
            SceneConnectionTrigger.Hotspot,
            SceneTransitionStyle.WalkThrough,
            TriggerHotspot: Hotspots.VillageExitGrandfather)
    ];
}
