using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Moves actors in scene space with straight-line clipping to walkable areas.</summary>
public sealed class MovementService
{
    private const double Epsilon = 0.0001;

    /// <summary>Fallback speed used when an actor definition is missing or has an invalid speed.</summary>
    public const double DefaultSpeedUnitsPerSecond = 100;

    private readonly QuestDefinition _definition;
    private readonly Dictionary<ActorId, TimeSpan> _remainingUpdateTimeByActor = [];

    /// <summary>Creates a movement service for a quest definition.</summary>
    public MovementService(QuestDefinition definition)
    {
        _definition = definition ?? throw new ArgumentNullException(nameof(definition));
    }

    /// <summary>Resolves the effective movement speed for an actor.</summary>
    public static double ResolveSpeed(QuestDefinition definition, ActorId actorId)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var speed = definition.FindActor(actorId)?.SpeedUnitsPerSecond ?? DefaultSpeedUnitsPerSecond;
        return double.IsFinite(speed) && speed > 0 ? speed : DefaultSpeedUnitsPerSecond;
    }

    /// <summary>Starts moving an actor toward a target clipped to walkable areas.</summary>
    public IReadOnlyList<QuestEvent> MoveActor(QuestState state, ActorId actor, ScenePoint target)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (!state.Actors.TryGetValue(actor, out var actorState))
        {
            return [];
        }

        actorState.PursuitState = null;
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
        _remainingUpdateTimeByActor.Clear();
        var actorIds = state.Actors.Keys.OrderBy(id => id.Value, StringComparer.Ordinal).ToList();
        foreach (var actorId in actorIds)
        {
            var wasMoving = state.Actors.TryGetValue(actorId, out var actorState) &&
                actorState.MovementTarget is not null;
            var remaining = AdvanceActor(state, actorId, delta, events);
            if (wasMoving)
            {
                _remainingUpdateTimeByActor[actorId] = remaining;
            }
        }

        return events;
    }

    internal bool TryGetRemainingUpdateTime(ActorId actorId, out TimeSpan remaining) =>
        _remainingUpdateTimeByActor.TryGetValue(actorId, out remaining);

    internal TimeSpan AdvanceActor(
        QuestState state,
        ActorId actorId,
        TimeSpan delta,
        List<QuestEvent> events)
    {
        if (!state.Actors.TryGetValue(actorId, out var actorState) || actorState.MovementTarget is null)
        {
            return TimeSpan.Zero;
        }

        var target = actorState.MovementTarget.Value;
        var dx = target.X - actorState.Position.X;
        var dy = target.Y - actorState.Position.Y;
        var distance = Math.Sqrt((dx * dx) + (dy * dy));
        var speed = ResolveSpeed(_definition, actorId);
        var deltaSeconds = Math.Max(0, delta.TotalSeconds);
        var step = speed * deltaSeconds;
        if (distance <= step + Epsilon)
        {
            if (distance > Epsilon)
            {
                actorState.Facing = ComputeFacing(actorState.Position, target, actorState.Facing);
            }

            actorState.Position = target;
            actorState.MovementTarget = null;
            events.Add(new ActorArrivedEvent(actorId, target));
            var leftover = deltaSeconds > 0 ? deltaSeconds - (distance / speed) : 0;
            return leftover > 0 ? TimeSpan.FromSeconds(leftover) : TimeSpan.Zero;
        }

        if (deltaSeconds <= 0)
        {
            return TimeSpan.Zero;
        }

        var ratio = step / distance;
        var next = new ScenePoint(actorState.Position.X + (dx * ratio), actorState.Position.Y + (dy * ratio));
        actorState.Facing = ComputeFacing(actorState.Position, next, actorState.Facing);
        actorState.Position = next;
        return TimeSpan.Zero;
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
        var allowed = SceneWalkability.BuildAllowedPolygons(scene);
        var blocked = SceneWalkability.CollectBlockedPolygons(scene);
        if (!SceneWalkability.IsAllowed(allowed, blocked, from))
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
            if (!SceneWalkability.IsAllowed(allowed, blocked, midpoint))
            {
                return Lerp(from, to, start);
            }
        }

        return to;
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

    internal static Facing ComputeFacing(ScenePoint from, ScenePoint to, Facing current)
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
