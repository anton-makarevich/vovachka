using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation;

/// <summary>Requests that the host play a sound effect.</summary>
/// <param name="Cue">Audio cue identifier.</param>
/// <param name="Loop">Whether the sound should loop.</param>
public sealed record SoundHostCue(AudioCueId Cue, bool Loop) : HostCue;
