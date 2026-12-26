using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Describes a dialogue graph.</summary>
public sealed record DialogueDefinition(
    DialogueId Id,
    string EntryNodeId,
    IReadOnlyList<DialogueNode> Nodes);
