using Sanet.Quest.Core;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Emits an audio cue event.</summary>
public sealed record PlaySound(AudioCueId Cue, bool Loop = false) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.Emit(new PlaySoundEvent(Cue, Loop));
}
