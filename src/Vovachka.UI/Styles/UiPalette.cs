namespace Sanet.Vovachka.UI.Styles;

/// <summary>Color palette for the widescreen scene presentation and overlays.</summary>
public static class UiPalette
{
    /// <summary>Panel background color.</summary>
    public static readonly UiColor PanelBackground = new(30, 26, 22);

    /// <summary>Panel border and separator color.</summary>
    public static readonly UiColor PanelBorder = new(120, 104, 78);

    /// <summary>Primary text color.</summary>
    public static readonly UiColor Text = new(238, 229, 207);

    /// <summary>Secondary text color.</summary>
    public static readonly UiColor MutedText = new(180, 168, 144);

    /// <summary>Text color for labels painted onto light scene backgrounds.</summary>
    public static readonly UiColor SceneLabelText = new(24, 20, 16);

    /// <summary>Accent color for active verbs and selections.</summary>
    public static readonly UiColor Accent = new(214, 164, 62);

    /// <summary>Button background color.</summary>
    public static readonly UiColor ButtonBackground = new(64, 55, 44);

    /// <summary>Active button or toggle color.</summary>
    public static readonly UiColor ButtonActive = new(150, 112, 40);

    /// <summary>Error message color.</summary>
    public static readonly UiColor Error = new(220, 98, 84);

    /// <summary>Disabled control color.</summary>
    public static readonly UiColor Disabled = new(112, 104, 94);
}
