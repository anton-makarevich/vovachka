using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Conditions;

/// <summary>Succeeds when the inventory holds enough of an item.</summary>
public sealed record HasItem(ItemId Item, int MinCount = 1) : IQuestCondition
{
    /// <inheritdoc />
    public bool Evaluate(QuestConditionContext context) => context.State.Inventory.Count(Item) >= MinCount;
}
