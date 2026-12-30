using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Requests presentation to show dialogue choices with an optional question prompt.</summary>
public sealed record ShowChoicesEvent(
    IReadOnlyList<ChoiceOption> Options,
    TextKey? Text = null,
    TextKey? Speaker = null) : QuestEvent;
