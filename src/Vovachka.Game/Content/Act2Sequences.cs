using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act II alarm, pursuit, pickup and bus sequences.</summary>
internal static class Act2Sequences
{
    internal static IReadOnlyList<SequenceDefinition> Create() =>
    [
        .. Act2AlarmSequences.Create(),
        .. Act2PolicemanChaseSequences.Create(),
        PickupSequence(),
        .. Act2BusSequence.Create()
    ];

    private static SequenceDefinition PickupSequence() =>
        new(
            Sequences.PharmacyPillsTake,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new GiveItem(Items.SleepingPills),
                    new SetFlag(Flags.PharmacyPillsTaken),
                    new HideHotspot(Hotspots.PharmacyInteriorPills)
                ])
            ]);
}
