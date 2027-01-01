using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds PharmacyInterior scene events.</summary>
internal static class PharmacyInteriorEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
        ChaseSceneEvents.PolicemanAlarmEnter(Scenes.PharmacyInterior)
    ];
}
