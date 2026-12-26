using Sanet.Quest.Core;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Changes an actor's visibility.</summary>
public sealed record SetActorVisible(ActorId Actor, bool Visible) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        if (!context.State.Actors.TryGetValue(Actor, out var state))
        {
            return;
        }

        state.Visible = Visible;
        context.Emit(new SetActorVisibleEvent(Actor, Visible));
    }
}
