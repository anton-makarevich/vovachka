using Sanet.Quest.Core;

namespace Sanet.Quest.State;

/// <summary>Runtime state of one actor.</summary>
public sealed class ActorState
{
    /// <summary>Scene the actor is currently in.</summary>
    public required SceneId Scene { get; set; }

    /// <summary>Position in scene-space content units.</summary>
    public ScenePoint Position { get; set; }

    /// <summary>Direction the actor faces.</summary>
    public Facing Facing { get; set; } = Facing.Down;

    /// <summary>Whether the actor is visible.</summary>
    public bool Visible { get; set; } = true;

    /// <summary>Active movement target, if the actor is moving.</summary>
    public ScenePoint? MovementTarget { get; set; }

    /// <summary>Whether the actor is in a scripted acting pose.</summary>
    public bool IsActing { get; set; }

    /// <summary>Entry used by the actor's most recent cross-scene transition.</summary>
    public SceneEntry? Entry { get; set; }

    /// <summary>Most recent cross-scene transition of the actor, if any.</summary>
    public SceneTransition? LastSceneTransition { get; set; }

    /// <summary>Recorded cross-scene transitions in chronological order.</summary>
    public List<SceneTransition> SceneTransitions { get; init; } = [];

    /// <summary>Active cross-scene pursuit handoff, if any.</summary>
    public PursuitState? PursuitState { get; set; }

    /// <summary>Records a cross-scene transition and updates the latest transition metadata.</summary>
    public void RecordSceneTransition(SceneTransition transition)
    {
        LastSceneTransition = transition;
        Entry = transition.Entry;
        SceneTransitions.Add(transition);
    }

    /// <summary>Creates an independent copy of this state.</summary>
    public ActorState Clone() => new()
    {
        Scene = Scene,
        Position = Position,
        Facing = Facing,
        Visible = Visible,
        MovementTarget = MovementTarget,
        IsActing = IsActing,
        Entry = Entry,
        LastSceneTransition = LastSceneTransition,
        SceneTransitions = [.. SceneTransitions],
        PursuitState = PursuitState?.Clone()
    };
}
