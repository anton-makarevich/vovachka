namespace Sanet.Quest;

/// <summary>Emits an audio cue event.</summary>
public sealed record PlaySoundStep(AudioCueId Cue, bool Loop = false) : SequenceStep;
