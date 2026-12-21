namespace Sanet.Quest;

/// <summary>Starts a deterministic sequence.</summary>
public sealed record StartSequence(SequenceId Sequence) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Flow.StartSequence(Sequence, context.EventBuffer);
}
