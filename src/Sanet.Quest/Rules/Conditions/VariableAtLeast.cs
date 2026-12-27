using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Conditions;

/// <summary>Succeeds when a variable is at least a value.</summary>
public sealed record VariableAtLeast(VariableId Variable, int Value) : IQuestCondition
{
    /// <inheritdoc />
    public bool Evaluate(QuestConditionContext context) =>
        context.State.Variables.GetValueOrDefault(Variable) >= Value;
}
