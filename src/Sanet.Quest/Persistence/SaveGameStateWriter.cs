using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Writes flags, variables, inventory, journal and visited sets into a snapshot.</summary>
internal static class SaveGameStateWriter
{
    internal static SaveGame Apply(SaveGame save, QuestState state) => save with
    {
        Flags = state.Flags.OrderBy(flag => flag.Value, StringComparer.Ordinal).ToList(),
        Variables = state.Variables.ToDictionary(entry => entry.Key, entry => entry.Value),
        Inventory = SaveInventoryWriter.ToSave(state),
        QuickItemId = state.QuickItemId,
        Journal = [.. state.Journal.Entries],
        VisitedScenes = state.VisitedScenes.OrderBy(scene => scene.Value, StringComparer.Ordinal).ToList(),
        VisitedHotspots = state.VisitedHotspots.OrderBy(hotspot => hotspot.Value, StringComparer.Ordinal).ToList()
    };
}
