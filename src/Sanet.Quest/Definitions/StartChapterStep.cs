using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Starts a chapter.</summary>
public sealed record StartChapterStep(ChapterId Chapter) : SequenceStep;
