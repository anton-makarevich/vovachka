namespace Sanet.Quest;

/// <summary>Succeeds when the current chapter equals the expected chapter.</summary>
public sealed record ChapterIs(ChapterId Chapter) : IQuestCondition
{
    /// <inheritdoc />
    public bool Evaluate(QuestConditionContext context) => context.State.Chapter == Chapter;
}
