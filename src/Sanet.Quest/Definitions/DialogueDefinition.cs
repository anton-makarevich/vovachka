namespace Sanet.Quest;

/// <summary>Describes a dialogue graph.</summary>
public sealed record DialogueDefinition(
    DialogueId Id,
    string EntryNodeId,
    IReadOnlyList<DialogueNode> Nodes);
