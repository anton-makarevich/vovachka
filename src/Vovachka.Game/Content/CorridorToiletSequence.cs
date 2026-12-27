using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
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
                new ApplyEffectsStep(
                [
                    new PlaceActor(
                        Actors.Hero,
                        Scenes.HomeCorridor,
                        HomeCorridorScene.ToiletSeatStandPoint,
                        Facing.Up),
                    new PlaySound(AudioCues.Toilet),
                    new SetActorActing(Actors.Hero, true)
                ]),
                new WaitStep(TimeSpan.FromSeconds(5)),
                new ApplyEffectsStep([new SetActorActing(Actors.Hero, false)]),
                new MoveActorStep(Actors.Hero, HomeCorridorScene.ToiletExitStandPoint),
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
