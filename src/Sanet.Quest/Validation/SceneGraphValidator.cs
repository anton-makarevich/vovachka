using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Validates scene connections, reverse links, reachability and cycles.</summary>
internal static class SceneGraphValidator
{
    internal static void Validate(QuestDefinition definition, List<QuestValidationError> errors)
    {
        var connections = new Dictionary<SceneConnectionId, SceneConnectionDefinition>();
        foreach (var scene in definition.Scenes)
        {
            foreach (var connection in scene.Connections)
            {
                ValidateConnection(connection, scene, definition, errors, connections);
            }
        }

        ValidateReverseLinks(connections, errors);
        var graph = SceneGraph.Build(definition.Scenes, definition);
        ValidateReachability(definition, graph, errors);
        ValidateCycles(definition, graph, errors);
    }

    private static void ValidateConnection(
        SceneConnectionDefinition connection,
        SceneDefinition scene,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        Dictionary<SceneConnectionId, SceneConnectionDefinition> connections)
    {
        var owner = connection.Id.Value;
        if (string.IsNullOrWhiteSpace(owner))
        {
            Add(errors, QuestValidationErrorCode.InvalidOrDuplicateId, "Connection id is empty.", owner);
        }
        else if (!connections.TryAdd(connection.Id, connection))
        {
            Add(errors, QuestValidationErrorCode.InvalidOrDuplicateId, $"Duplicate connection id '{owner}'.", owner);
        }

        if (connection.From != scene.Id)
        {
            Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Connection '{owner}' From does not match scene '{scene.Id}'.", owner);
        }

        ValidateConnectionTarget(connection, definition, errors, owner);
        ValidateConnectionTrigger(connection, definition, errors, owner);
        if (!Enum.IsDefined(connection.Style))
        {
            Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Connection '{owner}' has an unknown transition style.", owner);
        }

        QuestConditionValidator.ValidateList(connection.Conditions, definition, errors, owner);
        if (ConditionSatisfiability.IsUnsatisfiable(connection.Conditions))
        {
            Add(errors, QuestValidationErrorCode.ConditionDeadlock, $"Connection '{owner}' has an unsatisfiable condition.", owner);
        }

        QuestEffectValidator.ValidateList(connection.Effects, definition, errors, owner);
    }

    private static void ValidateConnectionTarget(
        SceneConnectionDefinition connection,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (definition.FindScene(connection.To) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"Connection '{owner}' targets unknown scene '{connection.To}'.", owner);
            return;
        }

        if (definition.FindSpawn(connection.To, connection.TargetSpawn) is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"Connection '{owner}' targets unknown spawn '{connection.TargetSpawn}' in scene '{connection.To}'.", owner);
        }
    }

    private static void ValidateConnectionTrigger(
        SceneConnectionDefinition connection,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (!Enum.IsDefined(connection.Trigger))
        {
            Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Connection '{owner}' has an unknown trigger.", owner);
            return;
        }

        if (connection.Trigger != SceneConnectionTrigger.Hotspot)
        {
            return;
        }

        if (connection.TriggerHotspot is null)
        {
            Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Hotspot connection '{owner}' requires a trigger hotspot.", owner);
            return;
        }

        var hotspot = definition.FindHotspot(connection.TriggerHotspot.Value);
        if (hotspot is null)
        {
            Add(errors, QuestValidationErrorCode.UnknownReference, $"Connection '{owner}' references unknown trigger hotspot '{connection.TriggerHotspot.Value}'.", owner);
        }
        else if (hotspot.Scene != connection.From)
        {
            Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Connection '{owner}' trigger hotspot is not in scene '{connection.From}'.", owner);
        }
    }

    private static void ValidateReverseLinks(
        Dictionary<SceneConnectionId, SceneConnectionDefinition> connections,
        List<QuestValidationError> errors)
    {
        foreach (var connection in connections.Values)
        {
            ValidateReverseLink(connection, connections, errors);
        }
    }

    private static void ValidateReverseLink(
        SceneConnectionDefinition connection,
        Dictionary<SceneConnectionId, SceneConnectionDefinition> connections,
        List<QuestValidationError> errors)
    {
        var owner = connection.Id.Value;
        if (connection.IsBidirectional && connection.Reverse is null)
        {
            Add(errors, QuestValidationErrorCode.InconsistentReverseLink, $"Bidirectional connection '{owner}' has no reverse link.", owner);
            return;
        }

        if (connection.Reverse is null)
        {
            return;
        }

        if (!connection.IsBidirectional)
        {
            Add(errors, QuestValidationErrorCode.InconsistentReverseLink, $"Connection '{owner}' has a reverse link but is not bidirectional.", owner);
            return;
        }

        if (!connections.TryGetValue(connection.Reverse.Value, out var reverse))
        {
            Add(errors, QuestValidationErrorCode.InconsistentReverseLink, $"Connection '{owner}' references a missing reverse connection.", owner);
            return;
        }

        if (reverse.From != connection.To || reverse.To != connection.From ||
            reverse.Reverse != connection.Id || !reverse.IsBidirectional)
        {
            Add(errors, QuestValidationErrorCode.InconsistentReverseLink, $"Connection '{owner}' has an inconsistent reverse link.", owner);
        }
    }

    private static void ValidateReachability(
        QuestDefinition definition,
        SceneGraph graph,
        List<QuestValidationError> errors)
    {
        if (definition.Chapters.Count == 0)
        {
            Add(errors, QuestValidationErrorCode.InvalidDefinition, "Quest definition has no chapters.", "chapters");
            return;
        }

        var reachable = new HashSet<SceneId>();
        foreach (var chapter in definition.Chapters)
        {
            if (definition.FindScene(chapter.StartScene) is null)
            {
                continue;
            }

            foreach (var scene in graph.ReachableFrom(chapter.StartScene))
            {
                reachable.Add(scene);
            }
        }

        foreach (var scene in definition.Scenes)
        {
            if (!scene.IsUnused && !reachable.Contains(scene.Id))
            {
                Add(errors, QuestValidationErrorCode.UnreachableScene, $"Scene '{scene.Id}' is unreachable from any chapter start.", scene.Id.Value);
            }
        }

        ValidateChapterReachability(definition, graph, errors);
    }

    private static void ValidateChapterReachability(
        QuestDefinition definition,
        SceneGraph graph,
        List<QuestValidationError> errors)
    {
        for (var index = 1; index < definition.Chapters.Count; index++)
        {
            var previous = definition.Chapters[index - 1];
            var current = definition.Chapters[index];
            if (!IsTopologicallyReachable(graph, previous.StartScene, current.StartScene))
            {
                Add(
                    errors,
                    QuestValidationErrorCode.UnreachableChapterStart,
                    $"Chapter '{current.Id}' start scene '{current.StartScene}' is not reachable from previous chapter start '{previous.StartScene}'.",
                    current.Id.Value);
            }
        }

        foreach (var chapter in definition.Chapters)
        {
            if (chapter.NextChapter is null)
            {
                continue;
            }

            var next = definition.FindChapter(chapter.NextChapter.Value);
            if (next is not null && !IsTopologicallyReachable(graph, chapter.StartScene, next.StartScene))
            {
                Add(
                    errors,
                    QuestValidationErrorCode.UnreachableChapterStart,
                    $"Chapter '{chapter.Id}' next chapter start '{next.StartScene}' is not reachable from its start scene.",
                    chapter.Id.Value);
            }
        }
    }

    private static bool IsTopologicallyReachable(SceneGraph graph, SceneId from, SceneId to) =>
        graph.ReachableFrom(from).Contains(to);

    private static void ValidateCycles(
        QuestDefinition definition,
        SceneGraph graph,
        List<QuestValidationError> errors)
    {
        var processed = new HashSet<SceneId>();
        var hasTerminal = TerminalEffectScanner.HasTerminalEffect(definition);
        foreach (var scene in definition.Scenes)
        {
            if (!processed.Add(scene.Id))
            {
                continue;
            }

            var component = BuildComponent(scene.Id, definition, graph);
            foreach (var member in component)
            {
                processed.Add(member);
            }

            if (!IsCyclic(component, graph) || hasTerminal || HasExit(component, definition))
            {
                continue;
            }

            Add(
                errors,
                QuestValidationErrorCode.CycleWithoutExit,
                $"Scene cycle containing '{scene.Id}' has no exit.",
                scene.Id.Value);
        }
    }

    private static HashSet<SceneId> BuildComponent(SceneId start, QuestDefinition definition, SceneGraph graph)
    {
        var reachable = graph.ReachableFrom(start).ToHashSet();
        var component = new HashSet<SceneId>();
        foreach (var candidate in definition.Scenes)
        {
            if (reachable.Contains(candidate.Id) && graph.ReachableFrom(candidate.Id).Contains(start))
            {
                component.Add(candidate.Id);
            }
        }

        return component;
    }

    private static bool IsCyclic(HashSet<SceneId> component, SceneGraph graph)
    {
        if (component.Count > 1)
        {
            return true;
        }

        foreach (var scene in component)
        {
            return graph.OutgoingConnections(scene).Any(connection => connection.To == scene);
        }

        return false;
    }

    private static bool HasExit(HashSet<SceneId> component, QuestDefinition definition)
    {
        foreach (var sceneId in component)
        {
            var scene = definition.FindScene(sceneId);
            if (scene is null)
            {
                continue;
            }

            if (scene.Connections.Any(connection => !component.Contains(connection.To)))
            {
                return true;
            }
        }

        return false;
    }

    private static void Add(
        List<QuestValidationError> errors,
        QuestValidationErrorCode code,
        string message,
        string owner) =>
        errors.Add(new QuestValidationError(code, message, owner));
}
