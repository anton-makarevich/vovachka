namespace Sanet.Quest;

/// <summary>Reports that an actor started moving to a target.</summary>
public sealed record MoveActorEvent(ActorId Actor, ScenePoint Target) : QuestEvent;
