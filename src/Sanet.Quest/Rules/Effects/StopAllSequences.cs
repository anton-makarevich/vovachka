using Sanet.Quest.Runtime;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Stops every active sequence and requests every looping sound cue to stop.</summary>
public sealed record StopAllSequences : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        context.State.ActiveSequences.Clear();
        context.Emit(new StopSoundEvent());
    }
}
