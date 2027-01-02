using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Places an actor directly at a scene point.</summary>
public sealed record PlaceActor(
    ActorId Actor,
    SceneId Scene,
    ScenePoint Point,
    Facing? Facing = null,
    SceneEdge? EntryEdge = null) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Actors.PlaceActor(Actor, Scene, Point, Facing, null, EntryEdge, context.EventBuffer);
}
