using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum inventory overlay with item list, selection state, and tool controls.</summary>
public sealed class InventoryOverlay : IInventoryVisual
{
    private readonly Panel _root;
    private readonly Label _titleLabel;
    private readonly Button _closeButton;
    private readonly Button _clearToolButton;
    private readonly StackPanel _itemsPanel;
    private readonly List<StackPanel> _itemRows = [];
    private InventoryLabels _labels = new(string.Empty, string.Empty, string.Empty, string.Empty);

    /// <summary>Creates the Gum inventory overlay controls.</summary>
    public InventoryOverlay()
    {
        _root = new OverlayPanel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.OverlayHeight,
            IsVisible = false
        };
        _root.Anchor(Anchor.Center);
        _titleLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - 160,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight
        };
        _root.AddChild(_titleLabel);
        _closeButton = new Button
        {
            X = UiStyles.OverlayWidth - 120,
            Y = UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = 104,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _closeButton.Click += (_, _) => CloseClicked?.Invoke();
        _root.AddChild(_closeButton);
        _clearToolButton = new Button
        {
            X = UiStyles.OverlayWidth - 180,
            Y = UiStyles.OverlayPadding + UiStyles.ControlHeight + UiStyles.Spacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = 164,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _clearToolButton.Click += (_, _) => ClearToolClicked?.Invoke();
        _root.AddChild(_clearToolButton);
        _itemsPanel = new StackPanel
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + UiStyles.LabelHeight + (UiStyles.ControlHeight * 2) + (UiStyles.Spacing * 2),
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.OverlayHeight - (UiStyles.OverlayPadding * 2) - UiStyles.LabelHeight - (UiStyles.ControlHeight * 2) - (UiStyles.Spacing * 2),
            Orientation = Orientation.Vertical,
            Spacing = UiStyles.Spacing
        };
        _root.AddChild(_itemsPanel);
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <inheritdoc />
    public event Action<string>? ItemClicked;

    /// <inheritdoc />
    public event Action<string>? ItemInteracted;

    /// <inheritdoc />
    public event Action? ClearToolClicked;

    /// <inheritdoc />
    public event Action? CloseClicked;

    /// <inheritdoc />
    public void SetVisible(bool visible) => _root.IsVisible = visible;

    /// <inheritdoc />
    public void SetItems(IReadOnlyList<InventoryItemVisualState> items)
    {
        foreach (var row in _itemRows)
        {
            _itemsPanel.RemoveChild(row);
        }

        _itemRows.Clear();
        foreach (var item in items)
        {
            var row = BuildItemRow(item);
            _itemRows.Add(row);
            _itemsPanel.AddChild(row);
        }
    }

    /// <inheritdoc />
    public void SetHasItems(bool hasItems) => _itemsPanel.IsVisible = hasItems;

    /// <inheritdoc />
    public void SetLabels(InventoryLabels labels)
    {
        _labels = labels;
        _titleLabel.Text = labels.Title;
        _closeButton.Text = labels.Close;
        _clearToolButton.Text = labels.ClearTool;
    }

    private StackPanel BuildItemRow(InventoryItemVisualState item)
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = UiStyles.Spacing,
            HeightUnits = DimensionUnitType.Absolute,
            Height = 48
        };
        var icon = new Image
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = 32,
            HeightUnits = DimensionUnitType.Absolute,
            Height = 32,
            Source = item.IconKey ?? string.Empty
        };
        var itemId = item.Id;
        var interactButton = new Button
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = 180,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight,
            Text = item.Name
        };
        interactButton.Click += (_, _) => ItemInteracted?.Invoke(itemId);
        var selectButton = new ToggleButton
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = 100,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight,
            Text = _labels.SelectTool,
            IsChecked = item.IsActiveTool
        };
        var wasActiveTool = item.IsActiveTool;
        selectButton.Click += (_, _) =>
        {
            ItemClicked?.Invoke(itemId);
            if (_itemRows.Contains(row))
            {
                selectButton.IsChecked = wasActiveTool;
            }
        };
        var description = new Label
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = 258,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight,
            Text = item.Description
        };
        row.AddChild(icon);
        row.AddChild(interactButton);
        row.AddChild(selectButton);
        row.AddChild(description);
        return row;
    }
}
