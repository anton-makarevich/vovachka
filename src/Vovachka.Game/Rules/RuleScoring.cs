using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Applies one-time per-action scoring to selected interaction rules.</summary>
internal static class RuleScoring
{
    internal static IReadOnlyList<QuestRule> ApplyActionScores(IReadOnlyList<QuestRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        var scored = new List<QuestRule>(rules.Count);
        foreach (var rule in rules)
        {
            if (!ScoreValues.ActionScores.TryGetValue(rule.Id, out var amount))
            {
                scored.Add(rule);
                continue;
            }

            var scoredFlag = new FlagId($"flag.score.{rule.Id.Value}");
            var effects = new List<IQuestEffect>(1 + (rule.Effects?.Count ?? 0))
            {
                new Conditional(
                    new FlagClear(scoredFlag),
                    [new SetFlag(scoredFlag), new AddScore(amount)])
            };
            if (rule.Effects is not null)
            {
                effects.AddRange(rule.Effects);
            }

            scored.Add(rule with { Effects = effects });
        }

        return scored;
    }
}
