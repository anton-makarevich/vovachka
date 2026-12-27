using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Starts a chapter.</summary>
public sealed record StartChapter(ChapterId Chapter) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Chapters.StartChapter(Chapter, context.EventBuffer);
}
