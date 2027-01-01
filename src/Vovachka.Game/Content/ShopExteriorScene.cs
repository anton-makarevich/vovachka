using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the shop exterior scene.</summary>
internal static class ShopExteriorScene
{

    internal static SceneDefinition Create() => new(
        Scenes.ShopExterior,
        Texts.SceneShopExteriorName,
        SceneGeometry.DefaultExtent,
        [
            new SpawnPointDefinition(Spawns.ShopExteriorFromStreet, new ScenePoint(59, 693), Facing.Right, EntryEdge: SceneEdge.Left),
            new SpawnPointDefinition(Spawns.ShopExteriorFromPharmacy, new ScenePoint(1067, 667), Facing.Left, EntryEdge: SceneEdge.Right),
            new SpawnPointDefinition(Spawns.ShopExteriorFromInterior, new ScenePoint(933, 533), Facing.Down, EntryEdge: SceneEdge.Top)
        ],
        ShopExteriorHotspots.Create(),
        [
            SceneGeometry.WalkArea(
                (0, 544),
                (760, 544),
                (760, 520),
                (1010, 520),
                (1010, 544),
                (1100, 544),
                (1100, 800),
                (0, 800))
        ],
        ShopExteriorConnections.Create(),
        ShopExteriorEvents.Create(),
        BackgroundKey: Assets.ShopExteriorBackground,
        Sprites: Act2SceneSprites.CreateShopExterior());
}
