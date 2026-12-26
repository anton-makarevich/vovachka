using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Starts a deterministic sequence.</summary>
public sealed record StartSequence(SequenceId Sequence) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Flow.StartSequence(Sequence, context.EventBuffer);
}
