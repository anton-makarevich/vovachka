using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Quest.Runtime;

/// <summary>Resolves which scene edge an actor uses when placing or entering a scene.</summary>
public static class SceneEntryResolver
{
    /// <summary>Resolves an entry for a point in a scene, preferring an explicit edge.</summary>
    /// <remarks>
    /// When <paramref name="entryEdge"/> is null, the nearest scene boundary is chosen. Ties are
    /// broken deterministically in the order Left, Right, Top, Bottom.
    /// </remarks>
    public static SceneEntry Resolve(SceneDefinition scene, ScenePoint point, SceneEdge? entryEdge = null)
    {
        ArgumentNullException.ThrowIfNull(scene);
        var edge = entryEdge ?? ResolveNearestEdge(scene.Extent, point);
        return new SceneEntry(edge, point);
    }

    /// <summary>Resolves an entry for a spawn point, preferring its explicit edge.</summary>
    public static SceneEntry Resolve(SceneDefinition scene, SpawnPointDefinition spawn)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentNullException.ThrowIfNull(spawn);
        return Resolve(scene, spawn.Position, spawn.EntryEdge);
    }

    private static SceneEdge ResolveNearestEdge(SceneExtent extent, ScenePoint point)
    {
        var edge = SceneEdge.Left;
        var best = Math.Abs(point.X);
        var right = Math.Abs(extent.Width - point.X);
        if (right < best)
        {
            edge = SceneEdge.Right;
            best = right;
        }

        var top = Math.Abs(point.Y);
        if (top < best)
        {
            edge = SceneEdge.Top;
            best = top;
        }

        var bottom = Math.Abs(extent.Height - point.Y);
        if (bottom < best)
        {
            edge = SceneEdge.Bottom;
        }

        return edge;
    }
}
