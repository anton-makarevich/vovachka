using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Presentation;

internal static class LatestSaveLoader
{
    internal static IReadOnlyList<SaveSlotInfo> OrderByRecency(IReadOnlyList<SaveSlotInfo> slots)
    {
        ArgumentNullException.ThrowIfNull(slots);
        var ordered = new List<SaveSlotInfo>(slots);
        ordered.Sort(CompareRecency);
        return ordered;
    }

    private static int CompareRecency(SaveSlotInfo left, SaveSlotInfo right)
    {
        var recency = right.WrittenAtUtc.CompareTo(left.WrittenAtUtc);
        if (recency != 0)
        {
            return recency;
        }

        return string.CompareOrdinal(left.SlotId, right.SlotId);
    }
}
