namespace Sanet.Quest;

/// <summary>Reports that an actor was placed in a scene.</summary>
public sealed record PlaceActorEvent(
    ActorId Actor,
    SceneId Scene,
    ScenePoint Point,
    Facing? Facing = null) : QuestEvent;
