using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Requests presentation to show a message identified by text keys.</summary>
/// <param name="ContinueText">Optional localized label for the button that continues past a dialogue line.</param>
/// <param name="Arguments">Optional integer argument values captured when the message was emitted.</param>
public sealed record ShowMessageEvent(
    TextKey Text,
    TextKey? Speaker = null,
    TextKey? ContinueText = null,
    IReadOnlyList<int>? Arguments = null) : QuestEvent;
