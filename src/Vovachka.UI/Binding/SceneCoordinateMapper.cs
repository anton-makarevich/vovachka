using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Maps viewport pointer coordinates into scene-space content coordinates.</summary>
public static class SceneCoordinateMapper
{
    /// <summary>Maps a point inside a viewport rectangle to clamped scene-space coordinates.</summary>
    public static SceneCoordinate MapToScene(
        double viewX,
        double viewY,
        double viewWidth,
        double viewHeight,
        double sceneWidth,
        double sceneHeight)
    {
        if (viewWidth <= 0 || viewHeight <= 0 || sceneWidth <= 0 || sceneHeight <= 0)
        {
            return new SceneCoordinate(0, 0);
        }

        var normalizedX = Math.Clamp(viewX / viewWidth, 0, 1);
        var normalizedY = Math.Clamp(viewY / viewHeight, 0, 1);
        return new SceneCoordinate(normalizedX * sceneWidth, normalizedY * sceneHeight);
    }
}
