using Sanet.Quest.Core;
using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Maps actor runtime state to and from snapshot records.</summary>
internal static class SaveActorMapper
{
    internal static SaveActor ToSave(ActorId id, ActorState state) =>
        new(
            id,
            state.Scene,
            state.Position,
            state.Facing,
            state.Visible,
            state.MovementTarget,
            state.IsActing,
            state.LastSceneTransition,
            state.Entry,
            state.PursuitState?.Clone(),
            [.. state.SceneTransitions]);

    internal static ActorState ToState(SaveActor save) => new()
    {
        Scene = save.Scene,
        Position = save.Position,
        Facing = save.Facing,
        Visible = save.Visible,
        MovementTarget = save.MovementTarget,
        IsActing = save.IsActing,
        LastSceneTransition = save.LastSceneTransition,
        Entry = save.Entry,
        SceneTransitions = save.SceneTransitions is null ? [] : [.. save.SceneTransitions],
        PursuitState = save.PursuitState?.Clone()
    };
}
