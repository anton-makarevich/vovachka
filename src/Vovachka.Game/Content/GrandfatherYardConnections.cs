using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds grandfather yard scene connections.</summary>
internal static class GrandfatherYardConnections
{
    internal static IReadOnlyList<SceneConnectionDefinition> Create() =>
    [
        new SceneConnectionDefinition(
            Connections.GrandfatherYardToVillage,
            Scenes.GrandfatherYard,
            Scenes.Village,
            Spawns.VillageFromGrandfatherYard,
            SceneConnectionTrigger.Hotspot,
            SceneTransitionStyle.WalkThrough,
            TriggerHotspot: Hotspots.GrandfatherYardExitVillage)
    ];
}
