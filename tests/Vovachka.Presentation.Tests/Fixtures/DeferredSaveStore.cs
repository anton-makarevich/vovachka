using Sanet.Quest.Persistence;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Presentation.Tests.Fixtures;

internal sealed class DeferredSaveStore
{
    private readonly InMemorySaveStore _inner = new();
    private readonly TaskCompletionSource _saveStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _saveCompletion = new(TaskCreationOptions.RunContinuationsAsynchronously);

    internal DeferredSaveStore()
    {
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(call => _inner.Store.ListAsync(call.Arg<CancellationToken>()));
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => _inner.Store.LoadAsync(call.ArgAt<string>(0), call.ArgAt<CancellationToken>(1)));
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => _inner.Store.DeleteAsync(
                call.ArgAt<string>(0),
                call.ArgAt<string>(1),
                call.ArgAt<CancellationToken>(2)));
        store.SaveNewAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(call => _inner.Store.SaveNewAsync(
                call.ArgAt<SaveSlotMetadata>(0),
                call.ArgAt<SaveGame>(1),
                call.ArgAt<CancellationToken>(2)));
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(call => SaveAsync(
                call.ArgAt<SaveSlotMetadata>(0),
                call.ArgAt<SaveGame>(1),
                call.ArgAt<CancellationToken>(2)));
        Store = store;
    }

    internal ISaveStore Store { get; }

    internal IReadOnlyDictionary<string, SaveGame> Saves => _inner.Saves;

    internal Task SaveStarted => _saveStarted.Task;

    internal void CompleteSave() => _saveCompletion.TrySetResult();

    private async Task SaveAsync(
        SaveSlotMetadata metadata,
        SaveGame snapshot,
        CancellationToken cancellationToken)
    {
        _saveStarted.TrySetResult();
        using var registration = cancellationToken.Register(() => _saveCompletion.TrySetCanceled(cancellationToken));
        await _saveCompletion.Task;
        await _inner.Store.SaveAsync(metadata, snapshot, cancellationToken);
    }
}
