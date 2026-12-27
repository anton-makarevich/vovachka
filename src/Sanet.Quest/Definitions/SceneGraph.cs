using Sanet.Quest.Core;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.State;

namespace Sanet.Quest.Definitions;

/// <summary>Navigation graph built from scene definitions and their directed connections.</summary>
public sealed class SceneGraph
{
    private static readonly QuestDefinition EmptyWorld = new()
    {
        WorldId = string.Empty,
        FormatVersion = 0
    };

    private readonly Dictionary<SceneId, IReadOnlyList<SceneConnectionDefinition>> _outgoing;
    private readonly QuestDefinition? _world;

    private SceneGraph(
        Dictionary<SceneId, IReadOnlyList<SceneConnectionDefinition>> outgoing,
        QuestDefinition? world)
    {
        _outgoing = outgoing;
        _world = world;
    }

    /// <summary>Builds a graph from scene connections.</summary>
    public static SceneGraph Build(IReadOnlyList<SceneDefinition> scenes, QuestDefinition? world = null)
    {
        ArgumentNullException.ThrowIfNull(scenes);
        var outgoing = new Dictionary<SceneId, IReadOnlyList<SceneConnectionDefinition>>();
        foreach (var scene in scenes)
        {
            outgoing[scene.Id] = scene.Connections;
        }

        return new SceneGraph(outgoing, world);
    }

    /// <summary>Returns connections declared by a scene.</summary>
    public IReadOnlyList<SceneConnectionDefinition> OutgoingConnections(SceneId scene) =>
        _outgoing.TryGetValue(scene, out var connections) ? connections : [];

    /// <summary>Returns distinct directly connected target scenes in declaration order.</summary>
    public IReadOnlyList<SceneId> Neighbours(SceneId scene)
    {
        var neighbours = new List<SceneId>();
        foreach (var connection in OutgoingConnections(scene))
        {
            if (!neighbours.Contains(connection.To))
            {
                neighbours.Add(connection.To);
            }
        }

        return neighbours;
    }

    /// <summary>
    /// Returns scenes reachable from <paramref name="start"/> including the start scene.
    /// When <paramref name="state"/> is null, connection conditions are ignored.
    /// </summary>
    public IReadOnlyList<SceneId> ReachableFrom(SceneId start, QuestState? state = null)
    {
        var reached = new HashSet<SceneId> { start };
        var ordered = new List<SceneId> { start };
        var queue = new Queue<SceneId>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var connection in OutgoingConnections(current))
            {
                if (!IsAvailable(connection, state) || !reached.Add(connection.To))
                {
                    continue;
                }

                ordered.Add(connection.To);
                queue.Enqueue(connection.To);
            }
        }

        return ordered;
    }

    /// <summary>
    /// Finds a shortest connection path from <paramref name="from"/> to <paramref name="to"/>.
    /// Returns an empty list when both scenes are equal and null when no route exists.
    /// </summary>
    public IReadOnlyList<SceneConnectionId>? FindRoute(SceneId from, SceneId to, QuestState? state = null)
    {
        if (from == to)
        {
            return [];
        }

        var visited = new HashSet<SceneId> { from };
        var previous = new Dictionary<SceneId, (SceneId From, SceneConnectionId Connection)>();
        var queue = new Queue<SceneId>();
        queue.Enqueue(from);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var connection in OutgoingConnections(current))
            {
                if (!IsAvailable(connection, state) || !visited.Add(connection.To))
                {
                    continue;
                }

                previous[connection.To] = (current, connection.Id);
                if (connection.To == to)
                {
                    return ReconstructRoute(from, to, previous);
                }

                queue.Enqueue(connection.To);
            }
        }

        return null;
    }

    private static List<SceneConnectionId> ReconstructRoute(
        SceneId from,
        SceneId to,
        Dictionary<SceneId, (SceneId From, SceneConnectionId Connection)> previous)
    {
        var route = new List<SceneConnectionId>();
        var current = to;
        while (current != from)
        {
            var step = previous[current];
            route.Add(step.Connection);
            current = step.From;
        }

        route.Reverse();
        return route;
    }

    private bool IsAvailable(SceneConnectionDefinition connection, QuestState? state)
    {
        if (state is null || connection.Conditions is null)
        {
            return true;
        }

        var context = new QuestConditionContext(_world ?? EmptyWorld, state);
        foreach (var condition in connection.Conditions)
        {
            if (!condition.Evaluate(context))
            {
                return false;
            }
        }

        return true;
    }
}
