using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds interactions with the Act II pursuing policeman.</summary>
internal static class PolicemanRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        new(
            Act2Rules.Id("policeman.look"),
            RuleMatch.ForActor(Actors.Policeman, Verbs.Look),
            Effects: [new ShowMessage(Texts.PolicemanLook)],
            Approach: InteractionApproach.Immediate),
        new(
            Act2Rules.Id("policeman.use"),
            RuleMatch.ForActor(Actors.Policeman, Verbs.Use),
            Effects: [new ShowMessage(Texts.PolicemanUse)],
            Approach: InteractionApproach.Immediate),
        new(
            Act2Rules.Id("policeman.moonshine"),
            RuleMatch.ForActor(Actors.Policeman, tool: Items.Moonshine),
            Conditions: [new FlagSet(Flags.AlarmActive)],
            Effects:
            [
                new StopAllSequences(),
                new ClearFlag(Flags.AlarmActive),
                new RemoveItem(Items.Moonshine),
                new ShowMessage(Texts.PolicemanMoonshine, Speaker: Texts.SpeakerPoliceman)
            ],
            Approach: InteractionApproach.Immediate)
    ];
}
