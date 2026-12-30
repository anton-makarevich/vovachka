using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation;

/// <summary>Host cue requesting one looping sound cue to stop, or all looping cues when no cue is specified.</summary>
public sealed record StopSoundHostCue(AudioCueId? Cue = null) : HostCue;
