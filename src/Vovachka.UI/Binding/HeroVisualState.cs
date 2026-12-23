using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual state of the hero for the current scene.</summary>
public sealed record HeroVisualState(
    SceneCoordinate Position,
    string FacingKey,
    string AnimationKey,
    IReadOnlyList<string> FrameKeys,
    bool IsVisible,
    bool IsMoving);
