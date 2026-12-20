namespace Sanet.Quest;

/// <summary>Places an actor in a scene at a point.</summary>
public sealed record PlaceActorStep(
    ActorId Actor,
    SceneId Scene,
    ScenePoint Point,
    Facing? Facing = null,
    bool? Visible = null) : SequenceStep;
