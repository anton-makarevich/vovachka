using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act III grandfather yard ending scene.</summary>
internal static class GrandfatherYardScene
{
    internal static SceneDefinition Create() => new(
        Scenes.GrandfatherYard,
        Texts.SceneGrandfatherYardName,
        SceneGeometry.DefaultExtent,
        [new SpawnPointDefinition(Spawns.GrandfatherYardFromVillage, new ScenePoint(1067, 677), Facing.Left, EntryEdge: SceneEdge.Right)],
        GrandfatherYardHotspots.Create(),
        [
            SceneGeometry.WalkArea(
                (0, 464),
                (466, 464),
                (466, 512),
                (1100, 512),
                (1100, 800),
                (0, 800))
        ],
        GrandfatherYardConnections.Create(),
        GrandfatherYardEvents.Create(),
        BackgroundKey: Assets.GrandfatherYardBackground,
        Sprites: Act3SceneSprites.CreateGrandfatherYard());
}
