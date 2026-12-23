namespace Sanet.Vovachka.UI.Binding;

/// <summary>Computes an aspect-preserving scene rectangle inside a UI viewport.</summary>
public static class SceneViewportProjection
{
    /// <summary>Fits scene-space content into a viewport while preserving aspect ratio.</summary>
    public static SceneViewportLayout Fit(
        double viewportWidth,
        double viewportHeight,
        double sceneWidth,
        double sceneHeight)
    {
        if (viewportWidth <= 0 || viewportHeight <= 0 || sceneWidth <= 0 || sceneHeight <= 0)
        {
            return new SceneViewportLayout(0, 0, Math.Max(0, viewportWidth), Math.Max(0, viewportHeight), 1);
        }

        var scale = Math.Min(viewportWidth / sceneWidth, viewportHeight / sceneHeight);
        var width = sceneWidth * scale;
        var height = sceneHeight * scale;
        return new SceneViewportLayout(
            (viewportWidth - width) / 2,
            (viewportHeight - height) / 2,
            width,
            height,
            scale);
    }
}
