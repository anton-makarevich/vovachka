using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Shared scene-space geometry helpers for content builders.</summary>
internal static class SceneGeometry
{
    /// <summary>Shared Act I and street-start scene extent in logical scene units.</summary>
    internal static readonly SceneExtent DefaultExtent = new(1100, 800);

    internal static HotspotDefinition NewHotspot(
        HotspotId id,
        SceneId scene,
        double x,
        double y,
        double width,
        double height,
        double approachX,
        double approachY,
        int priority = 0) =>
        new(
            id,
            scene,
            Rect(x, y, width, height),
            new ScenePoint(approachX, approachY),
            40,
            Priority: priority);

    internal static HotspotDefinition NewLabelHotspot(
        HotspotId id,
        SceneId scene,
        SceneLabelDefinition label,
        double approachX,
        double approachY) =>
        NewHotspot(
            id,
            scene,
            label.Position.X,
            label.Position.Y,
            label.Width,
            label.Height,
            approachX,
            approachY);

    internal static WalkAreaDefinition WalkArea(params (double X, double Y)[] points) =>
        new(Polygon(points));

    internal static ScenePolygon Polygon(params (double X, double Y)[] points) =>
        new([.. points.Select(point => new ScenePoint(point.X, point.Y))]);

    internal static ScenePolygon Rect(double x, double y, double width, double height) =>
        new(
        [
            new ScenePoint(x, y),
            new ScenePoint(x + width, y),
            new ScenePoint(x + width, y + height),
            new ScenePoint(x, y + height)
        ]);
}
