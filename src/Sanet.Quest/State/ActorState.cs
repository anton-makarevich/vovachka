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

    /// <summary>Creates an independent copy of this state.</summary>
    public ActorState Clone() => new()
    {
        Scene = Scene,
        Position = Position,
        Facing = Facing,
        Visible = Visible,
        MovementTarget = MovementTarget,
        IsActing = IsActing
    };
}
