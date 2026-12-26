using Sanet.Quest.Persistence;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Presentation.Tests.Fixtures;

internal sealed class InMemorySaveStore
{
    private readonly Dictionary<string, StoredSave> _saves = new(StringComparer.Ordinal);

    internal InMemorySaveStore()
    {
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(call => ListAsync(call.Arg<CancellationToken>()));
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => LoadAsync(call.ArgAt<string>(0), call.ArgAt<CancellationToken>(1)));
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(call => SaveAsync(
                call.ArgAt<SaveSlotMetadata>(0),
                call.ArgAt<SaveGame>(1),
                call.ArgAt<CancellationToken>(2)));
        store.SaveNewAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(call => SaveNewAsync(
                call.ArgAt<SaveSlotMetadata>(0),
                call.ArgAt<SaveGame>(1),
                call.ArgAt<CancellationToken>(2)));
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => DeleteAsync(
                call.ArgAt<string>(0),
                call.ArgAt<string>(1),
                call.ArgAt<CancellationToken>(2)));
        Store = store;
    }

    internal ISaveStore Store { get; }

    internal IReadOnlyDictionary<string, SaveGame> Saves =>
        _saves.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.Snapshot,
            StringComparer.Ordinal);

    internal SaveSlotMetadata? GetMetadata(string slotId) =>
        _saves.TryGetValue(slotId, out var entry) ? entry.Metadata : null;

    private Task<IReadOnlyList<SaveSlotMetadata>> ListAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var metadata = new List<SaveSlotMetadata>(_saves.Count);
        foreach (var entry in _saves.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            metadata.Add(entry.Value.Metadata);
        }

        return Task.FromResult<IReadOnlyList<SaveSlotMetadata>>(metadata);
    }

    private Task<SaveGame?> LoadAsync(string slotId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        var snapshot = _saves.TryGetValue(slotId, out var entry) ? entry.Snapshot : null;
        return Task.FromResult(snapshot);
    }

    private Task SaveAsync(
        SaveSlotMetadata metadata,
        SaveGame snapshot,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentException.ThrowIfNullOrWhiteSpace(metadata.SlotId);
        _saves[metadata.SlotId] = new StoredSave(metadata, snapshot);
        return Task.CompletedTask;
    }

    private Task<bool> SaveNewAsync(
        SaveSlotMetadata metadata,
        SaveGame snapshot,
        CancellationToken cancellationToken)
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

    private Task<bool> DeleteAsync(
        string slotId,
        string expectedSaveId,
        CancellationToken cancellationToken)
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
