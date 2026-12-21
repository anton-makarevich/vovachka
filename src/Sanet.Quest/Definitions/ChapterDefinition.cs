namespace Sanet.Quest;

/// <summary>Describes a story chapter's start scene and transition data.</summary>
public sealed record ChapterDefinition(
    ChapterId Id,
    SceneId StartScene,
    IReadOnlyList<IQuestEffect>? StartEffects = null,
    IQuestCondition? CompletionCondition = null,
    ChapterId? NextChapter = null,
    SpawnId? StartSpawn = null);
