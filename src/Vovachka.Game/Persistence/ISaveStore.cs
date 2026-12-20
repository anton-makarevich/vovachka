using Sanet.Quest;

namespace Sanet.Vovachka.Game.Persistence;

/// <summary>Host-implemented storage port for quest save snapshots.</summary>
public interface ISaveStore
{
    /// <summary>Lists metadata for all stored save slots.</summary>
    Task<IReadOnlyList<SaveSlotMetadata>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Loads a save snapshot for a slot, or null when the slot does not exist.</summary>
    Task<SaveGame?> LoadAsync(string slotId, CancellationToken cancellationToken = default);

    /// <summary>Stores or replaces a save snapshot for a slot.</summary>
    Task SaveAsync(string slotId, SaveGame save, CancellationToken cancellationToken = default);

    /// <summary>Deletes a save slot and returns whether it existed.</summary>
    Task<bool> DeleteAsync(string slotId, CancellationToken cancellationToken = default);
}
