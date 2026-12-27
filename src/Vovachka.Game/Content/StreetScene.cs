using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the minimal street scene where Act II starts.</summary>
internal static class StreetScene
{
    internal static SceneDefinition Create() => new(
        Scenes.Street,
        Texts.SceneStreetName,
        SceneGeometry.DefaultExtent,
        [new SpawnPointDefinition(Spawns.StreetFromHall, new ScenePoint(796, 534), Facing.Right)],
        [],
        [
            SceneGeometry.WalkArea(
                (0, 544),
                (680, 544),
                (680, 520),
                (900, 520),
                (900, 544),
                (1100, 544),
                (1100, 800),
                (0, 800))
        ],
        [],
        [
            new SceneEventDefinition(
                SceneEvents.StreetEnter,
                SceneEventKind.Enter,
                Effects: [new StartSequence(Sequences.StreetTransition)])
        ],
        BackgroundKey: Assets.StreetBackground);
}
