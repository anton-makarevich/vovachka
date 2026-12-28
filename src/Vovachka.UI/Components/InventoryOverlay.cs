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
    private const int GridVisibleRows = 3;
    private const float GridTop =
        UiStyles.OverlayPadding + UiStyles.LabelHeight + (UiStyles.Spacing * 2);
    private const float GridHeight =
        (UiStyles.InventoryTileHeight * GridVisibleRows) + (UiStyles.Spacing * (GridVisibleRows - 1));
    private const float ActionsY =
        UiStyles.OverlayHeight - UiStyles.InventoryActionTileHeight - UiStyles.OverlayPadding;
    private const float InfoAreaTop = GridTop + GridHeight + UiStyles.Spacing;
    private const float InfoAreaHeight = ActionsY - InfoAreaTop - UiStyles.Spacing;

    private readonly Panel _root;
    private readonly Label _titleLabel;
    private readonly Button _closeButton;
    private readonly IconTileButton _selectModeButton;
    private readonly IconTileButton _lookModeButton;
    private readonly IconTileButton _clearToolButton;
    private readonly ScrollViewer _gridViewport;
    private readonly Label _infoNameLabel;
    private readonly Label _infoDescriptionLabel;
    private readonly List<StackPanel> _gridRows = [];
    private readonly List<IconTileButton> _itemButtons = [];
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
            X = UiStyles.OverlayWidth - UiStyles.OverlayPadding - UiStyles.ControlHeight,
            Y = UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.ControlHeight,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _closeButton.Click += (_, _) => CloseClicked?.Invoke();
        _root.AddChild(_closeButton);
        _gridViewport = new ScrollViewer
        {
            X = UiStyles.OverlayPadding,
            Y = GridTop,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = GridHeight,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden
        };
        _gridViewport.InnerPanel.StackSpacing = UiStyles.Spacing;
        _root.AddChild(_gridViewport);
        _infoNameLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = InfoAreaTop,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight
        };
        _root.AddChild(_infoNameLabel);
        _infoDescriptionLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = InfoAreaTop + UiStyles.LabelHeight + (UiStyles.Spacing / 2),
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = InfoAreaHeight - UiStyles.LabelHeight
        };
        _infoDescriptionLabel.Visual.Wrap = true;
        _root.AddChild(_infoDescriptionLabel);
        const float actionStride = UiStyles.InventoryTileWidth + UiStyles.Spacing;
        _selectModeButton = CreateModeTile(UiStyles.OverlayPadding);
        _selectModeButton.Click += (_, _) =>
        {
            SelectModeClicked?.Invoke();
            ApplyMode();
        };
        _root.AddChild(_selectModeButton);
        _lookModeButton = CreateModeTile(UiStyles.OverlayPadding + actionStride);
        _lookModeButton.Click += (_, _) =>
        {
            LookModeClicked?.Invoke();
            ApplyMode();
        };
        _root.AddChild(_lookModeButton);
        _clearToolButton = CreateModeTile(UiStyles.OverlayPadding + (actionStride * 2));
        _clearToolButton.Click += (_, _) =>
        {
            ClearToolClicked?.Invoke();
            _clearToolButton.IsChecked = false;
        };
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
                Height = UiStyles.InventoryTileHeight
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
        _closeButton.Text = UiStyles.CloseSymbol;
        _closeButton.ToolTip = labels.Close;
        _selectModeButton.SetText(labels.SelectTool);
        _lookModeButton.SetText(labels.Look);
        _clearToolButton.SetText(labels.ClearTool);
    }

    /// <inheritdoc />
    public void SetModeIcons(string selectModeIconKey, string lookModeIconKey)
    {
        ArgumentNullException.ThrowIfNull(selectModeIconKey);
        ArgumentNullException.ThrowIfNull(lookModeIconKey);
        _selectModeButton.SetIcon(selectModeIconKey);
        _lookModeButton.SetIcon(lookModeIconKey);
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

    private static IconTileButton CreateModeTile(float x) => new(
        UiStyles.InventoryTileWidth,
        UiStyles.InventoryActionTileHeight)
    {
        X = x,
        Y = ActionsY
    };

    private IconTileButton BuildItemCell(InventoryItemVisualState item)
    {
        var tile = new IconTileButton(UiStyles.InventoryTileWidth, UiStyles.InventoryTileHeight)
        {
            IsChecked = item.IsActiveTool,
            ToolTip = item.Count > 1 ? $"{item.Name} x{item.Count}" : item.Name
        };
        tile.SetContent(item.IconKey, item.Name);
        var itemId = item.Id;
        var wasActiveTool = item.IsActiveTool;
        tile.Click += (_, _) =>
        {
            ItemClicked?.Invoke(itemId);
            if (_itemButtons.Contains(tile))
            {
                tile.IsChecked = wasActiveTool;
            }
        };
        _itemButtons.Add(tile);
        return tile;
    }

    private void ApplyMode()
    {
        _selectModeButton.IsChecked = _mode == InventoryActionMode.Select;
        _lookModeButton.IsChecked = _mode == InventoryActionMode.Look;
    }
}
