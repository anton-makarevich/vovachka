namespace Sanet.Quest;

/// <summary>Applies effects and continues dialogue flow.</summary>
public sealed record EffectsNode(
    string Id,
    IReadOnlyList<IQuestEffect> Effects,
    string? Next = null) : DialogueNode(Id);
