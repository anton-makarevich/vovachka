using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Rules;
using DogEffects = Sanet.Vovachka.Game.Rules.Effects;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act III dog chase, sleep and retreat sequences.</summary>
internal static class Act3DogChaseSequences
{
    internal static IReadOnlyList<SequenceDefinition> Create() =>
    [
        new(
            Sequences.DogChaseBekishYard,
            SequenceScope.Chapter,
            [
                new WaitStep(VovachkaChaseValues.DogBekishDelay),
                new ApplyEffectsStep([new DogEffects.BeginDogChase()])
            ],
            LocksInput: false),
        ChaseSequenceFactory.CreateChaseSequence(
            Sequences.DogPursuit,
            Actors.Dog,
            Actors.Hero,
            VovachkaChaseValues.DogCaptureDistance,
            [new PlaySound(AudioCues.Dog)],
            Endings.DogCatch),
        SleepWakeSequence(Sequences.DogSleepVillage, VovachkaChaseValues.DogVillageSleepDuration),
        SleepWakeSequence(Sequences.DogSleepBekishYard, VovachkaChaseValues.DogBekishSleepDuration),
        new(
            Sequences.DogRetreat,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new ClearFlag(Flags.DogChasing),
                    new ClearFlag(Flags.DogAsleep),
                    new SetActorVisible(Actors.Dog, false)
                ])
            ])
    ];

    private static SequenceDefinition SleepWakeSequence(SequenceId id, TimeSpan duration) =>
        new(
            id,
            SequenceScope.Chapter,
            [
                new WaitStep(duration),
                new ApplyEffectsStep(
                [
                    new ClearFlag(Flags.DogAsleep),
                    new ShowMessage(Texts.DogWakes),
                    new Conditional(
                        new FlagClear(Flags.DogDead),
                        [new DogEffects.BeginDogChase()])
                ])
            ],
            LocksInput: false);
}
