using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation;

/// <summary>Requests that the host present a scene transition.</summary>
/// <param name="From">Scene being left.</param>
/// <param name="To">Scene being entered.</param>
/// <param name="Spawn">Spawn point used in the target scene.</param>
/// <param name="Style">Transition style hint.</param>
/// <param name="Cause">Navigation cause.</param>
public sealed record SceneTransitionHostCue(
    SceneId From,
    SceneId To,
    SpawnId Spawn,
    SceneTransitionStyle Style,
    SceneNavigationCause Cause) : HostCue;
