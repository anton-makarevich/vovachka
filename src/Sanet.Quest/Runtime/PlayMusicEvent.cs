namespace Sanet.Quest;

/// <summary>Requests the host to start playing music.</summary>
public sealed record PlayMusicEvent(AudioCueId Cue) : QuestEvent;
