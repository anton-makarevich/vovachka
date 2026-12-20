namespace Sanet.Quest;

/// <summary>Starts a chapter.</summary>
public sealed record StartChapter(ChapterId Chapter) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Chapters.StartChapter(Chapter, context.EventBuffer);
}
