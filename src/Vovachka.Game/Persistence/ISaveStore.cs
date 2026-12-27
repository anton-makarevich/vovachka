using Sanet.Quest.Persistence;

namespace Sanet.Vovachka.Game.Persistence;

/// <summary>Host-implemented storage port for quest save snapshots.</summary>
public interface ISaveStore
{
    /// <summary>Lists metadata for all stored save slots.</summary>
    Task<IReadOnlyList<SaveSlotMetadata>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads a save snapshot for a slot, or null when the slot does not exist. Cancellation is
    /// side-effect free and may throw <see cref="OperationCanceledException"/>.
    /// </summary>
    Task<SaveGame?> LoadAsync(string slotId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores or replaces a save snapshot together with its slot metadata. If cancellation is
    /// requested before the write commits, the store must throw
    /// <see cref="OperationCanceledException"/> without changing the slot; once a write has
    /// committed, the store must complete normally rather than reporting cancellation.
    /// </summary>
    Task SaveAsync(
        SaveSlotMetadata metadata,
        SaveGame snapshot,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores a new save snapshot in a slot that does not already exist, without replacing an
    /// existing slot. Returns false when a slot with the same identifier already exists, including
    /// when that slot is unreadable or otherwise not present in <see cref="ListAsync"/>. If
    /// cancellation is requested before the write commits, the store must throw
    /// <see cref="OperationCanceledException"/> without creating or changing the slot; once a
    /// write has committed, the store must complete normally rather than reporting cancellation.
    /// </summary>
    Task<bool> SaveNewAsync(
        SaveSlotMetadata metadata,
        SaveGame snapshot,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a save slot only when its stored identity still matches
    /// <paramref name="expectedSaveId"/>; returns whether a matching slot was deleted. If
    /// cancellation is requested before deletion commits, the store must throw
    /// <see cref="OperationCanceledException"/> without deleting anything; once deletion has
    /// committed, the store must report true rather than reporting cancellation.
    /// </summary>
    Task<bool> DeleteAsync(
        string slotId,
        string expectedSaveId,
        CancellationToken cancellationToken = default);
}
