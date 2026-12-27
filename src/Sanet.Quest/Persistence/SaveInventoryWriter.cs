using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Maps inventory state into snapshot entries.</summary>
internal static class SaveInventoryWriter
{
    internal static List<SaveInventoryItem> ToSave(QuestState state) =>
    [
        .. state.Inventory.Items
            .OrderBy(entry => entry.Key.Value, StringComparer.Ordinal)
            .Select(entry => new SaveInventoryItem(entry.Key, entry.Value))
    ];
}
