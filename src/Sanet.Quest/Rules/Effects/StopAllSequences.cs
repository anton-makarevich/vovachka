using Sanet.Quest.Runtime;

namespace Sanet.Quest.Rules.Effects;

/// <summary>
/// Stops every active sequence, clears active actor movement targets, and requests every looping
/// sound cue to stop.
/// </summary>
/// <remarks>
/// Applying this effect from inside a running sequence also cancels that sequence, because all
/// active sequences are cleared together. Content that must continue after the effect should
/// invoke it from a rule, dialogue effect, or another sequence.
/// </remarks>
public sealed record StopAllSequences : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        context.State.ActiveSequences.Clear();
        foreach (var actor in context.State.Actors.Values)
        {
            actor.MovementTarget = null;
        }

        context.Emit(new StopSoundEvent());
    }
}
