namespace Sanet.Quest;

/// <summary>Moves actors in scene space with straight-line clipping to walkable areas.</summary>
public sealed class MovementService
{
    private const double Epsilon = 0.0001;
    private readonly QuestDefinition _definition;

    /// <summary>Creates a movement service for a quest definition.</summary>
    public MovementService(QuestDefinition definition)
    {
        _definition = definition ?? throw new ArgumentNullException(nameof(definition));
    }

    /// <summary>Starts moving an actor toward a target clipped to walkable areas.</summary>
    public IReadOnlyList<QuestEvent> MoveActor(QuestState state, ActorId actor, ScenePoint target)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (!state.Actors.TryGetValue(actor, out var actorState))
        {
            return [];
        }

        var scene = _definition.FindScene(actorState.Scene);
        if (scene is null)
        {
            return [];
        }

        var clipped = ClipToWalkable(scene, actorState.Position, target);
        if (clipped.DistanceTo(actorState.Position) <= Epsilon)
        {
            actorState.MovementTarget = null;
            return [];
        }

        actorState.MovementTarget = clipped;
        actorState.Facing = ComputeFacing(actorState.Position, clipped, actorState.Facing);
        return [new MoveActorEvent(actor, clipped)];
    }

    /// <summary>Advances all moving actors by the supplied delta.</summary>
    public IReadOnlyList<QuestEvent> Update(QuestState state, TimeSpan delta)
    {
        ArgumentNullException.ThrowIfNull(state);
        var events = new List<QuestEvent>();
        var actorIds = state.Actors.Keys.OrderBy(id => id.Value, StringComparer.Ordinal).ToList();
        foreach (var actorId in actorIds)
        {
            AdvanceActor(state, actorId, delta, events);
        }

        return events;
    }

    /// <summary>Returns whether an actor currently has an active movement target.</summary>
    public static bool IsMoving(ActorState? state) => state?.MovementTarget is not null;

    /// <summary>
    /// Clips the straight segment from <paramref name="from"/> to <paramref name="to"/> to the
    /// furthest continuously walkable point.
    /// </summary>
    public static ScenePoint ClipToWalkable(SceneDefinition scene, ScenePoint from, ScenePoint to)
    {
        ArgumentNullException.ThrowIfNull(scene);
        var allowed = BuildAllowedPolygons(scene);
        var blocked = CollectBlockedPolygons(scene);
        if (!IsAllowed(allowed, blocked, from))
        {
            return from;
        }

        if (from.DistanceTo(to) <= Epsilon)
        {
            return from;
        }

        var splits = CollectSplitParameters(from, to, allowed, blocked);
        splits.Sort();
        for (var index = 0; index < splits.Count - 1; index++)
        {
            var start = splits[index];
            var end = splits[index + 1];
            if (end - start <= Epsilon)
            {
                continue;
            }

            var midpoint = Lerp(from, to, (start + end) / 2);
            if (!IsAllowed(allowed, blocked, midpoint))
            {
                return Lerp(from, to, start);
            }
        }

        return to;
    }

    private void AdvanceActor(
        QuestState state,
        ActorId actorId,
        TimeSpan delta,
        List<QuestEvent> events)
    {
        if (!state.Actors.TryGetValue(actorId, out var actorState) || actorState.MovementTarget is null)
        {
            return;
        }

        var target = actorState.MovementTarget.Value;
        var dx = target.X - actorState.Position.X;
        var dy = target.Y - actorState.Position.Y;
        var distance = Math.Sqrt((dx * dx) + (dy * dy));
        var speed = _definition.FindActor(actorId)?.SpeedUnitsPerSecond ?? 100;
        if (speed <= 0)
        {
            speed = 100;
        }

        var step = speed * delta.TotalSeconds;
        if (distance <= step + Epsilon)
        {
            if (distance > Epsilon)
            {
                actorState.Facing = ComputeFacing(actorState.Position, target, actorState.Facing);
            }

            actorState.Position = target;
            actorState.MovementTarget = null;
            events.Add(new ActorArrivedEvent(actorId, target));
            return;
        }

        var ratio = step / distance;
        var next = new ScenePoint(actorState.Position.X + (dx * ratio), actorState.Position.Y + (dy * ratio));
        actorState.Facing = ComputeFacing(actorState.Position, next, actorState.Facing);
        actorState.Position = next;
    }

    private static List<ScenePolygon> BuildAllowedPolygons(SceneDefinition scene)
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

    private static List<ScenePolygon> CollectBlockedPolygons(SceneDefinition scene)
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

    private static bool IsAllowed(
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

    private static List<double> CollectSplitParameters(
        ScenePoint from,
        ScenePoint to,
        IReadOnlyList<ScenePolygon> allowed,
        IReadOnlyList<ScenePolygon> blocked)
    {
        var splits = new List<double> { 0, 1 };
        foreach (var polygon in allowed)
        {
            AddPolygonSplits(from, to, polygon, splits);
        }

        foreach (var polygon in blocked)
        {
            AddPolygonSplits(from, to, polygon, splits);
        }

        splits.Sort();
        var distinct = new List<double>();
        foreach (var value in splits)
        {
            if (distinct.Count == 0 || value - distinct[^1] > Epsilon)
            {
                distinct.Add(value);
            }
        }

        return distinct;
    }

    private static void AddPolygonSplits(
        ScenePoint from,
        ScenePoint to,
        ScenePolygon polygon,
        List<double> splits)
    {
        if (polygon.Points.Count < 3)
        {
            return;
        }

        var previous = polygon.Points[^1];
        foreach (var current in polygon.Points)
        {
            AddEdgeSplits(from, to, previous, current, splits);
            previous = current;
        }
    }

    private static void AddEdgeSplits(
        ScenePoint from,
        ScenePoint to,
        ScenePoint edgeStart,
        ScenePoint edgeEnd,
        List<double> splits)
    {
        var lineX = to.X - from.X;
        var lineY = to.Y - from.Y;
        var edgeX = edgeEnd.X - edgeStart.X;
        var edgeY = edgeEnd.Y - edgeStart.Y;
        var denominator = (lineX * edgeY) - (lineY * edgeX);
        if (Math.Abs(denominator) < Epsilon)
        {
            return;
        }

        var offsetX = edgeStart.X - from.X;
        var offsetY = edgeStart.Y - from.Y;
        var t = ((offsetX * edgeY) - (offsetY * edgeX)) / denominator;
        var u = ((offsetX * lineY) - (offsetY * lineX)) / denominator;
        if (t > 0 && t < 1 && u >= -Epsilon && u <= 1 + Epsilon)
        {
            splits.Add(t);
        }
    }

    private static ScenePoint Lerp(ScenePoint from, ScenePoint to, double t) =>
        new(from.X + ((to.X - from.X) * t), from.Y + ((to.Y - from.Y) * t));

    private static Facing ComputeFacing(ScenePoint from, ScenePoint to, Facing current)
    {
        var dx = to.X - from.X;
        var dy = to.Y - from.Y;
        if (Math.Abs(dx) < Epsilon && Math.Abs(dy) < Epsilon)
        {
            return current;
        }

        if (Math.Abs(dx) >= Math.Abs(dy))
        {
            return dx >= 0 ? Facing.Right : Facing.Left;
        }

        return dy >= 0 ? Facing.Down : Facing.Up;
    }
}
