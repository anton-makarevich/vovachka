using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds BusStop scene events.</summary>
internal static class BusStopEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
            new SceneEventDefinition(
                SceneEvents.BusStopAlarm,
                SceneEventKind.Enter,
                Conditions: [new FlagSet(Flags.AlarmActive)],
                Effects: [new StartSequence(Sequences.PolicemanChaseBusStop)])
        ];
}
