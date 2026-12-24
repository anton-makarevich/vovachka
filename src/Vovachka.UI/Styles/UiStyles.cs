namespace Sanet.Vovachka.UI.Styles;

/// <summary>Sizing, spacing, and typography constants for the widescreen Gum UI.</summary>
public static class UiStyles
{
    /// <summary>Logical scene content width in scene-space units; recovered source art is stretched into this extent.</summary>
    public const float SceneWidth = 1100;

    /// <summary>Logical scene content height in scene-space units; recovered source art is stretched into this extent.</summary>
    public const float SceneHeight = 800;

    /// <summary>Width of the left-hand scene viewport (matches the logical scene width).</summary>
    public const float SceneViewportWidth = SceneWidth;

    /// <summary>Height of the left-hand scene viewport (matches the logical scene height).</summary>
    public const float SceneViewportHeight = SceneHeight;

    /// <summary>Width of the right-hand toolbox/side rail.</summary>
    public const float SideRailWidth = 180;

    /// <summary>Widescreen shell design width derived from the scene viewport and side rail.</summary>
    public const float DesignWidth = SceneViewportWidth + SideRailWidth;

    /// <summary>Widescreen shell design height derived from the scene viewport height.</summary>
    public const float DesignHeight = SceneViewportHeight;

    /// <summary>Default overlay width.</summary>
    public const float OverlayWidth = 760;

    /// <summary>Default overlay height.</summary>
    public const float OverlayHeight = 540;

    /// <summary>Default control height.</summary>
    public const float ControlHeight = 34;

    /// <summary>Default label height.</summary>
    public const float LabelHeight = 24;

    /// <summary>Spacing between controls in a stack.</summary>
    public const float Spacing = 6;

    /// <summary>Overlay inner padding.</summary>
    public const float OverlayPadding = 16;

    /// <summary>Inner padding of the toolbox side rail.</summary>
    public const float SideRailPadding = 12;

    /// <summary>Spacing between toolbar groups in the side rail.</summary>
    public const float SideRailSpacing = 12;

    /// <summary>Default font size in Gum units.</summary>
    public const float DefaultFontSize = 16;

    /// <summary>Title font size in Gum units.</summary>
    public const float TitleFontSize = 24;

    /// <summary>Small metadata font size in Gum units.</summary>
    public const float SmallFontSize = 12;
}
