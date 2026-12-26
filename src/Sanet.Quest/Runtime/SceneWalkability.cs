using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Quest.Runtime;

/// <summary>Shared walkable-area geometry used by movement and content validation.</summary>
internal static class SceneWalkability
{
    internal static bool IsWalkable(SceneDefinition scene, ScenePoint point)
    {
        ArgumentNullException.ThrowIfNull(scene);
        var allowed = BuildAllowedPolygons(scene);
        var blocked = CollectBlockedPolygons(scene);
        return IsAllowed(allowed, blocked, point);
    }

    internal static List<ScenePolygon> BuildAllowedPolygons(SceneDefinition scene)
    {
        if (scene.WalkAreas.Count == 0)
        {
            var extent = scene.Extent;
            return
            [
                new ScenePolygon(
                [
                    new ScenePoint(0, 0),
                    new ScenePoint(extent.Width, 0),
                    new ScenePoint(extent.Width, extent.Height),
                    new ScenePoint(0, extent.Height)
                ])
            ];
        }

        return [.. scene.WalkAreas.Select(area => area.Area)];
    }

    internal static List<ScenePolygon> CollectBlockedPolygons(SceneDefinition scene)
    {
        var blocked = new List<ScenePolygon>();
        foreach (var area in scene.WalkAreas)
        {
            if (area.BlockedAreas is null)
            {
                continue;
            }

            blocked.AddRange(area.BlockedAreas);
        }

        return blocked;
    }

    internal static bool IsAllowed(
        IReadOnlyList<ScenePolygon> allowed,
        IReadOnlyList<ScenePolygon> blocked,
        ScenePoint point)
    {
        var isWalkable = false;
        foreach (var polygon in allowed)
        {
            if (polygon.Contains(point))
            {
                isWalkable = true;
                break;
            }
        }

        if (!isWalkable)
        {
            return false;
        }

        foreach (var polygon in blocked)
        {
            if (polygon.Contains(point))
            {
                return false;
            }
        }

        return true;
    }

}
