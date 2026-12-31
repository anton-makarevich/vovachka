using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Rules;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act III grandfather yard winning sequence.</summary>
internal static class Act3EndingSequence
{
    internal static SequenceDefinition Create() =>
        new(
            Sequences.GrandfatherEnding,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep([new SetFlag(Flags.EndingWin)]),
                new ShowMessageStep(Texts.WinGrandfatherThanks, Texts.SpeakerGrandfather),
                new ApplyEffectsStep(
                [
                    new Conditional(
                        new HasItem(Items.Bread),
                        [
                            new ShowMessage(Texts.WinBreadLine, Texts.SpeakerGrandmother),
                            RuleScoring.OneTimeScore("grandfather.bread", ScoreValues.GrandfatherBread)
                        ])
                ]),
                new EndGameStep(Endings.Win)
            ]);
}
