using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;

namespace Sanet.Vovachka.Monogame.Benchmarks;

/// <summary>
/// Runs all MonoGame and graphics-device work on one process-wide dedicated thread. MonoGame
/// captures its UI thread on first use and requires graphics calls on that thread, while
/// BenchmarkDotNet may execute setup and benchmark methods on different threads and benchmark
/// cases on different threads within the same process.
/// </summary>
internal sealed class MonoGameThread
{
    private static readonly MonoGameThread Instance = new();

    private readonly BlockingCollection<Action> _queue = new();
    private readonly Thread _thread;

    private MonoGameThread()
    {
        _thread = new Thread(Run)
        {
            IsBackground = true,
            Name = "MonoGame benchmark UI thread"
        };
        _thread.Start();
    }

    public static void Invoke(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        Instance.Enqueue(action);
    }

    private void Enqueue(Action action)
    {
        using var completed = new ManualResetEventSlim();
        ExceptionDispatchInfo? failure = null;

        _queue.Add(() =>
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                failure = ExceptionDispatchInfo.Capture(exception);
            }
            finally
            {
                completed.Set();
            }
        });

        completed.Wait();
        failure?.Throw();
    }

    private void Run()
    {
        foreach (var action in _queue.GetConsumingEnumerable())
        {
            action();
        }
    }
}
