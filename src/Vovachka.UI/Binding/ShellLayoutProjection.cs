using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>
/// Computes the letterboxed 1280x800 widescreen shell, the left 1100x800 scene viewport,
/// the right 180x800 toolbox rail, the fitted scene rectangle, and pointer mapping.
/// </summary>
public static class ShellLayoutProjection
{
    /// <summary>
    /// Lays out the design shell in a surface of the given pixel size while preserving
    /// the shell and scene aspect ratios.
    /// </summary>
    public static ShellLayout Calculate(
        double surfaceWidth,
        double surfaceHeight,
        double sceneWidth,
        double sceneHeight)
    {
        if (surfaceWidth <= 0 || surfaceHeight <= 0)
        {
            var fallbackShell = new LayoutRect(
                0,
                0,
                Math.Max(0, surfaceWidth),
                Math.Max(0, surfaceHeight));
            var empty = new LayoutRect(0, 0, 0, 0);
            return new ShellLayout(
                fallbackShell,
                empty,
                empty,
                empty,
                1,
                1,
                1,
                new ShellPointerMapping(0, 0, 1, 1));
        }

        var shellScale = Math.Min(
            surfaceWidth / UiStyles.DesignWidth,
            surfaceHeight / UiStyles.DesignHeight);
        var shellWidth = UiStyles.DesignWidth * shellScale;
        var shellHeight = UiStyles.DesignHeight * shellScale;
        var shellX = (surfaceWidth - shellWidth) / 2;
        var shellY = (surfaceHeight - shellHeight) / 2;
        var shell = new LayoutRect(shellX, shellY, shellWidth, shellHeight);
        var sceneViewport = new LayoutRect(
            shellX,
            shellY,
            UiStyles.SceneViewportWidth * shellScale,
            UiStyles.SceneViewportHeight * shellScale);
        var sideRail = new LayoutRect(
            shellX + (UiStyles.SceneViewportWidth * shellScale),
            shellY,
            UiStyles.SideRailWidth * shellScale,
            UiStyles.DesignHeight * shellScale);
        var fit = SceneViewportProjection.Fit(
            UiStyles.SceneViewportWidth,
            UiStyles.SceneViewportHeight,
            sceneWidth,
            sceneHeight);
        var sceneContent = new LayoutRect(
            shellX + (fit.X * shellScale),
            shellY + (fit.Y * shellScale),
            fit.Width * shellScale,
            fit.Height * shellScale);
        var sceneSurfaceScale = fit.Scale * shellScale;
        var pointerMapping = new ShellPointerMapping(
            sceneContent.X,
            sceneContent.Y,
            sceneSurfaceScale,
            sceneSurfaceScale);
        return new ShellLayout(
            shell,
            sceneViewport,
            sideRail,
            sceneContent,
            shellScale,
            fit.Scale,
            sceneSurfaceScale,
            pointerMapping);
    }
}
