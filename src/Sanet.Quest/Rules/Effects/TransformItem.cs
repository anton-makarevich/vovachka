using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Transforms one item variant into another.</summary>
public sealed record TransformItem(
    ItemId From,
    ItemId To,
    int FromCount = 1,
    int ToCount = 1) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        if (!context.State.Inventory.Remove(From, FromCount))
        {
            return;
        }

        context.State.Inventory.Add(To, ToCount);
    }
}
