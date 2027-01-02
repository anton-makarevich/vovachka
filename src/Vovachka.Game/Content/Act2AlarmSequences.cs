using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;
using PolicemanEffects = Sanet.Vovachka.Game.Rules.Effects;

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
                new WaitStep(VovachkaChaseValues.AlarmDelay),
                new ApplyEffectsStep(
                [
                    new SetFlag(Flags.AlarmActive),
                    new PlaySound(AudioCues.Alarm, Loop: true),
                    new PolicemanEffects.EnsurePolicemanChase()
                ])
            ],
            LocksInput: false),
        new(
            Sequences.PharmacyAlarmDelay,
            SequenceScope.Chapter,
            [
                new WaitStep(VovachkaChaseValues.PharmacyAlarmDelay),
                new ApplyEffectsStep(
                [
                    new SetFlag(Flags.AlarmActive),
                    new PolicemanEffects.EnsurePolicemanChase()
                ])
            ],
            LocksInput: false)
    ];
}
