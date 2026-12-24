namespace Sanet.Vovachka.UI.Styles;

/// <summary>Shared colors and border thickness for opaque modal overlay panels.</summary>
public sealed record OverlayPanelStyle(UiColor Fill, UiColor Border, float BorderThickness)
{
    /// <summary>Default modal overlay panel style derived from <see cref="UiPalette"/>.</summary>
    public static OverlayPanelStyle Default { get; } =
        new(UiPalette.PanelBackground, UiPalette.PanelBorder, 1f);
}
