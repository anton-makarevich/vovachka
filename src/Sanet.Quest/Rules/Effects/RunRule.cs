using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Runs another rule's conditions and effects.</summary>
public sealed record RunRule(RuleId Rule) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.Session.Flow.RunRule(Rule, context);
}
