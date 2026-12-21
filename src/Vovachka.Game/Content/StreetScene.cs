using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the minimal street scene where Act II starts.</summary>
internal static class StreetScene
{
    internal static SceneDefinition Create() => new(
        Scenes.Street,
        Texts.SceneStreetName,
        new SceneExtent(1000, 600),
        [new SpawnPointDefinition(Spawns.StreetFromHall, new ScenePoint(100, 300), Facing.Right)],
        [],
        [new WalkAreaDefinition(SceneGeometry.Rect(0, 0, 1000, 600))],
        [],
        [
            new SceneEventDefinition(
                SceneEvents.StreetEnter,
                SceneEventKind.Enter,
                Effects: [new StartSequence(Sequences.StreetTransition)])
        ],
        BackgroundKey: Assets.StreetBackground,
        AmbienceCue: AudioCues.MusicStreet);
}
