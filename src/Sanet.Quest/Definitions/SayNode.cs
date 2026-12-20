namespace Sanet.Quest;

/// <summary>Shows a line of dialogue and optionally advances to another node.</summary>
public sealed record SayNode(
    string Id,
    TextKey Text,
    TextKey? Speaker = null,
    string? Next = null) : DialogueNode(Id);
