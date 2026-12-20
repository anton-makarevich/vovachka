using Sanet.Quest;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.UI.Tests.Fixtures;

internal sealed class InMemorySaveStore : ISaveStore
{
    private readonly Dictionary<string, (SaveSlotMetadata Metadata, SaveGame Snapshot)> _saves =
        new(StringComparer.Ordinal);

    public Task<IReadOnlyList<SaveSlotMetadata>> ListAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var metadata = _saves
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => pair.Value.Metadata)
            .ToList();
        return Task.FromResult<IReadOnlyList<SaveSlotMetadata>>(metadata);
    }

    public Task<SaveGame?> LoadAsync(string slotId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        return Task.FromResult(_saves.TryGetValue(slotId, out var stored) ? stored.Snapshot : null);
    }

    public Task SaveAsync(
        SaveSlotMetadata metadata,
        SaveGame snapshot,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(snapshot);
        _saves[metadata.SlotId] = (metadata, snapshot);
        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(
        string slotId,
        string expectedSaveId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        if (!_saves.TryGetValue(slotId, out var stored) ||
            !string.Equals(stored.Metadata.SaveId, expectedSaveId, StringComparison.Ordinal))
        {
            return Task.FromResult(false);
        }

        _saves.Remove(slotId);
        return Task.FromResult(true);
    }
}
