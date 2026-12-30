using Sanet.Quest.Definitions;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act II scenes and the Act III village arrival scene.</summary>
internal static class Act2Scenes
{
    internal static IReadOnlyList<SceneDefinition> Create() =>
    [
        StreetScene.Create(),
        ShopExteriorScene.Create(),
        PharmacyExteriorScene.Create(),
        ShopInteriorScene.Create(),
        PharmacyInteriorScene.Create(),
        BusStopScene.Create(),
        VillageScene.Create()
    ];
}
