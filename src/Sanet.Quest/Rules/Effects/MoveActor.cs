using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Starts moving an actor to a scene point.</summary>
public sealed record MoveActor(ActorId Actor, ScenePoint Target) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Actors.MoveActor(Actor, Target, context.EventBuffer);
}
