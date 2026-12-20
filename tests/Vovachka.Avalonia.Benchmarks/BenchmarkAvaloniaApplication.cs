using Avalonia;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace Sanet.Vovachka.Avalonia.Benchmarks;

/// <summary>
/// Minimal application for the headless Avalonia benchmarks until the shared renderer owns a real
/// <c>App</c> and DI bootstrap.
/// </summary>
public sealed class BenchmarkAvaloniaApplication : Application
{
    public override void Initialize()
    {
        RequestedThemeVariant = ThemeVariant.Light;
        Styles.Add(new FluentTheme());
    }
}
