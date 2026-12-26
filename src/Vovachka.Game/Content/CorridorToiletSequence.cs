using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the corridor toilet sequence.</summary>
internal static class CorridorToiletSequence
{
    internal static SequenceDefinition Create() =>
        new(
            Sequences.CorridorToilet,
            SequenceScope.Scene,
            [
                new PlaySoundStep(AudioCues.Toilet),
                new WaitStep(TimeSpan.FromSeconds(5)),
                new MoveActorStep(Actors.Hero, new ScenePoint(267, 627)),
                new WaitUntilArrivedStep(),
                new PlaySoundStep(AudioCues.Door),
                new ApplyEffectsStep(
                [
                    new SetFlag(Flags.ToiletDone),
                    new ClearFlag(Flags.CorridorToiletOpen),
                    new ShowMessage(Texts.CorridorToiletDone)
                ])
            ]);
}
