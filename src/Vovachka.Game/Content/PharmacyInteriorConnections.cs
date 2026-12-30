using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds PharmacyInterior scene connections.</summary>
internal static class PharmacyInteriorConnections
{
    internal static IReadOnlyList<SceneConnectionDefinition> Create() =>
    [
            new SceneConnectionDefinition(
                Connections.PharmacyInteriorToPharmacyExterior,
                Scenes.PharmacyInterior,
                Scenes.PharmacyExterior,
                Spawns.PharmacyExteriorFromInterior,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.Fade,
                Effects: [new PlaySound(AudioCues.Door)],
                TriggerHotspot: Hotspots.PharmacyInteriorExit)
        ];
}
