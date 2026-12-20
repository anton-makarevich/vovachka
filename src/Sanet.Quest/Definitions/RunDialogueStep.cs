namespace Sanet.Quest;

/// <summary>Runs a dialogue and waits until it ends.</summary>
public sealed record RunDialogueStep(DialogueId Dialogue) : SequenceStep;
