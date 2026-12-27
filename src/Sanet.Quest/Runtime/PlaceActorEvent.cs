using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Reports that an actor was placed in a scene.</summary>
public sealed record PlaceActorEvent(
    ActorId Actor,
    SceneId Scene,
    ScenePoint Point,
    Facing? Facing = null) : QuestEvent;
