using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Sets whether an actor is in a scripted acting pose.</summary>
public sealed record SetActorActing(ActorId Actor, bool Acting) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        if (!context.State.Actors.TryGetValue(Actor, out var state))
        {
            return;
        }

        state.IsActing = Acting;
    }
}
