using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation;

/// <summary>Requests that the host start playing music.</summary>
/// <param name="Cue">Music cue identifier.</param>
public sealed record MusicHostCue(AudioCueId Cue) : HostCue;
