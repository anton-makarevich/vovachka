namespace Sanet.Quest;

/// <summary>Requests the host to play an audio cue.</summary>
public sealed record PlaySoundEvent(AudioCueId Cue, bool Loop = false) : QuestEvent;
