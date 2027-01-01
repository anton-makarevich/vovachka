using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds ShopExterior scene events.</summary>
internal static class ShopExteriorEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
        ChaseSceneEvents.PolicemanAlarmEnter(Scenes.ShopExterior)
    ];
}
