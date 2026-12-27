using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Runs a dialogue and waits until it ends.</summary>
public sealed record RunDialogueStep(DialogueId Dialogue) : SequenceStep;
