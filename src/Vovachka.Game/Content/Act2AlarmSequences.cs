using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Act II alarm delay sequences.</summary>
internal static class Act2AlarmSequences
{
    internal static IReadOnlyList<SequenceDefinition> Create() =>
    [
        new(
            Sequences.AlarmDelay,
            SequenceScope.Chapter,
            [
                new WaitStep(TimeSpan.FromSeconds(5)),
                new ApplyEffectsStep(
                [
                    new SetFlag(Flags.AlarmActive),
                    new PlaySound(AudioCues.Alarm, Loop: true),
                    StartChaseInCurrentScene()
                ])
            ],
            LocksInput: false),
        new(
            Sequences.PharmacyAlarmDelay,
            SequenceScope.Chapter,
            [
                new WaitStep(TimeSpan.FromSeconds(10)),
                new ApplyEffectsStep(
                [
                    new SetFlag(Flags.AlarmActive),
                    StartChaseInCurrentScene()
                ])
            ],
            LocksInput: false)
    ];

    private static Conditional StartChaseInCurrentScene() =>
        new(
            new SceneIs(Scenes.Street),
            [new StartSequence(Sequences.MentorChaseStreet)],
            [
                new Conditional(
                    new SceneIs(Scenes.ShopExterior),
                    [new StartSequence(Sequences.MentorChaseShopExterior)],
                    [
                        new Conditional(
                            new SceneIs(Scenes.PharmacyExterior),
                            [new StartSequence(Sequences.MentorChasePharmacyExterior)],
                            [
                                new Conditional(
                                    new SceneIs(Scenes.ShopInterior),
                                    [new StartSequence(Sequences.MentorChaseShopInterior)],
                                    [
                                        new Conditional(
                                            new SceneIs(Scenes.PharmacyInterior),
                                            [new StartSequence(Sequences.MentorChasePharmacyInterior)],
                                            [
                                                new Conditional(
                                                    new SceneIs(Scenes.BusStop),
                                                    [new StartSequence(Sequences.MentorChaseBusStop)])
                                            ])
                                    ])
                            ])
                    ])
            ]);
}
