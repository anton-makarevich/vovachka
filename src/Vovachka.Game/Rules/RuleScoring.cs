using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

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

            var effects = new List<IQuestEffect>(1 + (rule.Effects?.Count ?? 0))
            {
                OneTimeScore(rule.Id.Value, amount)
            };
            if (rule.Effects is not null)
            {
                effects.AddRange(rule.Effects);
            }

            scored.Add(rule with { Effects = effects });
        }

        return scored;
    }

    internal static void AddDialogueScore(ICollection<IQuestEffect> effects, string dialogueId)
    {
        ArgumentNullException.ThrowIfNull(effects);
        if (!ScoreValues.DialogueScores.TryGetValue(dialogueId, out var amount))
        {
            return;
        }

        effects.Add(OneTimeScore($"dialogue.{dialogueId}", amount));
    }

    internal static Conditional DogStickKillScore() =>
        OneTimeScore(RuleIds.DogStickKill.Value, ScoreValues.DogStickKill);

    internal static Conditional OneTimeScore(string scoreKey, int amount)
    {
        var scoredFlag = new FlagId($"flag.score.{scoreKey}");
        return new Conditional(
            new FlagClear(scoredFlag),
            [new SetFlag(scoredFlag), new AddScore(amount)]);
    }
}
