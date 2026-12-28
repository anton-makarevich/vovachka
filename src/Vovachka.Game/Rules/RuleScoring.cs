using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Applies gameplay scoring to interaction rules.</summary>
internal static class RuleScoring
{
    internal static IReadOnlyList<QuestRule> ApplyProgressScores(IReadOnlyList<QuestRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        var scored = new List<QuestRule>(rules.Count);
        foreach (var rule in rules)
        {
            scored.Add(HasProgressEffect(rule.Effects)
                ? rule with
                {
                    Effects = [new AddScore(ScoreValues.SuccessfulAction), .. rule.Effects ?? []]
                }
                : rule);
        }

        return scored;
    }

    private static bool HasProgressEffect(IReadOnlyList<IQuestEffect>? effects)
    {
        if (effects is null)
        {
            return false;
        }

        foreach (var effect in effects)
        {
            if (effect is null or
                ShowMessage or
                PlaySound or
                PlayMusic or
                StopMusic or
                PlayAnimation or
                ShakeScreen)
            {
                continue;
            }

            if (effect is Conditional conditional)
            {
                if (HasProgressEffect(conditional.ThenEffects) ||
                    HasProgressEffect(conditional.ElseEffects))
                {
                    return true;
                }

                continue;
            }

            return true;
        }

        return false;
    }
}
