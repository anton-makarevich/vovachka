namespace Sanet.Quest;

/// <summary>Terminates a dialogue graph.</summary>
public sealed record EndNode(string Id) : DialogueNode(Id);
