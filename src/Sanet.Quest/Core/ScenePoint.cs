namespace Sanet.Quest.Core;

/// <summary>A position in scene-space content units.</summary>
public readonly record struct ScenePoint(double X, double Y)
{
    /// <summary>The origin point.</summary>
    public static ScenePoint Zero => new(0, 0);

    /// <summary>Returns the straight-line distance to <paramref name="other"/>.</summary>
    public double DistanceTo(ScenePoint other)
    {
        var deltaX = X - other.X;
        var deltaY = Y - other.Y;
        return Math.Sqrt((deltaX * deltaX) + (deltaY * deltaY));
    }
}
