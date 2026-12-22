using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Presentation;

internal static class LatestSaveLoader
{
    internal static SaveSlotInfo? FindLatestSlot(IReadOnlyList<SaveSlotInfo> slots)
    {
        ArgumentNullException.ThrowIfNull(slots);
        SaveSlotInfo? latest = null;
        foreach (var slot in slots)
        {
            if (latest is null || IsNewer(slot, latest))
            {
                latest = slot;
            }
        }

        return latest;
    }

    private static bool IsNewer(SaveSlotInfo candidate, SaveSlotInfo current)
    {
        var recency = candidate.WrittenAtUtc.CompareTo(current.WrittenAtUtc);
        if (recency != 0)
        {
            return recency > 0;
        }

        return string.CompareOrdinal(candidate.SlotId, current.SlotId) < 0;
    }
}
