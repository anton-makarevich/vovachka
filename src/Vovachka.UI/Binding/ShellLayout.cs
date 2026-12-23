namespace Sanet.Vovachka.UI.Binding;

/// <summary>
/// Letterboxed widescreen shell layout: the design shell, scene viewport, side rail,
/// fitted scene content, scales, and pointer mapping in surface coordinates.
/// </summary>
public sealed record ShellLayout(
    LayoutRect Shell,
    LayoutRect SceneViewport,
    LayoutRect SideRail,
    LayoutRect SceneContent,
    double ShellScale,
    double SceneScale,
    double SceneSurfaceScale,
    ShellPointerMapping PointerMapping);
