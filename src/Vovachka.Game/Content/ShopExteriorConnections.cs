using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds ShopExterior scene connections.</summary>
internal static class ShopExteriorConnections
{
    internal static IReadOnlyList<SceneConnectionDefinition> Create() =>
    [
            new SceneConnectionDefinition(
                Connections.ShopExteriorToStreet,
                Scenes.ShopExterior,
                Scenes.Street,
                Spawns.StreetFromShop,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.WalkThrough,
                TriggerHotspot: Hotspots.ShopExteriorExitStreet),
            new SceneConnectionDefinition(
                Connections.ShopExteriorToPharmacyExterior,
                Scenes.ShopExterior,
                Scenes.PharmacyExterior,
                Spawns.PharmacyExteriorFromShop,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.WalkThrough,
                TriggerHotspot: Hotspots.ShopExteriorExitPharmacy),
            new SceneConnectionDefinition(
                Connections.ShopExteriorToShopInterior,
                Scenes.ShopExterior,
                Scenes.ShopInterior,
                Spawns.ShopInteriorFromStreet,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.Fade,
                Effects: [new PlaySound(AudioCues.Door)],
                TriggerHotspot: Hotspots.ShopExteriorEntrance)
        ];
}
