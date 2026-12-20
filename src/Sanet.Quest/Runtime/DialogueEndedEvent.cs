namespace Sanet.Quest;

/// <summary>Reports that a dialogue ended.</summary>
public sealed record DialogueEndedEvent(DialogueId Dialogue) : QuestEvent;
