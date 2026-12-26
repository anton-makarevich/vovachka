using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Gives an item; non-stackable items are idempotent.</summary>
public sealed record GiveItem(ItemId Item, int Count = 1) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        var stackable = context.Definition.FindItem(Item)?.Stackable ?? false;
        if (!stackable && context.State.Inventory.Contains(Item))
        {
            return;
        }

        context.State.Inventory.Add(Item, Count);
    }
}
