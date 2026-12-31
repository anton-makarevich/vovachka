using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;
using DogEffects = Sanet.Vovachka.Game.Rules.Effects;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act III dog chase, sleep and retreat sequences.</summary>
internal static class Act3DogChaseSequences
{
    internal const double CaptureDistance = 50;
    internal static readonly ScenePoint VillageStart = new(550, 690);
    internal static readonly ScenePoint BekishStart = new(961, 600);
    internal static readonly TimeSpan BekishDelay = TimeSpan.FromSeconds(10);
    internal static readonly TimeSpan VillageSleepDuration = TimeSpan.FromSeconds(10);
    internal static readonly TimeSpan BekishSleepDuration = TimeSpan.FromSeconds(20);

    internal static IReadOnlyList<SequenceDefinition> Create() =>
    [
        new(
            Sequences.DogChaseBekishYard,
            SequenceScope.Chapter,
            [
                new WaitStep(BekishDelay),
                new ApplyEffectsStep([new DogEffects.BeginDogChase()])
            ],
            LocksInput: false),
        new(
            Sequences.DogPursuit,
            SequenceScope.Chapter,
            [
                new ApplyEffectsStep([new PlaySound(AudioCues.Dog)]),
                new PursueActorStep(
                    Actors.Dog,
                    Actors.Hero,
                    CaptureDistance,
                    [
                        new PlayMusic(AudioCues.MusicFailure),
                        new EndGame(Endings.DogCatch)
                    ])
            ],
            LocksInput: false),
        SleepWakeSequence(Sequences.DogSleepVillage, VillageSleepDuration),
        SleepWakeSequence(Sequences.DogSleepBekishYard, BekishSleepDuration),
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
