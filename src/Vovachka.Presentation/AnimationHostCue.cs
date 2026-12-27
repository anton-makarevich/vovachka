using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation;

/// <summary>Requests that the host play an animation cue.</summary>
/// <param name="Cue">Animation cue identifier.</param>
/// <param name="Actor">Optional actor the animation belongs to.</param>
public sealed record AnimationHostCue(AnimationCueId Cue, ActorId? Actor = null) : HostCue;
