using Sanet.Quest.Core;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Definitions;

/// <summary>Describes a story chapter's start scene, transition data and optional chapter-level ambience.</summary>
public sealed record ChapterDefinition(
    ChapterId Id,
    SceneId StartScene,
    IReadOnlyList<IQuestEffect>? StartEffects = null,
    IQuestCondition? CompletionCondition = null,
    ChapterId? NextChapter = null,
    SpawnId? StartSpawn = null,
    AudioCueId? AmbienceCue = null);
