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
        .. HitRules(Items.Hammer, RuleIds.SelfHammerHit1, RuleIds.SelfHammerHit2, RuleIds.SelfHammerHit3),
        .. HitRules(Items.StickNails, RuleIds.SelfStickHit1, RuleIds.SelfStickHit2, RuleIds.SelfStickHit3)
    ];

    private static IEnumerable<QuestRule> HitRules(
        ItemId tool,
        RuleId hit1,
        RuleId hit2,
        RuleId hit3)
    {
        yield return HitRule(hit1, tool, 0, 1, Texts.SelfHammerHit1, fatal: false);
        yield return HitRule(hit2, tool, 1, 2, Texts.SelfHammerHit2, fatal: false);
        yield return HitRule(hit3, tool, 2, 3, Texts.SelfHammerDeath, fatal: true);
    }

    private static QuestRule HitRule(
        RuleId id,
        ItemId tool,
        int expectedHits,
        int nextHits,
        TextKey message,
        bool fatal)
    {
        IQuestEffect hitCountEffect = fatal
            ? new SetVariable(Variables.HammerHits, nextHits)
            : new AddVariable(Variables.HammerHits, 1);
        List<IQuestEffect> effects = [hitCountEffect, new PlaySound(AudioCues.HammerHit)];
        if (fatal)
        {
            effects.Add(new PlayMusic(AudioCues.MusicFailure));
            effects.Add(new EndGame(Endings.Suicide));
        }
        else
        {
            effects.Add(new ShowMessage(message));
        }

        return new QuestRule(
            id,
            RuleMatch.ForActor(Actors.Hero, tool: tool),
            Conditions: [new VariableEquals(Variables.HammerHits, expectedHits)],
            Effects: effects,
            Approach: InteractionApproach.Immediate);
    }
}
