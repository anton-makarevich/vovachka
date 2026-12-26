namespace Sanet.Quest;

/// <summary>Snapshot representation of one actor.</summary>
public sealed record SaveActor(
    ActorId Actor,
    SceneId Scene,
    ScenePoint Position,
    Facing Facing = Facing.Down,
    bool Visible = true,
    ScenePoint? MovementTarget = null,
    bool IsActing = false);
