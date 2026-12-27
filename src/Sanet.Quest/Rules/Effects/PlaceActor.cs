using Sanet.Quest.Core;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Places an actor directly at a scene point.</summary>
public sealed record PlaceActor(
    ActorId Actor,
    SceneId Scene,
    ScenePoint Point,
    Facing? Facing = null) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        if (!context.State.Actors.TryGetValue(Actor, out var state))
        {
            return;
        }

        state.Scene = Scene;
        state.Position = Point;
        state.MovementTarget = null;
        if (Facing is not null)
        {
            state.Facing = Facing.Value;
        }

        context.Emit(new PlaceActorEvent(Actor, Scene, Point, Facing));
    }
}
