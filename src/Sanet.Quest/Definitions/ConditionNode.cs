using Sanet.Quest.Rules.Conditions;

namespace Sanet.Quest.Definitions;

/// <summary>Branches dialogue flow on a condition.</summary>
public sealed record ConditionNode(
    string Id,
    IQuestCondition Condition,
    string ThenNodeId,
    string ElseNodeId) : DialogueNode(Id);
