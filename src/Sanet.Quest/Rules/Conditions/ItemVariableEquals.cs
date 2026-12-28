using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Conditions;

/// <summary>Succeeds when an item-scoped variable equals the expected value.</summary>
public sealed record ItemVariableEquals(ItemId Item, VariableId Variable, int Value) : IQuestCondition
{
    /// <inheritdoc />
    public bool Evaluate(QuestConditionContext context) =>
        context.State.Inventory.GetVariable(Item, Variable) == Value;
}
