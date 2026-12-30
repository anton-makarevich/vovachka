using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds PharmacyExterior scene connections.</summary>
internal static class PharmacyExteriorConnections
{
    internal static IReadOnlyList<SceneConnectionDefinition> Create() =>
    [
            new SceneConnectionDefinition(
                Connections.PharmacyExteriorToShopExterior,
                Scenes.PharmacyExterior,
                Scenes.ShopExterior,
                Spawns.ShopExteriorFromPharmacy,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.WalkThrough,
                TriggerHotspot: Hotspots.PharmacyExteriorExitShop),
            new SceneConnectionDefinition(
                Connections.PharmacyExteriorToPharmacyInterior,
                Scenes.PharmacyExterior,
                Scenes.PharmacyInterior,
                Spawns.PharmacyInteriorFromStreet,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.Fade,
                Effects: [new PlaySound(AudioCues.Door)],
                TriggerHotspot: Hotspots.PharmacyExteriorEntrance)
        ];
}
