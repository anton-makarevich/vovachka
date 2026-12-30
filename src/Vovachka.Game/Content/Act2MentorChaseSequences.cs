using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Act II policeman pursuit sequences.</summary>
internal static class Act2MentorChaseSequences
{
    private const double MentorCaptureDistance = 120;

    internal static IReadOnlyList<SequenceDefinition> Create() =>
    [
        MentorChase(Sequences.MentorChaseStreet, Scenes.Street, new ScenePoint(100, 698), Facing.Right),
        MentorChase(Sequences.MentorChaseShopExterior, Scenes.ShopExterior, new ScenePoint(100, 698), Facing.Right),
        MentorChase(Sequences.MentorChasePharmacyExterior, Scenes.PharmacyExterior, new ScenePoint(384, 698), Facing.Right),
        MentorChase(Sequences.MentorChaseShopInterior, Scenes.ShopInterior, new ScenePoint(60, 698), Facing.Right),
        MentorChase(Sequences.MentorChasePharmacyInterior, Scenes.PharmacyInterior, new ScenePoint(960, 698), Facing.Left),
        MentorChase(Sequences.MentorChaseBusStop, Scenes.BusStop, new ScenePoint(920, 698), Facing.Left)
    ];

    private static SequenceDefinition MentorChase(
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
                    new PlaySound(AudioCues.Mentor),
                    new PlaySound(AudioCues.MentorStep, Loop: true),
                    new PlaceActor(Actors.Mentor, scene, start, facing),
                    new SetActorVisible(Actors.Mentor, true)
                ]),
                new PursueActorStep(
                    Actors.Mentor,
                    Actors.Hero,
                    MentorCaptureDistance,
                    [
                        new StopSound(AudioCues.Alarm),
                        new StopSound(AudioCues.MentorStep),
                        new PlayMusic(AudioCues.MusicFailure),
                        new EndGame(Endings.Arrested)
                    ])
            ],
            LocksInput: false);
}
