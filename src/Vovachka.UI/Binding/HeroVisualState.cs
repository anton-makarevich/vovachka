using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual state of the hero for the current scene.</summary>
public sealed record HeroVisualState(
    SceneCoordinate Position,
    string FacingKey,
    string AnimationKey,
    bool IsVisible,
    bool IsMoving);
