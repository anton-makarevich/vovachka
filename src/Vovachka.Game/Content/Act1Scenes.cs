using Sanet.Quest.Definitions;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act I home scenes.</summary>
internal static class Act1Scenes
{
    internal static IReadOnlyList<SceneDefinition> Create() =>
    [
        HomeHallScene.Create(),
        HomeBedroomScene.Create(),
        HomeLivingScene.Create(),
        HomeCorridorScene.Create()
    ];
}
