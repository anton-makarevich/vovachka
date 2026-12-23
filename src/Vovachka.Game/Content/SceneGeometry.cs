using Sanet.Quest;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Shared scene-space geometry helpers for content builders.</summary>
internal static class SceneGeometry
{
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

    internal static ScenePolygon RectWithHole(
        double x,
        double y,
        double width,
        double height,
        double holeX,
        double holeY,
        double holeWidth,
        double holeHeight) =>
        new(
        [
            new ScenePoint(x, y),
            new ScenePoint(x + width, y),
            new ScenePoint(x + width, y + height),
            new ScenePoint(x, y + height),
            new ScenePoint(x, y),
            new ScenePoint(holeX, holeY),
            new ScenePoint(holeX, holeY + holeHeight),
            new ScenePoint(holeX + holeWidth, holeY + holeHeight),
            new ScenePoint(holeX + holeWidth, holeY),
            new ScenePoint(holeX, holeY)
        ]);
}
