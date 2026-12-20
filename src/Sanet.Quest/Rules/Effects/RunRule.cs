namespace Sanet.Quest;

/// <summary>Runs another rule's conditions and effects.</summary>
public sealed record RunRule(RuleId Rule) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.Session.Flow.RunRule(Rule, context);
}
