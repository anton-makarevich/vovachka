using Sanet.Quest.Core;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Emits a stop-looping-sound event for one cue, or all cues when no cue is specified.</summary>
public sealed record StopSound(AudioCueId? Cue = null) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.Emit(new StopSoundEvent(Cue));
}
