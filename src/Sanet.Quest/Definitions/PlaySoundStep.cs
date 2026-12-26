using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Emits an audio cue event.</summary>
public sealed record PlaySoundStep(AudioCueId Cue, bool Loop = false) : SequenceStep;
