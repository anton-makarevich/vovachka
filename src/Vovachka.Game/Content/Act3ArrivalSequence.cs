using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act III village bus arrival and departure sequence.</summary>
internal static class Act3ArrivalSequence
{
    internal static SequenceDefinition Create() =>
        new(
            Sequences.Act3Arrival,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new SetActorVisible(Actors.Hero, false),
                    new SetFlag(Flags.BusVisible),
                    new PlaySound(AudioCues.BusEngine, Loop: true)
                ]),
                new MoveSceneSpriteStep(
                    Assets.BusStopBus,
                    Act2BusSequence.RightEntryPosition,
                    Act2SceneSprites.BusStopPosition,
                    Act2BusSequence.TravelDuration),
                new ApplyEffectsStep(
                [
                    new StopSound(AudioCues.BusEngine),
                    new PlaySound(AudioCues.BusStop, Loop: true)
                ]),
                new WaitStep(TimeSpan.FromSeconds(5)),
                new ApplyEffectsStep(
                [
                    new SetActorVisible(Actors.Hero, true),
                    new StopSound(AudioCues.BusStop),
                    new PlaySound(AudioCues.BusEngine, Loop: true)
                ]),
                new MoveSceneSpriteStep(
                    Assets.BusStopBus,
                    Act2SceneSprites.BusStopPosition,
                    Act2BusSequence.LeftExitPosition,
                    Act2BusSequence.TravelDuration),
                new ApplyEffectsStep(
                [
                    new StopSound(AudioCues.BusEngine),
                    new ClearFlag(Flags.BusVisible)
                ])
            ]);
}
