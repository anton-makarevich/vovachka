using Sanet.Quest.Core;
using Sanet.Quest.Persistence;

namespace Sanet.Vovachka.Game.Persistence;

/// <summary>
/// Raw metadata for one save slot, combining engine snapshot fields with the
/// game-layer write recency and save identity used for Continue ordering and
/// conditional deletion.
/// </summary>
/// <param name="SlotId">Stable slot identifier chosen by the caller.</param>
/// <param name="SavedAtUtc">Snapshot timestamp from the deterministic session clock; restored on load.</param>
/// <param name="WorldId">World identifier stored in the snapshot.</param>
/// <param name="WorldVersion">World content version stored in the snapshot.</param>
/// <param name="Chapter">Chapter stored in the snapshot.</param>
/// <param name="Scene">Scene stored in the snapshot.</param>
/// <param name="WrittenAtUtc">Wall-clock time stamped by the game facade when this slot revision was written.</param>
/// <param name="SaveId">Unique identity token for this write of the slot, used for conditional deletion.</param>
/// <param name="Ending">Reached ending stored in the snapshot, if any.</param>
public sealed record SaveSlotMetadata(
    string SlotId,
    DateTimeOffset SavedAtUtc,
    string WorldId,
    int WorldVersion,
    ChapterId Chapter,
    SceneId Scene,
    DateTimeOffset WrittenAtUtc,
    string SaveId,
    EndingId? Ending = null)
{
    /// <summary>Creates slot metadata from an engine snapshot and its write-side stamp.</summary>
    public static SaveSlotMetadata FromSaveGame(
        string slotId,
        SaveGame save,
        DateTimeOffset writtenAtUtc,
        string saveId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        ArgumentNullException.ThrowIfNull(save);
        ArgumentException.ThrowIfNullOrWhiteSpace(saveId);
        return new SaveSlotMetadata(
            slotId,
            save.SavedAtUtc,
            save.WorldId,
            save.WorldVersion,
            save.Chapter,
            save.Scene,
            writtenAtUtc,
            saveId,
            save.Ending);
    }
}
