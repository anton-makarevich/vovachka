using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual state of one localized scene text label.</summary>
public sealed record SceneLabelVisualState(
    string Text,
    SceneCoordinate Position,
    double Width,
    double Height);
