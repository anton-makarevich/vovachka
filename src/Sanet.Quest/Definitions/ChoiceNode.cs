using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Presents a dialogue question with a set of dialogue choices.</summary>
/// <param name="Id">Dialogue node id.</param>
/// <param name="Options">Selectable options.</param>
/// <param name="Text">Optional question text shown above the options.</param>
/// <param name="Speaker">Optional question speaker key.</param>
public sealed record ChoiceNode(
    string Id,
    IReadOnlyList<DialogueChoice> Options,
    TextKey? Text = null,
    TextKey? Speaker = null) : DialogueNode(Id);
