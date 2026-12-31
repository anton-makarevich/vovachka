using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Bekish yard scene connections.</summary>
internal static class BekishYardConnections
{
    internal static IReadOnlyList<SceneConnectionDefinition> Create() =>
    [
        new SceneConnectionDefinition(
            Connections.BekishYardToVillage,
            Scenes.BekishYard,
            Scenes.Village,
            Spawns.VillageFromBekishYard,
            SceneConnectionTrigger.Hotspot,
            SceneTransitionStyle.WalkThrough,
            TriggerHotspot: Hotspots.BekishYardExitVillage)
    ];
}
