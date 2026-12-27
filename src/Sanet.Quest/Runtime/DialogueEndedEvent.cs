using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Reports that a dialogue ended.</summary>
public sealed record DialogueEndedEvent(DialogueId Dialogue) : QuestEvent;
