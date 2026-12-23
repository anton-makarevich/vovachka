namespace Sanet.Vovachka.Presentation.Tests.Fixtures;

internal sealed class QueueingSynchronizationContext : SynchronizationContext
{
    private readonly Queue<(SendOrPostCallback Callback, object? State)> _queue = new();
    private readonly ManualResetEventSlim _posted = new(false);

    public override void Post(SendOrPostCallback d, object? state)
    {
        lock (_queue)
        {
            _queue.Enqueue((d, state));
            _posted.Set();
        }
    }

    internal void WaitForPost() =>
        _posted.Wait(TimeSpan.FromSeconds(5)).ShouldBeTrue();

    internal void RunAll()
    {
        while (true)
        {
            (SendOrPostCallback Callback, object? State) item;
            lock (_queue)
            {
                if (_queue.Count == 0)
                {
                    return;
                }

                item = _queue.Dequeue();
            }

            item.Callback(item.State);
        }
    }
}
