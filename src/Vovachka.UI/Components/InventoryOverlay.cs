using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum inventory overlay with an item icon grid, action buttons, and dedicated info area.</summary>
public sealed class InventoryOverlay : IInventoryVisual
{
    private const int GridColumns = 7;
    private const int GridVisibleRows = 2;
    private const float CellWidth = 96;
    private const float CellHeight = 96;
    private const float IconSize = 48;
    private const float ActionButtonWidth = 150;
    private const float GridHeight =
        (CellHeight * GridVisibleRows) + (UiStyles.Spacing * (GridVisibleRows - 1));
    private const float InfoAreaHeight = 180;

    private readonly Panel _root;
    private readonly Label _titleLabel;
    private readonly Button _closeButton;
    private readonly ToggleButton _selectModeButton;
    private readonly ToggleButton _lookModeButton;
    private readonly Button _clearToolButton;
    private readonly ScrollViewer _gridViewport;
    private readonly Label _infoNameLabel;
    private readonly Label _infoDescriptionLabel;
    private readonly List<StackPanel> _gridRows = [];
    private readonly List<ToggleButton> _itemButtons = [];
    private InventoryActionMode _mode = InventoryActionMode.Select;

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
            X = UiStyles.OverlayWidth - 136,
            Y = UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = 120,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _closeButton.Click += (_, _) => CloseClicked?.Invoke();
        _root.AddChild(_closeButton);
        _gridViewport = new ScrollViewer
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + UiStyles.LabelHeight + (UiStyles.Spacing * 2),
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = GridHeight,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden
        };
        _gridViewport.InnerPanel.StackSpacing = UiStyles.Spacing;
        _root.AddChild(_gridViewport);
        var infoY = UiStyles.OverlayPadding + UiStyles.LabelHeight + (UiStyles.Spacing * 2) + GridHeight + UiStyles.Spacing;
        _infoNameLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = infoY,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight
        };
        _root.AddChild(_infoNameLabel);
        _infoDescriptionLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = infoY + UiStyles.LabelHeight + (UiStyles.Spacing / 2),
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = InfoAreaHeight - UiStyles.LabelHeight
        };
        _infoDescriptionLabel.Visual.Wrap = true;
        _root.AddChild(_infoDescriptionLabel);
        const float actionsY = UiStyles.OverlayHeight - UiStyles.ControlHeight - UiStyles.OverlayPadding;
        const float actionStride = ActionButtonWidth + UiStyles.Spacing;
        _selectModeButton = CreateModeButton(UiStyles.OverlayPadding, actionsY);
        _selectModeButton.Click += (_, _) =>
        {
            SelectModeClicked?.Invoke();
            ApplyMode();
        };
        _root.AddChild(_selectModeButton);
        _lookModeButton = CreateModeButton(UiStyles.OverlayPadding + actionStride, actionsY);
        _lookModeButton.Click += (_, _) =>
        {
            LookModeClicked?.Invoke();
            ApplyMode();
        };
        _root.AddChild(_lookModeButton);
        _clearToolButton = new Button
        {
            X = UiStyles.OverlayPadding + (actionStride * 2),
            Y = actionsY,
            WidthUnits = DimensionUnitType.Absolute,
            Width = ActionButtonWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _clearToolButton.Click += (_, _) => ClearToolClicked?.Invoke();
        _root.AddChild(_clearToolButton);
        ApplyMode();
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <inheritdoc />
    public event Action<string>? ItemClicked;

    /// <inheritdoc />
    public event Action? SelectModeClicked;

    /// <inheritdoc />
    public event Action? LookModeClicked;

    /// <inheritdoc />
    public event Action? ClearToolClicked;

    /// <inheritdoc />
    public event Action? CloseClicked;

    /// <inheritdoc />
    public void SetVisible(bool visible) => _root.IsVisible = visible;

    /// <inheritdoc />
    public void SetItems(IReadOnlyList<InventoryItemVisualState> items)
    {
        foreach (var row in _gridRows)
        {
            _gridViewport.RemoveChild(row);
        }

        _gridRows.Clear();
        _itemButtons.Clear();
        for (var index = 0; index < items.Count; index += GridColumns)
        {
            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = UiStyles.Spacing,
                WidthUnits = DimensionUnitType.Absolute,
                Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
                HeightUnits = DimensionUnitType.Absolute,
                Height = CellHeight
            };
            var end = Math.Min(index + GridColumns, items.Count);
            for (var column = index; column < end; column++)
            {
                row.AddChild(BuildItemCell(items[column]));
            }

            _gridRows.Add(row);
            _gridViewport.AddChild(row);
        }
    }

    /// <inheritdoc />
    public void SetHasItems(bool hasItems) => _gridViewport.IsVisible = hasItems;

    /// <inheritdoc />
    public void SetLabels(InventoryLabels labels)
    {
        _titleLabel.Text = labels.Title;
        _closeButton.Text = labels.Close;
        _selectModeButton.Text = labels.SelectTool;
        _lookModeButton.Text = labels.Look;
        _clearToolButton.Text = labels.ClearTool;
    }

    /// <inheritdoc />
    public void SetMode(InventoryActionMode mode)
    {
        _mode = mode;
        ApplyMode();
    }

    /// <inheritdoc />
    public void SetInfo(string? itemName, string? description)
    {
        var hasInfo = !string.IsNullOrEmpty(itemName) || !string.IsNullOrEmpty(description);
        _infoNameLabel.Text = itemName ?? string.Empty;
        _infoDescriptionLabel.Text = description ?? string.Empty;
        _infoNameLabel.IsVisible = hasInfo;
        _infoDescriptionLabel.IsVisible = hasInfo;
    }

    private static ToggleButton CreateModeButton(float x, float y) => new()
    {
        X = x,
        Y = y,
        WidthUnits = DimensionUnitType.Absolute,
        Width = ActionButtonWidth,
        HeightUnits = DimensionUnitType.Absolute,
        Height = UiStyles.ControlHeight
    };

    private StackPanel BuildItemCell(InventoryItemVisualState item)
    {
        var cell = new StackPanel
        {
            Orientation = Orientation.Vertical,
            Spacing = 4,
            WidthUnits = DimensionUnitType.Absolute,
            Width = CellWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = CellHeight
        };
        var icon = new Image
        {
            X = (CellWidth - IconSize) / 2,
            WidthUnits = DimensionUnitType.Absolute,
            Width = IconSize,
            HeightUnits = DimensionUnitType.Absolute,
            Height = IconSize,
            Source = item.IconKey ?? string.Empty
        };
        icon.Visual.HasEvents = false;
        var button = new ToggleButton
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = CellWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight,
            Text = item.Name,
            IsChecked = item.IsActiveTool,
            ToolTip = item.Count > 1 ? $"{item.Name} x{item.Count}" : item.Name
        };
        var itemId = item.Id;
        var wasActiveTool = item.IsActiveTool;
        button.Click += (_, _) =>
        {
            ItemClicked?.Invoke(itemId);
            if (_itemButtons.Contains(button))
            {
                button.IsChecked = wasActiveTool;
            }
        };
        _itemButtons.Add(button);
        cell.AddChild(icon);
        cell.AddChild(button);
        return cell;
    }

    private void ApplyMode()
    {
        _selectModeButton.IsChecked = _mode == InventoryActionMode.Select;
        _lookModeButton.IsChecked = _mode == InventoryActionMode.Look;
    }
}
