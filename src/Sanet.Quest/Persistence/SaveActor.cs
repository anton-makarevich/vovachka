using Sanet.Quest.Core;
using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Snapshot representation of one actor.</summary>
public sealed record SaveActor(
    ActorId Actor,
    SceneId Scene,
    ScenePoint Position,
    Facing Facing = Facing.Down,
    bool Visible = true,
    ScenePoint? MovementTarget = null,
    bool IsActing = false,
    SceneTransition? LastSceneTransition = null,
    SceneEntry? Entry = null,
    PursuitState? PursuitState = null,
    IReadOnlyList<SceneTransition>? SceneTransitions = null);
