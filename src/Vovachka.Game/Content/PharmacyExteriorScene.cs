using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the pharmacy exterior scene.</summary>
internal static class PharmacyExteriorScene
{

    internal static SceneDefinition Create() => new(
        Scenes.PharmacyExterior,
        Texts.ScenePharmacyExteriorName,
        SceneGeometry.DefaultExtent,
        [
            new SpawnPointDefinition(Spawns.PharmacyExteriorFromShop, new ScenePoint(59, 677), Facing.Right, EntryEdge: SceneEdge.Left),
            new SpawnPointDefinition(Spawns.PharmacyExteriorFromInterior, new ScenePoint(200, 533), Facing.Down, EntryEdge: SceneEdge.Top)
        ],
        PharmacyExteriorHotspots.Create(),
        [
            SceneGeometry.WalkArea(
                (0, 544),
                (140, 544),
                (140, 520),
                (320, 520),
                (320, 544),
                (1100, 544),
                (1100, 800),
                (0, 800))
        ],
        PharmacyExteriorConnections.Create(),
        PharmacyExteriorEvents.Create(),
        BackgroundKey: Assets.PharmacyExteriorBackground,
        Sprites: Act2SceneSprites.CreatePharmacyExterior());
}
