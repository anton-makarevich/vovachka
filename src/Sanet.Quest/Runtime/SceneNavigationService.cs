using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Owns scene connection validation and atomic scene transitions.</summary>
public sealed class SceneNavigationService : ISceneNavigationService
{
    private readonly QuestSession _session;

    internal SceneNavigationService(QuestSession session)
    {
        _session = session;
    }

    /// <inheritdoc />
    public SceneId CurrentScene => _session.State.CurrentScene;

    /// <inheritdoc />
    public SpawnId CurrentSpawn => _session.State.CurrentSpawn;

    /// <inheritdoc />
    public IReadOnlyList<SceneConnectionId> AvailableConnections
    {
        get
        {
            var scene = _session.Definition.FindScene(_session.State.CurrentScene);
            if (scene is null)
            {
                return [];
            }

            var available = new List<SceneConnectionId>();
            foreach (var connection in scene.Connections)
            {
                if (IsConnectionAvailable(connection))
                {
                    available.Add(connection.Id);
                }
            }

            return available;
        }
    }

    /// <inheritdoc />
    public bool CanNavigate(SceneConnectionId connection)
    {
        var definition = _session.Definition.FindConnection(connection);
        return definition is not null && IsConnectionAvailable(definition);
    }

    /// <inheritdoc />
    public InteractionOutcome Navigate(SceneConnectionId connection)
    {
        _session.Flow.BeginCommand();
        var rejection = ValidateCommand();
        if (rejection is not null)
        {
            return _session.CompleteOutcome([], false, rejection);
        }

        var events = new List<QuestEvent>();
        var accepted = NavigateInternal(connection, SceneNavigationCause.PlayerExit, events);
        return _session.CompleteOutcome(events, accepted, accepted ? null : "navigation rejected");
    }

    /// <inheritdoc />
    public InteractionOutcome NavigateTo(
        SceneId scene,
        SpawnId spawn,
        SceneTransitionStyle style = SceneTransitionStyle.Fade,
        SceneNavigationCause cause = SceneNavigationCause.Scripted)
    {
        _session.Flow.BeginCommand();
        var rejection = ValidateCommand();
        if (rejection is not null)
        {
            return _session.CompleteOutcome([], false, rejection);
        }

        var events = new List<QuestEvent>();
        var accepted = NavigateToInternal(scene, spawn, style, cause, events);
        return _session.CompleteOutcome(events, accepted, accepted ? null : "navigation rejected");
    }

    /// <inheritdoc />
    public InteractionOutcome EnterScene(SceneId scene, SpawnId spawn, SceneNavigationCause cause)
    {
        _session.Flow.BeginCommand();
        var rejection = ValidateCommand();
        if (rejection is not null)
        {
            return _session.CompleteOutcome([], false, rejection);
        }

        var events = new List<QuestEvent>();
        var accepted = NavigateToInternal(scene, spawn, SceneTransitionStyle.Instant, cause, events);
        return _session.CompleteOutcome(events, accepted, accepted ? null : "navigation rejected");
    }

    internal bool NavigateInternal(
        SceneConnectionId connectionId,
        SceneNavigationCause cause,
        List<QuestEvent> events)
    {
        if (_session.Status == QuestStatus.Ended)
        {
            return false;
        }

        var connection = _session.Definition.FindConnection(connectionId);
        if (connection is null || !IsConnectionAvailable(connection))
        {
            return false;
        }

        return PerformTransition(
            connection,
            connection.To,
            connection.TargetSpawn,
            connection.Style,
            cause,
            connection.Effects,
            events);
    }

    internal bool NavigateToInternal(
        SceneId sceneId,
        SpawnId spawnId,
        SceneTransitionStyle style,
        SceneNavigationCause cause,
        List<QuestEvent> events)
    {
        if (_session.Status == QuestStatus.Ended)
        {
            return false;
        }

        var scene = _session.Definition.FindScene(sceneId);
        var spawn = _session.Definition.FindSpawn(sceneId, spawnId);
        if (scene is null || spawn is null || !_session.Flow.EvaluateConditions(spawn.Conditions))
        {
            return false;
        }

        return PerformTransition(null, sceneId, spawnId, style, cause, null, events);
    }

    internal SceneChangedEvent CreateRestartSceneChangedEvent(
        SceneId previousScene,
        ScenePoint previousPosition)
    {
        var state = _session.State;
        var entry = ResolveCurrentEntry(state.CurrentScene, state.CurrentSpawn);
        if (previousScene != state.CurrentScene)
        {
            var hero = state.HeroState;
            hero.SceneTransitions.Clear();
            hero.RecordSceneTransition(
                new SceneTransition(
                    previousScene,
                    previousPosition,
                    state.CurrentScene,
                    entry));
        }

        return new SceneChangedEvent(
            previousScene,
            state.CurrentScene,
            state.CurrentSpawn,
            SceneTransitionStyle.Instant,
            SceneNavigationCause.Restart,
            entry);
    }

    private SceneEntry ResolveCurrentEntry(SceneId sceneId, SpawnId spawnId)
    {
        var position = _session.State.HeroState.Position;
        var scene = _session.Definition.FindScene(sceneId);
        if (scene is null)
        {
            return new SceneEntry(SceneEdge.Left, position);
        }

        var spawn = _session.Definition.FindSpawn(sceneId, spawnId);
        return SceneEntryResolver.Resolve(scene, position, spawn?.EntryEdge);
    }

    private string? ValidateCommand()
    {
        if (_session.Status == QuestStatus.Ended)
        {
            return "game ended";
        }

        return _session.InputLocked ? "input locked" : null;
    }

    private bool IsConnectionAvailable(SceneConnectionDefinition connection)
    {
        if (connection.From != _session.State.CurrentScene ||
            !_session.Flow.EvaluateConditions(connection.Conditions))
        {
            return false;
        }

        var scene = _session.Definition.FindScene(connection.To);
        var spawn = scene is null ? null : _session.Definition.FindSpawn(connection.To, connection.TargetSpawn);
        return scene is not null && spawn is not null && _session.Flow.EvaluateConditions(spawn.Conditions);
    }

    private bool PerformTransition(
        SceneConnectionDefinition? connection,
        SceneId toSceneId,
        SpawnId toSpawnId,
        SceneTransitionStyle style,
        SceneNavigationCause cause,
        IReadOnlyList<IQuestEffect>? arrivalEffects,
        List<QuestEvent> events)
    {
        var state = _session.State;
        var fromSceneId = state.CurrentScene;
        var eventStart = events.Count;
        var snapshot = QuestStateSnapshot.Capture(state);
        var epochBeforeExit = _session.Flow.SceneChangeEpoch;
        _session.Flow.RunSceneEvents(fromSceneId, SceneEventKind.Exit, events);
        if (_session.Flow.SceneChangeEpoch != epochBeforeExit || _session.Status == QuestStatus.Ended)
        {
            return true;
        }

        var spawn = _session.Definition.FindSpawn(toSceneId, toSpawnId);
        if (spawn is null || !IsArrivalStillValid(connection, spawn))
        {
            Rollback(state, snapshot, events, eventStart);
            return false;
        }

        _session.Actors.ClearPending();
        if (toSceneId != fromSceneId)
        {
            _session.Sequences.ClearPursuitMovementTowardTarget(state.Hero);
            _session.Sequences.CancelSceneScoped();
        }

        CommitScene(toSceneId, toSpawnId, spawn, events, fromSceneId, style, cause);
        var epochAfterCommit = _session.Flow.SceneChangeEpoch;
        _session.Flow.ApplyEffects(arrivalEffects, events);
        if (_session.Flow.SceneChangeEpoch != epochAfterCommit || _session.Status == QuestStatus.Ended)
        {
            return true;
        }

        _session.Flow.RunSceneEvents(toSceneId, SceneEventKind.Enter, events);
        return true;
    }

    private bool IsArrivalStillValid(SceneConnectionDefinition? connection, SpawnPointDefinition spawn)
    {
        if (connection is not null && !IsConnectionAvailable(connection))
        {
            return false;
        }

        return _session.Flow.EvaluateConditions(spawn.Conditions);
    }

    private static void Rollback(
        QuestState state,
        QuestStateSnapshot snapshot,
        List<QuestEvent> events,
        int eventStart)
    {
        snapshot.Restore(state);
        if (events.Count > eventStart)
        {
            events.RemoveRange(eventStart, events.Count - eventStart);
        }
    }

    private void CommitScene(
        SceneId toSceneId,
        SpawnId toSpawnId,
        SpawnPointDefinition spawn,
        List<QuestEvent> events,
        SceneId fromSceneId,
        SceneTransitionStyle style,
        SceneNavigationCause cause)
    {
        var state = _session.State;
        state.CurrentScene = toSceneId;
        state.CurrentSpawn = toSpawnId;
        state.VisitedScenes.Add(toSceneId);
        if (!state.Scenes.TryGetValue(toSceneId, out var runtime))
        {
            runtime = new SceneRuntimeState();
            state.Scenes[toSceneId] = runtime;
        }

        runtime.VisitCount++;
        var heroState = state.HeroState;
        var exitPoint = heroState.Position;
        var actorOriginScene = heroState.Scene;
        var toScene = _session.Definition.FindScene(toSceneId);
        var entry = toScene is null
            ? new SceneEntry(spawn.EntryEdge ?? SceneEdge.Left, spawn.Position)
            : SceneEntryResolver.Resolve(toScene, spawn);
        heroState.Scene = toSceneId;
        heroState.Position = spawn.Position;
        heroState.Facing = spawn.Facing;
        heroState.Visible = true;
        heroState.MovementTarget = null;
        heroState.PursuitState = null;
        if (actorOriginScene != toSceneId)
        {
            heroState.RecordSceneTransition(
                new SceneTransition(actorOriginScene, exitPoint, toSceneId, entry));
        }

        events.Add(new SceneChangedEvent(fromSceneId, toSceneId, toSpawnId, style, cause, entry));
        _session.Sequences.ClearPursuitMovementTowardTarget(state.Hero);
        _session.Flow.IncrementSceneChangeEpoch();
    }
}
