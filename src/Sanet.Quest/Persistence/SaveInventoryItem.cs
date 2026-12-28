using Sanet.Quest.Core;

namespace Sanet.Quest.Persistence;

/// <summary>Snapshot representation of one inventory entry and its item-scoped variables.</summary>
public sealed record SaveInventoryItem(ItemId Id, int Count)
{
    /// <summary>Item-scoped variables attached to the owned item, when any.</summary>
    public IReadOnlyDictionary<VariableId, int>? Variables { get; init; }
}
