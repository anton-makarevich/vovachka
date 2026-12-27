namespace Sanet.Quest.Rules.Conditions;

/// <summary>Inverts a condition.</summary>
public sealed record NotCondition(IQuestCondition Condition) : IQuestCondition
{
    /// <inheritdoc />
    public bool Evaluate(QuestConditionContext context) => !Condition.Evaluate(context);
}
