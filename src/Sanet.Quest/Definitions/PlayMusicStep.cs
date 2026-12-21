namespace Sanet.Quest;

/// <summary>Emits a music cue event.</summary>
public sealed record PlayMusicStep(AudioCueId Cue) : SequenceStep;
