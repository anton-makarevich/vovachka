namespace Sanet.Quest;

/// <summary>Describes behaviour that runs when entering or leaving a scene.</summary>
public sealed record SceneEventDefinition(
    SceneEventId Id,
    SceneEventKind Kind,
    IReadOnlyList<IQuestCondition>? Conditions = null,
    IReadOnlyList<IQuestEffect>? Effects = null,
    SequenceId? Sequence = null);
