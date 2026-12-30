using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Requests the host to stop one looping sound cue, or all looping cues when no cue is specified.</summary>
public sealed record StopSoundEvent(AudioCueId? Cue = null) : QuestEvent;
