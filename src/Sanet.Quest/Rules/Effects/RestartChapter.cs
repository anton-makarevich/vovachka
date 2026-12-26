namespace Sanet.Quest.Rules.Effects;

/// <summary>Restores the chapter-start checkpoint.</summary>
public sealed record RestartChapter : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Chapters.RestartChapter(context.EventBuffer);
}
