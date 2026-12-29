using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using RenderingLibrary.Graphics;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>
/// Toggle button tile that renders an optional icon above a centered label inside the same
/// actionable control. The icon and label are non-interactive children of the button.
/// </summary>
public sealed class IconTileButton : ToggleButton
{
    private readonly Image _icon;
    private readonly Label _label;
    private readonly GraphicalUiElement? _defaultTextInstance;
    private readonly float _height;

    /// <summary>Creates a tile button with absolute width and height.</summary>
    public IconTileButton(float width, float height)
    {
        _height = height;
        WidthUnits = DimensionUnitType.Absolute;
        Width = width;
        HeightUnits = DimensionUnitType.Absolute;
        Height = height;

        var contentTop = (height - UiStyles.TileContentHeight) / 2f;
        _icon = new Image
        {
            X = (width - UiStyles.TileIconSize) / 2f,
            Y = contentTop,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.TileIconSize,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.TileIconSize,
            IsVisible = false
        };
        _icon.Visual.HasEvents = false;
        _label = new Label
        {
            X = UiStyles.TileLabelHorizontalPadding,
            Y = (_height - UiStyles.TileLabelHeight) / 2f,
            WidthUnits = DimensionUnitType.Absolute,
            Width = width - (UiStyles.TileLabelHorizontalPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.TileLabelHeight
        };
        _label.Visual.HasEvents = false;
        _label.Visual.Wrap = true;
        ApplyTextStyle(_label);
        _defaultTextInstance = GetVisual("TextInstance");
        AddChild(_icon);
        AddChild(_label);
    }

    /// <summary>Current icon asset key, or null when no icon is displayed.</summary>
    public string? IconKey { get; private set; }

    /// <summary>Sets or clears the optional icon asset key.</summary>
    public void SetIcon(string? iconKey)
    {
        var hasIcon = !string.IsNullOrWhiteSpace(iconKey);
        var resolvedIconKey = hasIcon ? iconKey : null;
        IconKey = resolvedIconKey;
        if (resolvedIconKey is not null)
        {
            _icon.Source = resolvedIconKey;
        }

        _icon.IsVisible = hasIcon;
        _label.Y = hasIcon
            ? ((_height - UiStyles.TileContentHeight) / 2f) + UiStyles.TileIconSize + UiStyles.TileIconLabelSpacing
            : (_height - UiStyles.TileLabelHeight) / 2f;
    }

    /// <summary>Sets the visible label and the control text.</summary>
    public void SetText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        _label.Text = text;
        Text = text;
        if (_defaultTextInstance is not null)
        {
            _defaultTextInstance.Visible = false;
        }
    }

    /// <summary>Sets the optional icon asset key and the label text.</summary>
    public void SetContent(string? iconKey, string text)
    {
        SetIcon(iconKey);
        SetText(text);
    }

    private static void ApplyTextStyle(Label label)
    {
        if (label.TextComponent is not { } textComponent)
        {
            return;
        }

        if (textComponent.TryGetProperty("FontSize", out _))
        {
            textComponent.SetProperty("FontSize", (int)UiStyles.SmallFontSize);
        }

        if (textComponent.TryGetProperty("HorizontalAlignment", out _))
        {
            textComponent.SetProperty("HorizontalAlignment", HorizontalAlignment.Center);
        }

        if (textComponent.TryGetProperty("VerticalAlignment", out _))
        {
            textComponent.SetProperty("VerticalAlignment", VerticalAlignment.Center);
        }
    }
}
