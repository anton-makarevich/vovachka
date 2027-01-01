using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act III Bekish yard dog-chase scene.</summary>
internal static class BekishYardScene
{
    internal static SceneDefinition Create() => new(
        Scenes.BekishYard,
        Texts.SceneBekishYardName,
        SceneGeometry.DefaultExtent,
        [new SpawnPointDefinition(Spawns.BekishYardFromVillage, new ScenePoint(43, 693), Facing.Right, EntryEdge: SceneEdge.Left)],
        BekishYardHotspots.Create(),
        [
            SceneGeometry.WalkArea(
                (0, 528),
                (1100, 528),
                (1100, 800),
                (0, 800))
        ],
        BekishYardConnections.Create(),
        BekishYardEvents.Create(),
        InitialActors:
        [
            new ActorPlacementDefinition(
                Actors.Dog,
                Position: VovachkaChaseValues.DogBekishStart,
                Facing: Facing.Left)
        ],
        BackgroundKey: Assets.BekishYardBackground,
        Sprites: Act3SceneSprites.CreateBekishYard(),
        Labels: Act3SceneLabels.CreateBekishYard());
}
