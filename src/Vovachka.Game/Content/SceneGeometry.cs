using Sanet.Quest;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Shared scene-space geometry helpers for content builders.</summary>
internal static class SceneGeometry
{
    /// <summary>Shared Act I and street-start scene extent in original background pixels.</summary>
    internal static readonly SceneExtent DefaultExtent = new(550, 400);

    /// <summary>Full-extent walk polygon shared by the homogeneous Act I and street scenes.</summary>
    internal static ScenePolygon FullBounds => Rect(0, 0, DefaultExtent.Width, DefaultExtent.Height);

    internal static HotspotDefinition NewHotspot(
        HotspotId id,
        SceneId scene,
        double x,
        double y,
        double width,
        double height,
        double approachX,
        double approachY) =>
        new(
            id,
            scene,
            Rect(x, y, width, height),
            new ScenePoint(approachX, approachY),
            20);

    internal static ScenePolygon Rect(double x, double y, double width, double height) =>
        new(
        [
            new ScenePoint(x, y),
            new ScenePoint(x + width, y),
            new ScenePoint(x + width, y + height),
            new ScenePoint(x, y + height)
        ]);
}
