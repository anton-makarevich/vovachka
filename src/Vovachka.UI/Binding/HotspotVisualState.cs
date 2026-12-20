using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual state of one scene hotspot region.</summary>
public sealed record HotspotVisualState(
    string Id,
    string? Name,
    bool IsVisible,
    bool IsEnabled,
    bool IsClickable,
    int Priority,
    IReadOnlyList<SceneCoordinate> ShapePoints);
