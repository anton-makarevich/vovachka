using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds the ordered hero self-interaction rules.</summary>
internal static class SelfRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        new QuestRule(
            RuleIds.SelfLook,
            RuleMatch.ForActor(Actors.Hero, Verbs.Look),
            Effects: [new ShowMessage(Texts.SelfLook)],
            Approach: InteractionApproach.Immediate),
        new QuestRule(
            RuleIds.SelfUse,
            RuleMatch.ForActor(Actors.Hero, Verbs.Use),
            Effects: [new ShowMessage(Texts.SelfUse)],
            Approach: InteractionApproach.Immediate),
        new QuestRule(
            RuleIds.SelfKeyJoke,
            RuleMatch.ForActor(Actors.Hero, tool: Items.Key),
            Effects: [new ShowMessage(Texts.SelfKeyJoke)],
            Approach: InteractionApproach.Immediate),
        new QuestRule(
            RuleIds.SelfHammerHit1,
            RuleMatch.ForActor(Actors.Hero, tool: Items.Hammer),
            Conditions: [new VariableEquals(Variables.HammerHits, 0)],
            Effects:
            [
                new AddVariable(Variables.HammerHits, 1),
                new PlaySound(AudioCues.HammerHit),
                new ShowMessage(Texts.SelfHammerHit1)
            ],
            Approach: InteractionApproach.Immediate),
        new QuestRule(
            RuleIds.SelfHammerHit2,
            RuleMatch.ForActor(Actors.Hero, tool: Items.Hammer),
            Conditions: [new VariableEquals(Variables.HammerHits, 1)],
            Effects:
            [
                new AddVariable(Variables.HammerHits, 1),
                new PlaySound(AudioCues.HammerHit),
                new ShowMessage(Texts.SelfHammerHit2)
            ],
            Approach: InteractionApproach.Immediate),
        new QuestRule(
            RuleIds.SelfHammerHit3,
            RuleMatch.ForActor(Actors.Hero, tool: Items.Hammer),
            Conditions: [new VariableEquals(Variables.HammerHits, 2)],
            Effects:
            [
                new SetVariable(Variables.HammerHits, 3),
                new PlaySound(AudioCues.HammerHit),
                new ShowMessage(Texts.SelfHammerDeath),
                new PlayMusic(AudioCues.MusicFailure),
                new EndGame(Endings.Suicide)
            ],
            Approach: InteractionApproach.Immediate)
    ];
}
