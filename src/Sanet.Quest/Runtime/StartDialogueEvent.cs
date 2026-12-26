using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Reports that a dialogue started.</summary>
public sealed record StartDialogueEvent(DialogueId Dialogue) : QuestEvent;
