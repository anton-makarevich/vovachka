namespace Sanet.Quest.Definitions;

/// <summary>Presents a set of dialogue choices.</summary>
public sealed record ChoiceNode(
    string Id,
    IReadOnlyList<DialogueChoice> Options) : DialogueNode(Id);
