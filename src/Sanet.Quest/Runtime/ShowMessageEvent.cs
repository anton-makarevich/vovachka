using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Requests presentation to show a message identified by text keys.</summary>
/// <param name="ContinueText">Optional localized label for the button that continues past a dialogue line.</param>
/// <param name="Arguments">Optional integer argument values captured when the message was emitted.</param>
/// <param name="CloseOnContinue">Whether the continue action is presented as closing a read-only message.</param>
/// <param name="FeedOnly">Whether the message is transient side-rail feedback and does not become a dialogue line.</param>
public sealed record ShowMessageEvent(
    TextKey Text,
    TextKey? Speaker = null,
    TextKey? ContinueText = null,
    IReadOnlyList<int>? Arguments = null,
    bool CloseOnContinue = false,
    bool FeedOnly = false) : QuestEvent;
