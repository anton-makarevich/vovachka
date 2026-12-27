using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Sets an exact item count; zero removes the item.</summary>
public sealed record SetItemCount(ItemId Item, int Count) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.Inventory.SetCount(Item, Count);
}
