using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Act II policeman pursuit sequences.</summary>
internal static class Act2PolicemanChaseSequences
{
    private const double PolicemanCaptureDistance = 120;

    internal static IReadOnlyList<SequenceDefinition> Create() =>
    [
        PolicemanChase(Sequences.PolicemanChaseStreet, Scenes.Street, new ScenePoint(100, 698), Facing.Right),
        PolicemanChase(Sequences.PolicemanChaseShopExterior, Scenes.ShopExterior, new ScenePoint(100, 698), Facing.Right),
        PolicemanChase(Sequences.PolicemanChasePharmacyExterior, Scenes.PharmacyExterior, new ScenePoint(384, 698), Facing.Right),
        PolicemanChase(Sequences.PolicemanChaseShopInterior, Scenes.ShopInterior, new ScenePoint(60, 698), Facing.Right),
        PolicemanChase(Sequences.PolicemanChasePharmacyInterior, Scenes.PharmacyInterior, new ScenePoint(960, 698), Facing.Left),
        PolicemanChase(Sequences.PolicemanChaseBusStop, Scenes.BusStop, new ScenePoint(920, 698), Facing.Left)
    ];

    private static SequenceDefinition PolicemanChase(
        SequenceId id,
        SceneId scene,
        ScenePoint start,
        Facing facing) =>
        new(
            id,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new PlaySound(AudioCues.Policeman),
                    new PlaySound(AudioCues.PolicemanStep, Loop: true),
                    new PlaceActor(Actors.Policeman, scene, start, facing),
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
