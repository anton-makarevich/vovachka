namespace Sanet.Quest;

/// <summary>Starts a dialogue.</summary>
public sealed record StartDialogue(DialogueId Dialogue) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Flow.StartDialogue(Dialogue, context.EventBuffer);
}
