using Sanet.Quest;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Presentation.Tests.Fixtures;

internal sealed class DeferredSaveStore : ISaveStore
{
    private readonly TaskCompletionSource _saveStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _saveCompletion = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly InMemorySaveStore _inner = new();

    internal Task SaveStarted => _saveStarted.Task;

    public Task<IReadOnlyList<SaveSlotMetadata>> ListAsync(CancellationToken cancellationToken = default) =>
        _inner.ListAsync(cancellationToken);

    public Task<SaveGame?> LoadAsync(string slotId, CancellationToken cancellationToken = default) =>
        _inner.LoadAsync(slotId, cancellationToken);

    public async Task SaveAsync(string slotId, SaveGame save, CancellationToken cancellationToken = default)
    {
        _saveStarted.TrySetResult();
        using var registration = cancellationToken.Register(() => _saveCompletion.TrySetCanceled(cancellationToken));
        await _saveCompletion.Task;
        await _inner.SaveAsync(slotId, save, cancellationToken);
    }

    public Task<bool> DeleteAsync(string slotId, CancellationToken cancellationToken = default) =>
        _inner.DeleteAsync(slotId, cancellationToken);
}
