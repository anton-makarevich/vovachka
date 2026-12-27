namespace Sanet.Quest.Core;

/// <summary>A closed polygon in scene-space content units.</summary>
public sealed record ScenePolygon(IReadOnlyList<ScenePoint> Points)
{
    /// <summary>Returns whether <paramref name="point"/> lies inside the polygon using the even-odd rule.</summary>
    public bool Contains(ScenePoint point)
    {
        if (Points.Count < 3)
        {
            return false;
        }

        var inside = false;
        var previous = Points[^1];
        for (var index = 0; index < Points.Count; index++)
        {
            var current = Points[index];
            if (IsPointOnSegment(previous, current, point))
            {
                return true;
            }

            var crossesY = (current.Y > point.Y) != (previous.Y > point.Y);
            if (crossesY)
            {
                var intersectionX = ((previous.X - current.X) * (point.Y - current.Y) /
                                     (previous.Y - current.Y)) + current.X;
                if (point.X < intersectionX)
                {
                    inside = !inside;
                }
            }

            previous = current;
        }

        return inside;
    }

    private static bool IsPointOnSegment(ScenePoint start, ScenePoint end, ScenePoint point)
    {
        var cross = ((point.Y - start.Y) * (end.X - start.X)) -
                    ((point.X - start.X) * (end.Y - start.Y));
        if (Math.Abs(cross) > 0.0001)
        {
            return false;
        }

        var minX = Math.Min(start.X, end.X) - 0.0001;
        var maxX = Math.Max(start.X, end.X) + 0.0001;
        var minY = Math.Min(start.Y, end.Y) - 0.0001;
        var maxY = Math.Max(start.Y, end.Y) + 0.0001;
        return point.X >= minX && point.X <= maxX && point.Y >= minY && point.Y <= maxY;
    }
}
