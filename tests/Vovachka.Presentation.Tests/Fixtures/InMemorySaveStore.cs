using Sanet.Quest;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Presentation.Tests.Fixtures;

internal sealed class InMemorySaveStore : ISaveStore
{
    private readonly Dictionary<string, SaveGame> _saves = new(StringComparer.Ordinal);

    internal IReadOnlyDictionary<string, SaveGame> Saves => _saves;

    public Task<IReadOnlyList<SaveSlotMetadata>> ListAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var metadata = new List<SaveSlotMetadata>(_saves.Count);
        foreach (var entry in _saves.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            metadata.Add(SaveSlotMetadata.FromSaveGame(entry.Key, entry.Value));
        }

        return Task.FromResult<IReadOnlyList<SaveSlotMetadata>>(metadata);
    }

    public Task<SaveGame?> LoadAsync(string slotId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        _saves.TryGetValue(slotId, out var save);
        return Task.FromResult(save);
    }

    public Task SaveAsync(string slotId, SaveGame save, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        ArgumentNullException.ThrowIfNull(save);
        _saves[slotId] = save;
        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(string slotId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        return Task.FromResult(_saves.Remove(slotId));
    }
}
