using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual state of one visible non-hero actor in the current scene.</summary>
public sealed record SceneActorVisualState(
    string ActorKey,
    SceneCoordinate Position,
    string AnimationKey,
    IReadOnlyList<string> FrameKeys,
    double FrameWidth,
    double FrameHeight,
    double FootAnchorRatio,
    bool IsMoving);
