using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds PharmacyExterior scene events.</summary>
internal static class PharmacyExteriorEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
        ChaseSceneEvents.PolicemanAlarmEnter(Scenes.PharmacyExterior)
    ];
}
