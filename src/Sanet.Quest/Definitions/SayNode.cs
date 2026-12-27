using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Shows a line of dialogue and optionally advances to another node.</summary>
/// <param name="ContinueText">Optional localized label for the button that continues past this line.</param>
public sealed record SayNode(
    string Id,
    TextKey Text,
    TextKey? Speaker = null,
    string? Next = null,
    TextKey? ContinueText = null) : DialogueNode(Id);
