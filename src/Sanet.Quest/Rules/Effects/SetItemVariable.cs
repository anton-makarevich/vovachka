using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Sets an item-scoped variable value on an owned inventory item.</summary>
public sealed record SetItemVariable(ItemId Item, VariableId Variable, int Value) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.Inventory.SetVariable(Item, Variable, Value);
}
