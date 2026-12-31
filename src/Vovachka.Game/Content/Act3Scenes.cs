using Sanet.Quest.Definitions;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the three Act III scenes.</summary>
internal static class Act3Scenes
{
    internal static IReadOnlyList<SceneDefinition> Create() =>
    [
        VillageScene.Create(),
        BekishYardScene.Create(),
        GrandfatherYardScene.Create()
    ];
}
