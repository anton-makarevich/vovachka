namespace Sanet.Quest;

/// <summary>Moves an actor to a scene point.</summary>
public sealed record MoveActorStep(ActorId Actor, ScenePoint Target) : SequenceStep;
