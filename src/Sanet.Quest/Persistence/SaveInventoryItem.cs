namespace Sanet.Quest;

/// <summary>Snapshot representation of one inventory entry.</summary>
public sealed record SaveInventoryItem(ItemId Id, int Count);
