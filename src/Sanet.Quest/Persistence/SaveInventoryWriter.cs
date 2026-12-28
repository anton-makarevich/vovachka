using Sanet.Quest.Core;
using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Maps inventory state into snapshot entries.</summary>
internal static class SaveInventoryWriter
{
    internal static List<SaveInventoryItem> ToSave(QuestState state) =>
    [
        .. state.Inventory.Items
            .OrderBy(entry => entry.Key.Value, StringComparer.Ordinal)
            .Select(entry => ToSave(entry.Key, entry.Value, state.Inventory.GetVariables(entry.Key)))
    ];

    internal static SaveInventoryItem ToSave(
        ItemId id,
        int count,
        IReadOnlyDictionary<VariableId, int>? variables) =>
        new(id, count)
        {
            Variables = variables is null or { Count: 0 }
                ? null
                : variables
                    .OrderBy(entry => entry.Key.Value, StringComparer.Ordinal)
                    .ToDictionary(entry => entry.Key, entry => entry.Value)
        };
}
