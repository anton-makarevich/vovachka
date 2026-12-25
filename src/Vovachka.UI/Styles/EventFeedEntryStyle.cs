namespace Sanet.Vovachka.UI.Styles;

/// <summary>Colors and border for one inline side-rail event feed entry card.</summary>
public sealed record EventFeedEntryStyle(UiColor Fill, UiColor Border, float BorderThickness)
{
    /// <summary>Style for older, non-highlighted feed entries.</summary>
    public static EventFeedEntryStyle Normal { get; } =
        new(UiPalette.ButtonBackground, UiPalette.PanelBorder, 1f);

    /// <summary>Style for the newest highlighted feed entry.</summary>
    public static EventFeedEntryStyle Newest { get; } =
        new(UiPalette.ButtonActive, UiPalette.Accent, 1f);

    /// <summary>Returns the style for the supplied newest-entry flag.</summary>
    public static EventFeedEntryStyle For(bool isNewest) => isNewest ? Newest : Normal;
}
