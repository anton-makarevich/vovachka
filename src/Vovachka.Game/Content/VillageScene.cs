using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the minimal village arrival scene for Act III.</summary>
internal static class VillageScene
{
    internal static SceneDefinition Create() => new(
        Scenes.Village,
        Texts.SceneVillageName,
        SceneGeometry.DefaultExtent,
        [new SpawnPointDefinition(Spawns.VillageFromBus, new ScenePoint(550, 650), Facing.Down)],
        [],
        [
            SceneGeometry.WalkArea(
                (0, 544),
                (1100, 544),
                (1100, 800),
                (0, 800))
        ],
        [],
        [],
        BackgroundKey: Assets.VillageBackground);
}
