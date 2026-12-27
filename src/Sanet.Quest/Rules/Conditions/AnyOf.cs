namespace Sanet.Quest.Rules.Conditions;

/// <summary>Succeeds when any child condition succeeds.</summary>
public sealed record AnyOf(IReadOnlyList<IQuestCondition> Conditions) : IQuestCondition
{
    /// <inheritdoc />
    public bool Evaluate(QuestConditionContext context)
    {
        foreach (var condition in Conditions)
        {
            if (condition.Evaluate(context))
            {
                return true;
            }
        }

        return false;
    }
}
