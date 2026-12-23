using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the minimal street scene where Act II starts.</summary>
internal static class StreetScene
{
    internal static SceneDefinition Create() => new(
        Scenes.Street,
        Texts.SceneStreetName,
        new SceneExtent(550, 400),
        [new SpawnPointDefinition(Spawns.StreetFromHall, new ScenePoint(398, 267), Facing.Right)],
        [],
        [new WalkAreaDefinition(SceneGeometry.Rect(0, 0, 550, 400))],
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
