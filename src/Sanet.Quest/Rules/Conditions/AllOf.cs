namespace Sanet.Quest.Rules.Conditions;

/// <summary>Succeeds when all child conditions succeed.</summary>
public sealed record AllOf(IReadOnlyList<IQuestCondition> Conditions) : IQuestCondition
{
    /// <inheritdoc />
    public bool Evaluate(QuestConditionContext context)
    {
        foreach (var condition in Conditions)
        {
            if (!condition.Evaluate(context))
            {
                return false;
            }
        }

        return true;
    }
}
