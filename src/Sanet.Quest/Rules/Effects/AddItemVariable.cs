using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Adds a delta to an item-scoped variable on an owned inventory item.</summary>
public sealed record AddItemVariable(ItemId Item, VariableId Variable, int Delta) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.Inventory.AddVariable(Item, Variable, Delta);
}
