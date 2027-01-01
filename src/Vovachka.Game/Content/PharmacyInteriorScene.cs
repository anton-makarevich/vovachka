using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the pharmacy interior scene.</summary>
internal static class PharmacyInteriorScene
{

    internal static SceneDefinition Create() => new(
        Scenes.PharmacyInterior,
        Texts.ScenePharmacyInteriorName,
        SceneGeometry.DefaultExtent,
        [new SpawnPointDefinition(Spawns.PharmacyInteriorFromStreet, new ScenePoint(1051, 709), Facing.Left, EntryEdge: SceneEdge.Right)],
        PharmacyInteriorHotspots.Create(),
        [
            SceneGeometry.WalkArea(
                (0, 596),
                (1100, 596),
                (1100, 800),
                (0, 800))
        ],
        PharmacyInteriorConnections.Create(),
        PharmacyInteriorEvents.Create(),
        BackgroundKey: Assets.PharmacyInteriorBackground,
        Sprites: Act2SceneSprites.CreatePharmacyInterior(),
        Labels: Act2SceneLabels.CreatePharmacyInterior());
}
