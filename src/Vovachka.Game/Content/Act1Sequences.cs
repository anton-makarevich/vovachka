using Sanet.Quest;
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
                    new AddVariable(Variables.Money, 150),
                    new PlaySound(AudioCues.Item),
                    new ShowMessage(Texts.LivingWalletTaken)
                ])
            ]),
        new SequenceDefinition(
            Sequences.CorridorToilet,
            SequenceScope.Scene,
            [
                new PlaySoundStep(AudioCues.Toilet),
                new ApplyEffectsStep([new SetFlag(Flags.ToiletDone)]),
                new ShowMessageStep(Texts.CorridorToiletDone)
            ]),
        new SequenceDefinition(
            Sequences.BedroomLamp,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep([new SetFlag(Flags.BedroomLampOn)]),
                new WaitStep(TimeSpan.FromMilliseconds(200)),
                new ShowMessageStep(Texts.BedroomLampOn)
            ]),
        new SequenceDefinition(
            Sequences.StreetTransition,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new Conditional(
                        new FlagClear(Flags.ToiletDone),
                        [
                            new ShowMessage(Texts.StreetToiletAccident),
                            new EndGame(Endings.ToiletAccident)
                        ],
                        [
                            new Conditional(
                                new NotCondition(new HasItem(Items.Key)),
                                [new ShowMessage(Texts.StreetForgotKey)])
                        ])
                ])
            ])
    ];
}
