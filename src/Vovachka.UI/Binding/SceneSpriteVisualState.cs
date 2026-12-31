using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual state of one scene sprite or overlay.</summary>
public sealed record SceneSpriteVisualState(
    string AssetKey,
    SceneCoordinate Position,
    double Width,
    double Height,
    bool AboveActors = false,
    IReadOnlyList<string?>? FrameKeys = null,
    TimeSpan? FrameDuration = null);
