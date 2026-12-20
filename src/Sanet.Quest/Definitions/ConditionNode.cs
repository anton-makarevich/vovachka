namespace Sanet.Quest;

/// <summary>Branches dialogue flow on a condition.</summary>
public sealed record ConditionNode(
    string Id,
    IQuestCondition Condition,
    string ThenNodeId,
    string ElseNodeId) : DialogueNode(Id);
