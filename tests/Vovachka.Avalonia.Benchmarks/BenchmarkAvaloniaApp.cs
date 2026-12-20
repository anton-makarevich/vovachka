using Avalonia;
using Avalonia.Headless;

[assembly: AvaloniaTestApplication(typeof(Sanet.Vovachka.Avalonia.Benchmarks.BenchmarkAvaloniaApp))]

namespace Sanet.Vovachka.Avalonia.Benchmarks;

/// <summary>
/// Boots a minimal headless Avalonia application on a real Skia surface. When the shared
/// <c>Vovachka.Avalonia</c> app and desktop service graph land, configure that real app here
/// so the benchmarks exercise the same templates and services as the desktop head.
/// </summary>
public static class BenchmarkAvaloniaApp
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<BenchmarkAvaloniaApplication>()
            .WithInterFont()
            .UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}
