using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using BenchmarkDotNet.Attributes;

namespace Sanet.Vovachka.Avalonia.Benchmarks;

/// <summary>
/// Smoke benchmark for the Avalonia desktop head: renders a deterministic control tree into an
/// offscreen bitmap through the headless Skia surface. The default suite and <c>--render</c> run it.
/// </summary>
[MemoryDiagnoser]
// BenchmarkDotNet does not recognise .NET 11 as a hosted runtime yet. In-process keeps the
// benchmarks runnable on the repository's SDK without a generated host project.
[InProcess]
[WarmupCount(3)]
[IterationCount(10)]
[MarkdownExporter]
public class AvaloniaHeadlessRenderBenchmarks
{
    [Params(128, 512)]
    public int ViewportSize { get; set; }

    private HeadlessUnitTestSession _session = null!;
    private Window _window = null!;
    private RenderTargetBitmap _bitmap = null!;

    [GlobalSetup]
    public void Setup()
    {
        _session = HeadlessUnitTestSession.StartNew(
            typeof(BenchmarkAvaloniaApp), AvaloniaTestIsolationLevel.PerAssembly);

        _session.Dispatch(
            () =>
            {
                var scene = new BenchmarkSceneControl(ViewportSize, ViewportSize);
                _window = new Window
                {
                    Width = ViewportSize,
                    Height = ViewportSize,
                    CanResize = false,
                    WindowDecorations = WindowDecorations.None,
                    Content = scene
                };
                _window.Show();
                Dispatcher.UIThread.RunJobs();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                Dispatcher.UIThread.RunJobs();
                _bitmap = new RenderTargetBitmap(new PixelSize(ViewportSize, ViewportSize));
                return true;
            },
            CancellationToken.None).GetAwaiter().GetResult();
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _session.Dispatch(
            () =>
            {
                _bitmap.Dispose();
                _window.Close();
                Dispatcher.UIThread.RunJobs();
                return true;
            },
            CancellationToken.None).GetAwaiter().GetResult();
        _session.Dispose();
    }

    [Benchmark]
    public void Render_Window() =>
        _session.Dispatch(
            () =>
            {
                _bitmap.Render(_window);
                return true;
            },
            CancellationToken.None).GetAwaiter().GetResult();
}
