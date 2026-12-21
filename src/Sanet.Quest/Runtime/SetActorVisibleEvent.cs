namespace Sanet.Quest;

/// <summary>Reports that an actor's visibility changed.</summary>
public sealed record SetActorVisibleEvent(ActorId Actor, bool Visible) : QuestEvent;
