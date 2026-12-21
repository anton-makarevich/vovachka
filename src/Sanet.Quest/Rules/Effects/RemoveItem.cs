namespace Sanet.Quest;

/// <summary>Removes items from the inventory.</summary>
public sealed record RemoveItem(ItemId Item, int Count = 1) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.Inventory.Remove(Item, Count);
}
