using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds village scene events.</summary>
internal static class VillageEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
        ChaseSceneEvents.DogChaseEnter(Scenes.Village)
    ];
}
