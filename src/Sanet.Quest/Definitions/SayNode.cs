using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Shows a line of dialogue and optionally advances to another node.</summary>
/// <param name="ContinueText">Optional localized label for the button that continues past this line.</param>
/// <param name="CloseOnContinue">Whether the continue action is presented as closing a read-only message.</param>
public sealed record SayNode(
    string Id,
    TextKey Text,
    TextKey? Speaker = null,
    string? Next = null,
    TextKey? ContinueText = null,
    bool CloseOnContinue = false) : DialogueNode(Id);
