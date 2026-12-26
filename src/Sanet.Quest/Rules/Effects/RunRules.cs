using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Runs a list of rules in order.</summary>
public sealed record RunRules(IReadOnlyList<RuleId> Rules) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        foreach (var rule in Rules)
        {
            context.Session.Flow.RunRule(rule, context);
        }
    }
}
