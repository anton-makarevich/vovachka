namespace Sanet.Quest;

/// <summary>Reports that an actor arrived at a movement target.</summary>
public sealed record ActorArrivedEvent(ActorId Actor, ScenePoint Point) : QuestEvent;
