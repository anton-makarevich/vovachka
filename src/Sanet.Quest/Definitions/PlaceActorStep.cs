using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Places an actor in a scene at a point.</summary>
public sealed record PlaceActorStep(
    ActorId Actor,
    SceneId Scene,
    ScenePoint Point,
    Facing? Facing = null,
    bool? Visible = null,
    SceneEdge? EntryEdge = null) : SequenceStep;
