using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds ShopInterior scene events.</summary>
internal static class ShopInteriorEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
        ChaseSceneEvents.PolicemanAlarmEnter(Scenes.ShopInterior)
    ];
}
