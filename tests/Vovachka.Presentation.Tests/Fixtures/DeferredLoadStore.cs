using Sanet.Quest.Persistence;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Presentation.Tests.Fixtures;

internal sealed class DeferredLoadStore
{
    private readonly InMemorySaveStore _inner = new();
    private readonly Dictionary<string, LoadGate> _gates = new(StringComparer.Ordinal);

    internal DeferredLoadStore()
    {
        var store = Substitute.For<ISaveStore>();
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(call => _inner.Store.ListAsync(call.Arg<CancellationToken>()));
        store.SaveNewAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(call => _inner.Store.SaveNewAsync(
                call.ArgAt<SaveSlotMetadata>(0),
                call.ArgAt<SaveGame>(1),
                call.ArgAt<CancellationToken>(2)));
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(call => _inner.Store.SaveAsync(
                call.ArgAt<SaveSlotMetadata>(0),
                call.ArgAt<SaveGame>(1),
                call.ArgAt<CancellationToken>(2)));
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => _inner.Store.DeleteAsync(
                call.ArgAt<string>(0),
                call.ArgAt<string>(1),
                call.ArgAt<CancellationToken>(2)));
        store.LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => LoadAsync(
                call.ArgAt<string>(0),
                call.ArgAt<CancellationToken>(1)));
        Store = store;
    }

    internal ISaveStore Store { get; }

    internal IReadOnlyDictionary<string, SaveGame> Saves => _inner.Saves;

    internal Task LoadStarted(string slotId) => GetGate(slotId).Started.Task;

    internal void CompleteLoad(string slotId, SaveGame? snapshot) =>
        GetGate(slotId).Completion.TrySetResult(snapshot);

    private LoadGate GetGate(string slotId)
    {
        if (!_gates.TryGetValue(slotId, out var gate))
        {
            gate = new LoadGate();
            _gates[slotId] = gate;
        }

        return gate;
    }

    private async Task<SaveGame?> LoadAsync(string slotId, CancellationToken cancellationToken)
    {
        var gate = GetGate(slotId);
        gate.Started.TrySetResult();
        using var registration = cancellationToken.Register(() => gate.Completion.TrySetCanceled(cancellationToken));
        return await gate.Completion.Task.ConfigureAwait(false);
    }

    private sealed class LoadGate
    {
        internal TaskCompletionSource Started { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        internal TaskCompletionSource<SaveGame?> Completion { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
