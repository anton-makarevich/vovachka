using Gum.Forms.Controls;
using Gum.Wireframe;
using RenderingLibrary.Graphics;

namespace Sanet.Vovachka.UI.Styles;

/// <summary>Sizing, spacing, and typography constants for the widescreen Gum UI.</summary>
public static class UiStyles
{
    internal static void ApplyCharacterOrder(Panel layer, IReadOnlyList<Image> ordered)
    {
        var children = layer.Visual.Children;
        for (var targetIndex = 0; targetIndex < ordered.Count; targetIndex++)
        {
            var currentIndex = children.IndexOf(ordered[targetIndex].Visual);
            if (currentIndex >= 0 && currentIndex != targetIndex)
            {
                children.Move(currentIndex, targetIndex);
            }
        }
    }

    internal static void ApplySceneLabelStyle(Label label)
    {
        if (label.TextComponent is not { } textComponent)
        {
            return;
        }

        textComponent.SetProperty("Red", (int)UiPalette.SceneLabelText.R);
        textComponent.SetProperty("Green", (int)UiPalette.SceneLabelText.G);
        textComponent.SetProperty("Blue", (int)UiPalette.SceneLabelText.B);

        if (textComponent.TryGetProperty("HorizontalAlignment", out _))
        {
            textComponent.SetProperty("HorizontalAlignment", HorizontalAlignment.Center);
        }

        if (textComponent.TryGetProperty("VerticalAlignment", out _))
        {
            textComponent.SetProperty("VerticalAlignment", VerticalAlignment.Center);
        }
    }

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

    /// <summary>Glyph used by compact modal close buttons.</summary>
    public const string CloseSymbol = "×";

    /// <summary>Default label height.</summary>
    public const float LabelHeight = 24;

    /// <summary>Spacing between controls in a stack.</summary>
    public const float Spacing = 6;

    /// <summary>Overlay inner padding.</summary>
    public const float OverlayPadding = 16;

    /// <summary>Inner padding of the toolbox side rail.</summary>
    public const float SideRailPadding = 12;

    /// <summary>Usable width inside the side rail after horizontal padding.</summary>
    public const float SideRailContentWidth = SideRailWidth - (SideRailPadding * 2);

    /// <summary>Spacing between toolbar groups in the side rail.</summary>
    public const float SideRailSpacing = 12;

    /// <summary>Size of an icon in an item tile, shared by side-rail and inventory tiles.</summary>
    public const float TileIconSize = 48;

    /// <summary>Spacing between a tile icon and its label.</summary>
    public const float TileIconLabelSpacing = 4;

    /// <summary>Height reserved for the label underneath a tile icon.</summary>
    public const float TileLabelHeight = 28;

    /// <summary>Horizontal inset of a tile label from the tile edges.</summary>
    public const float TileLabelHorizontalPadding = 2;

    /// <summary>Combined vertical extent of a tile icon and label.</summary>
    public const float TileContentHeight = TileIconSize + TileIconLabelSpacing + TileLabelHeight;

    /// <summary>Number of side-rail tile columns.</summary>
    public const int SideRailTileColumns = 2;

    /// <summary>Width of one side-rail tile.</summary>
    public const float SideRailTileWidth = (SideRailContentWidth - Spacing) / SideRailTileColumns;

    /// <summary>Width of a side-rail tile that spans both columns.</summary>
    public const float SideRailWideTileWidth = (SideRailTileWidth * SideRailTileColumns) + Spacing;

    /// <summary>Height of one side-rail tile.</summary>
    public const float SideRailTileHeight = 86;

    /// <summary>Width of one inventory grid tile.</summary>
    public const float InventoryTileWidth = 96;

    /// <summary>Height of one inventory grid tile.</summary>
    public const float InventoryTileHeight = 96;

    /// <summary>Height of an inventory overlay action tile.</summary>
    public const float InventoryActionTileHeight = 86;

    /// <summary>Height of the side-rail score display.</summary>
    public const float ScoreHeight = 28;

    /// <summary>Default font size in Gum units.</summary>
    public const float DefaultFontSize = 16;

    /// <summary>Title font size in Gum units.</summary>
    public const float TitleFontSize = 24;

    /// <summary>Small metadata font size in Gum units.</summary>
    public const float SmallFontSize = 12;

    /// <summary>Vertical spacing between event feed entry cards.</summary>
    public const float EventFeedEntrySpacing = 6;

    /// <summary>Inner padding of an event feed entry card.</summary>
    public const float EventFeedEntryPadding = 6;
}
