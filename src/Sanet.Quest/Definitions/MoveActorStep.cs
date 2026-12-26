using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Moves an actor to a scene point.</summary>
public sealed record MoveActorStep(ActorId Actor, ScenePoint Target) : SequenceStep;
