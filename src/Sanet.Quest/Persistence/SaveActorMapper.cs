namespace Sanet.Quest;

/// <summary>Maps actor runtime state to and from snapshot records.</summary>
internal static class SaveActorMapper
{
    internal static SaveActor ToSave(ActorId id, ActorState state) =>
        new(id, state.Scene, state.Position, state.Facing, state.Visible, state.MovementTarget);

    internal static ActorState ToState(SaveActor save) => new()
    {
        Scene = save.Scene,
        Position = save.Position,
        Facing = save.Facing,
        Visible = save.Visible,
        MovementTarget = save.MovementTarget
    };
}
