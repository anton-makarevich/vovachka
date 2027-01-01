using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds BusStop scene connections.</summary>
internal static class BusStopConnections
{
    internal static IReadOnlyList<SceneConnectionDefinition> Create() =>
    [
            new SceneConnectionDefinition(
                Connections.BusStopToStreet,
                Scenes.BusStop,
                Scenes.Street,
                Spawns.StreetFromBusStop,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.WalkThrough,
                TriggerHotspot: Hotspots.BusStopExitStreet),
            new SceneConnectionDefinition(
                Connections.BusStopToVillage,
                Scenes.BusStop,
                Scenes.Village,
                Spawns.VillageFromBus,
                SceneConnectionTrigger.TravelNode,
                SceneTransitionStyle.Travel,
                Conditions: [new FlagSet(Flags.BusCorrectDestination)],
                Effects:
                [
                    new ClearFlag(Flags.AlarmActive),
                    new ClearFlag(Flags.BusCorrectDestination),
                    new StopSound(AudioCues.Alarm),
                    new StopSound(AudioCues.PolicemanStep),
                    new StartChapter(Chapters.Act3)
                ])
        ];
}
