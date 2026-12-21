namespace Sanet.Quest;

/// <summary>Reports that a dialogue started.</summary>
public sealed record StartDialogueEvent(DialogueId Dialogue) : QuestEvent;
