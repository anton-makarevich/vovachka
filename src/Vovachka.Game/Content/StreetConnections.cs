using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Street scene connections.</summary>
internal static class StreetConnections
{
    internal static IReadOnlyList<SceneConnectionDefinition> Create() =>
    [
            new SceneConnectionDefinition(
                Connections.StreetToShopExterior,
                Scenes.Street,
                Scenes.ShopExterior,
                Spawns.ShopExteriorFromStreet,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.WalkThrough,
                TriggerHotspot: Hotspots.StreetExitShop),
            new SceneConnectionDefinition(
                Connections.StreetToBusStop,
                Scenes.Street,
                Scenes.BusStop,
                Spawns.BusStopFromStreet,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.WalkThrough,
                TriggerHotspot: Hotspots.StreetExitBusStop)
        ];
}
