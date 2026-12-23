namespace Sanet.Vovachka.UI.Binding;

/// <summary>Pointer position inside the scene viewport, in view-space units.</summary>
public readonly record struct ScenePointer(double X, double Y, double ViewportWidth, double ViewportHeight);
