namespace Sanet.Quest;

/// <summary>Starts a chapter.</summary>
public sealed record StartChapterStep(ChapterId Chapter) : SequenceStep;
