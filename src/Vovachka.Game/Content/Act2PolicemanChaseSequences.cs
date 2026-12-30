using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;
using PolicemanEffects = Sanet.Vovachka.Game.Rules.Effects;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Act II policeman pursuit sequences.</summary>
internal static class Act2PolicemanChaseSequences
{
    private const double PolicemanCaptureDistance = 30;

    internal static IReadOnlyList<SequenceDefinition> Create() =>
    [
        PolicemanChase(Sequences.PolicemanChaseStreet),
        PolicemanChase(Sequences.PolicemanChaseShopExterior),
        PolicemanChase(Sequences.PolicemanChasePharmacyExterior),
        PolicemanChase(Sequences.PolicemanChaseShopInterior),
        PolicemanChase(Sequences.PolicemanChasePharmacyInterior),
        PolicemanChase(Sequences.PolicemanChaseBusStop)
    ];

    private static SequenceDefinition PolicemanChase(SequenceId id) =>
        new(
            id,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new PlaySound(AudioCues.Policeman),
                    new PlaySound(AudioCues.PolicemanStep, Loop: true),
                    new PolicemanEffects.PlacePolicemanAtHeroSide(),
                    new SetActorVisible(Actors.Policeman, true)
                ]),
                new PursueActorStep(
                    Actors.Policeman,
                    Actors.Hero,
                    PolicemanCaptureDistance,
                    [
                        new StopSound(AudioCues.Alarm),
                        new StopSound(AudioCues.PolicemanStep),
                        new PlayMusic(AudioCues.MusicFailure),
                        new EndGame(Endings.Arrested)
                    ])
            ],
            LocksInput: false);
}
