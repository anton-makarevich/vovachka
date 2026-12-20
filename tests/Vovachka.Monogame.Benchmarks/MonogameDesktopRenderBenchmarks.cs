using BenchmarkDotNet.Attributes;

namespace Sanet.Vovachka.Monogame.Benchmarks;

/// <summary>
/// Smoke benchmark for the MonoGame desktop head: runs one update/draw/present tick of an
/// offscreen game with a deterministic sprite workload. The default suite and <c>--render</c> run it.
/// </summary>
[MemoryDiagnoser]
// BenchmarkDotNet does not recognise .NET 11 as a hosted runtime yet. In-process keeps the
// benchmarks runnable on the repository's SDK without a generated host project.
[InProcess]
[WarmupCount(3)]
[IterationCount(10)]
[MarkdownExporter]
public class MonogameDesktopRenderBenchmarks
{
    [Params(64, 256)]
    public int SpriteCount { get; set; }

    private BenchmarkGame _game = null!;

    [GlobalSetup]
    public void Setup() => MonoGameThread.Invoke(() =>
    {
        _game = new BenchmarkGame(SpriteCount);
        _game.RunOneFrame();
    });

    [GlobalCleanup]
    public void Cleanup() => MonoGameThread.Invoke(() => _game.Dispose());

    [Benchmark]
    public void RunFrame() => MonoGameThread.Invoke(() => _game.Tick());
}
