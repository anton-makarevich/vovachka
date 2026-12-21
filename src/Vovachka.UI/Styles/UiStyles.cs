namespace Sanet.Vovachka.UI.Styles;

/// <summary>Sizing, spacing, and typography constants for the Stage 1 Gum UI.</summary>
public static class UiStyles
{
    /// <summary>Legacy 4:3 scene design width.</summary>
    public const float DesignWidth = 800;

    /// <summary>Legacy 4:3 scene design height.</summary>
    public const float DesignHeight = 600;

    /// <summary>Total shell design height including the docked toolbar below the scene.</summary>
    public const float ShellHeight = DesignHeight + ToolbarHeight;

    /// <summary>Toolbar height docked below the scene.</summary>
    public const float ToolbarHeight = 64;

    /// <summary>Default overlay width.</summary>
    public const float OverlayWidth = 620;

    /// <summary>Default overlay height.</summary>
    public const float OverlayHeight = 440;

    /// <summary>Default control height.</summary>
    public const float ControlHeight = 34;

    /// <summary>Default label height.</summary>
    public const float LabelHeight = 24;

    /// <summary>Spacing between controls in a stack.</summary>
    public const float Spacing = 6;

    /// <summary>Overlay inner padding.</summary>
    public const float OverlayPadding = 16;

    /// <summary>Default font size in Gum units.</summary>
    public const float DefaultFontSize = 16;

    /// <summary>Title font size in Gum units.</summary>
    public const float TitleFontSize = 24;

    /// <summary>Small metadata font size in Gum units.</summary>
    public const float SmallFontSize = 12;
}
