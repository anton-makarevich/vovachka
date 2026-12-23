using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Lays out the recovered hero frame in scene and viewport units.</summary>
public static class HeroSpriteLayout
{
    /// <summary>Recovered hero frame width in scene-space pixels.</summary>
    public const double FrameWidth = 43;

    /// <summary>Recovered hero frame height in scene-space pixels.</summary>
    public const double FrameHeight = 85;

    /// <summary>Foot anchor ratio along the hero frame height (legacy 0.9).</summary>
    public const double FootAnchorRatio = 0.9;

    /// <summary>Maps a scene-space foot anchor to the top-left of the rendered hero frame.</summary>
    public static SceneCoordinate MapTopLeft(
        SceneCoordinate anchor,
        double sceneWidth,
        double sceneHeight,
        double viewportWidth,
        double viewportHeight)
    {
        if (sceneWidth <= 0 || sceneHeight <= 0 || viewportWidth <= 0 || viewportHeight <= 0)
        {
            return anchor;
        }

        var scaleX = viewportWidth / sceneWidth;
        var scaleY = viewportHeight / sceneHeight;
        var renderedWidth = FrameWidth * scaleX;
        var renderedHeight = FrameHeight * scaleY;
        return new SceneCoordinate(
            (anchor.X * scaleX) - (renderedWidth / 2d),
            (anchor.Y * scaleY) - (renderedHeight * FootAnchorRatio));
    }
}
