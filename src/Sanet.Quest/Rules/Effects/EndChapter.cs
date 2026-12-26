namespace Sanet.Quest.Rules.Effects;

/// <summary>Ends the current chapter.</summary>
public sealed record EndChapter : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Chapters.EndChapter(context.EventBuffer);
}
