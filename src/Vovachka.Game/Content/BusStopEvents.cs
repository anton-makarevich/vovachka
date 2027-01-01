using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds BusStop scene events.</summary>
internal static class BusStopEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
        ChaseSceneEvents.PolicemanAlarmEnter(Scenes.BusStop)
    ];
}
