using Sanet.Quest;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Presentation;

internal static class LatestSaveLoader
{
    internal static async Task<TextKey?> LoadAsync(VovachkaQuest quest)
    {
        ArgumentNullException.ThrowIfNull(quest);
        try
        {
            var slots = await quest.ListSavesAsync();
            var latest = FindLatestSlot(slots);
            if (latest is null)
            {
                return PresentationTexts.ContinueNoSave;
            }

            var loaded = await quest.LoadAsync(latest.SlotId);
            return loaded ? null : PresentationTexts.LoadFailed;
        }
        catch (Exception)
        {
            return PresentationTexts.LoadFailed;
        }
    }

    private static SaveSlotInfo? FindLatestSlot(IReadOnlyList<SaveSlotInfo> slots)
    {
        SaveSlotInfo? latest = null;
        foreach (var slot in slots)
        {
            if (latest is null ||
                slot.SavedAtUtc > latest.SavedAtUtc ||
                (slot.SavedAtUtc == latest.SavedAtUtc &&
                 string.CompareOrdinal(slot.SlotId, latest.SlotId) < 0))
            {
                latest = slot;
            }
        }

        return latest;
    }
}
