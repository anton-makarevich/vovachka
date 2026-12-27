using Sanet.Quest.Core;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Emits an animation cue event.</summary>
public sealed record PlayAnimation(AnimationCueId Cue, ActorId? Actor = null) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.Emit(new PlayAnimationEvent(Cue, Actor));
}
