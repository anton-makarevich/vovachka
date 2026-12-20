namespace Sanet.Quest;

/// <summary>Places an actor at a scene position when a scene starts.</summary>
public sealed record ActorPlacementDefinition(
    ActorId Actor,
    SpawnId? Spawn = null,
    ScenePoint? Position = null,
    Facing Facing = Facing.Down,
    bool Visible = true);
