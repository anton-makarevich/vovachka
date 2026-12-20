namespace Sanet.Quest;

/// <summary>One selectable option in a choice node.</summary>
public sealed record DialogueChoice(
    string Id,
    TextKey Text,
    IReadOnlyList<IQuestCondition>? Conditions = null,
    IReadOnlyList<IQuestEffect>? Effects = null,
    string? Next = null);
