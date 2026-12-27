using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Emits a music cue event.</summary>
public sealed record PlayMusicStep(AudioCueId Cue) : SequenceStep;
