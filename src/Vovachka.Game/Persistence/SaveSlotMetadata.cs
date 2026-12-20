using Sanet.Quest;

namespace Sanet.Vovachka.Game.Persistence;

/// <summary>Raw metadata derived from a save snapshot without resolving localized text.</summary>
public sealed record SaveSlotMetadata(
    string SlotId,
    DateTimeOffset SavedAtUtc,
    string WorldId,
    int WorldVersion,
    ChapterId Chapter,
    SceneId Scene,
    EndingId? Ending = null)
{
    /// <summary>Creates slot metadata from an engine snapshot.</summary>
    public static SaveSlotMetadata FromSaveGame(string slotId, SaveGame save)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        ArgumentNullException.ThrowIfNull(save);
        return new SaveSlotMetadata(
            slotId,
            save.SavedAtUtc,
            save.WorldId,
            save.WorldVersion,
            save.Chapter,
            save.Scene,
            save.Ending);
    }
}
