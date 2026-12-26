using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Removes items from the inventory.</summary>
public sealed record RemoveItem(ItemId Item, int Count = 1) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.Inventory.Remove(Item, Count);
}
