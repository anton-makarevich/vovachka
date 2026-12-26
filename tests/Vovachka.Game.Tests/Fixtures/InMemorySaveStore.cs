using Sanet.Quest.Persistence;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Game.Tests.Fixtures;

internal sealed class InMemorySaveStore : ISaveStore
{
    private readonly Dictionary<string, StoredSave> _saves = new(StringComparer.Ordinal);

    internal IReadOnlyDictionary<string, SaveGame> Saves =>
        _saves.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.Snapshot,
            StringComparer.Ordinal);

    internal SaveSlotMetadata? GetMetadata(string slotId) =>
        _saves.TryGetValue(slotId, out var entry) ? entry.Metadata : null;

    public Task<IReadOnlyList<SaveSlotMetadata>> ListAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var metadata = new List<SaveSlotMetadata>(_saves.Count);
        foreach (var entry in _saves.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            metadata.Add(entry.Value.Metadata);
        }

        return Task.FromResult<IReadOnlyList<SaveSlotMetadata>>(metadata);
    }

    public Task<SaveGame?> LoadAsync(string slotId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        var snapshot = _saves.TryGetValue(slotId, out var entry) ? entry.Snapshot : null;
        return Task.FromResult(snapshot);
    }

    public Task SaveAsync(
        SaveSlotMetadata metadata,
        SaveGame snapshot,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentException.ThrowIfNullOrWhiteSpace(metadata.SlotId);
        _saves[metadata.SlotId] = new StoredSave(metadata, snapshot);
        return Task.CompletedTask;
    }

    public Task<bool> SaveNewAsync(
        SaveSlotMetadata metadata,
        SaveGame snapshot,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentException.ThrowIfNullOrWhiteSpace(metadata.SlotId);
        if (_saves.ContainsKey(metadata.SlotId))
        {
            return Task.FromResult(false);
        }

        _saves[metadata.SlotId] = new StoredSave(metadata, snapshot);
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(
        string slotId,
        string expectedSaveId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedSaveId);
        if (!_saves.TryGetValue(slotId, out var entry) ||
            !string.Equals(entry.Metadata.SaveId, expectedSaveId, StringComparison.Ordinal))
        {
            return Task.FromResult(false);
        }

        _saves.Remove(slotId);
        return Task.FromResult(true);
    }

    private sealed record StoredSave(SaveSlotMetadata Metadata, SaveGame Snapshot);
}
