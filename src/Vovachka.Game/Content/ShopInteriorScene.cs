using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the shop interior scene.</summary>
internal static class ShopInteriorScene
{

    internal static SceneDefinition Create() => new(
        Scenes.ShopInterior,
        Texts.SceneShopInteriorName,
        SceneGeometry.DefaultExtent,
        [new SpawnPointDefinition(Spawns.ShopInteriorFromStreet, new ScenePoint(43, 693), Facing.Right, EntryEdge: SceneEdge.Left)],
        ShopInteriorHotspots.Create(),
        [
            SceneGeometry.WalkArea(
                (0, 596),
                (1100, 596),
                (1100, 800),
                (0, 800))
        ],
        ShopInteriorConnections.Create(),
        ShopInteriorEvents.Create(),
        BackgroundKey: Assets.ShopInteriorBackground,
        Sprites: Act2SceneSprites.CreateShopInterior(),
        Labels: Act2SceneLabels.CreateShopInterior());
}
