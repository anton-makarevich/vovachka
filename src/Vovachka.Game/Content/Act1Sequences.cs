using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Act I deterministic sequences.</summary>
internal static class Act1Sequences
{
    internal static IReadOnlyList<SequenceDefinition> Create() =>
    [
        new SequenceDefinition(
            Sequences.HallLetterTake,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new GiveItem(Items.Letter),
                    new HideHotspot(Hotspots.HallLetter),
                    new PlaySound(AudioCues.Item),
                    new ShowMessage(Texts.HallLetterTaken)
                ])
            ]),
        new SequenceDefinition(
            Sequences.BedroomPencilTake,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new GiveItem(Items.Pencil),
                    new HideHotspot(Hotspots.BedroomPencil),
                    new PlaySound(AudioCues.Item),
                    new ShowMessage(Texts.BedroomPencilTaken)
                ])
            ]),
        new SequenceDefinition(
            Sequences.BedroomHammerTake,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new GiveItem(Items.Hammer),
                    new HideHotspot(Hotspots.BedroomHammer),
                    new PlaySound(AudioCues.Item),
                    new ShowMessage(Texts.BedroomHammerTaken)
                ])
            ]),
        new SequenceDefinition(
            Sequences.LivingKeyTake,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new GiveItem(Items.Key),
                    new HideHotspot(Hotspots.LivingKey),
                    new PlaySound(AudioCues.Item),
                    new ShowMessage(Texts.LivingKeyTaken)
                ])
            ]),
        new SequenceDefinition(
            Sequences.LivingWalletTake,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new GiveItem(Items.Wallet),
                    new HideHotspot(Hotspots.LivingWallet),
                    new SetItemVariable(Items.Wallet, ItemVariables.WalletMoney, 150),
                    new PlaySound(AudioCues.Item),
                    new ShowMessage(Texts.LivingWalletTaken)
                ])
            ]),
        CorridorToiletSequence.Create(),
        new SequenceDefinition(
            Sequences.BedroomLamp,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep([new SetFlag(Flags.BedroomLampOn)]),
                new WaitStep(TimeSpan.FromMilliseconds(200)),
                new ShowMessageStep(Texts.BedroomLampOn)
            ]),
        StreetTransitionSequence.Create()
    ];
}
