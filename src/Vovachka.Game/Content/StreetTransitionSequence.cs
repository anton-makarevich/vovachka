using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the street transition and entry-gate sequence.</summary>
internal static class StreetTransitionSequence
{
    internal static SequenceDefinition Create() =>
        new(
            Sequences.StreetTransition,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new Conditional(
                        new FlagClear(Flags.ToiletDone),
                        [
                            new ShowMessage(Texts.StreetToiletAccident),
                            new PlayMusic(AudioCues.MusicFailure),
                            new EndGame(Endings.ToiletAccident)
                        ],
                        [
                            new Conditional(
                                new NotCondition(new HasItem(Items.Key)),
                                [new ShowMessage(Texts.StreetForgotKey)])
                        ])
                ])
            ]);
}
