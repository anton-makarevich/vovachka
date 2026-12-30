namespace Sanet.Vovachka.Presentation;

/// <summary>Scene-space geometry helpers for rendered actor frames.</summary>
public static class SceneActorGeometry
{
    /// <summary>Maps a scene-space foot anchor to the top-left of an actor frame.</summary>
    public static SceneCoordinate MapTopLeft(
        SceneCoordinate anchor,
        double frameWidth,
        double frameHeight,
        double footAnchorRatio) =>
        new(
            anchor.X - (frameWidth / 2d),
            anchor.Y - (frameHeight * footAnchorRatio));

    /// <summary>Returns whether a point lies inside the actor frame at the anchor.</summary>
    public static bool Contains(
        SceneCoordinate anchor,
        SceneCoordinate point,
        double frameWidth,
        double frameHeight,
        double footAnchorRatio)
    {
        var topLeft = MapTopLeft(anchor, frameWidth, frameHeight, footAnchorRatio);
        return point.X >= topLeft.X &&
               point.X <= topLeft.X + frameWidth &&
               point.Y >= topLeft.Y &&
               point.Y <= topLeft.Y + frameHeight;
    }
}
