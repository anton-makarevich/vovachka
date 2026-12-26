namespace Sanet.Quest.Core;

/// <summary>Coordinate bounds of a scene in content-defined units.</summary>
public readonly record struct SceneExtent(double Width, double Height)
{
    /// <summary>Returns whether <paramref name="point"/> lies inside the bounds.</summary>
    public bool Contains(ScenePoint point) =>
        point.X >= 0 &&
        point.Y >= 0 &&
        point.X <= Width &&
        point.Y <= Height;
}
