namespace Sanet.Vovachka.Presentation;

/// <summary>Logical scene-space geometry of the recovered hero frame.</summary>
public static class HeroFrameGeometry
{
    /// <summary>Logical hero frame width in scene-space units.</summary>
    public const double FrameWidth = 86;

    /// <summary>Logical hero frame height in scene-space units.</summary>
    public const double FrameHeight = 170;

    /// <summary>Foot anchor ratio along the hero frame height (legacy 0.9).</summary>
    public const double FootAnchorRatio = 0.9;

    /// <summary>Maps a scene-space foot anchor to the top-left of the hero frame.</summary>
    public static SceneCoordinate MapTopLeft(SceneCoordinate anchor) =>
        new(
            anchor.X - (FrameWidth / 2d),
            anchor.Y - (FrameHeight * FootAnchorRatio));

    /// <summary>Returns whether a scene-space point lies inside the hero frame at the anchor.</summary>
    public static bool Contains(SceneCoordinate anchor, SceneCoordinate point)
    {
        var topLeft = MapTopLeft(anchor);
        return point.X >= topLeft.X &&
               point.X <= topLeft.X + FrameWidth &&
               point.Y >= topLeft.Y &&
               point.Y <= topLeft.Y + FrameHeight;
    }
}
