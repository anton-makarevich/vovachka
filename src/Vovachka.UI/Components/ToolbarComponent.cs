using Gum.DataTypes;
using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum toolbar component with verb tiles, item tiles, action tiles, and overlay toggles.</summary>
public sealed class ToolbarComponent : IToolbarVisual, IDisposable
{
    private readonly Panel _root;
    private readonly StackPanel _verbsPanel;
    private readonly StackPanel _itemsPanel;
    private readonly IconTileButton _quickItemButton;
    private readonly IconTileButton _inventoryButton;
    private readonly StackPanel _actionsPanel;
    private readonly SideRailEventFeed _eventFeed;
    private readonly IconTileButton _menuButton;
    private readonly IconTileButton _saveButton;
    private readonly List<FrameworkElement> _verbEntries = [];
    private readonly List<IconTileButton> _verbButtons = [];
    private ToolbarLabels _labels = new(string.Empty, string.Empty, string.Empty, string.Empty);
    private QuickItemVisualState _quickItemState = new(null, string.Empty, null, false, false, string.Empty);
    private bool _inventoryOpen;
    private bool _inventoryEntryAttached;
    private bool _saveLoadOpen;
    private bool _menuOpen;

    /// <summary>Creates the Gum toolbar controls.</summary>
    public ToolbarComponent()
    {
        _root = new Panel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.DesignHeight
        };
        var contentPanel = new StackPanel
        {
            X = UiStyles.SideRailPadding,
            Y = UiStyles.SideRailPadding,
            Orientation = Orientation.Vertical,
            Spacing = UiStyles.SideRailSpacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailContentWidth,
            HeightUnits = DimensionUnitType.RelativeToChildren,
            Height = 0
        };
        _verbsPanel = new StackPanel
        {
            Orientation = Orientation.Vertical,
            Spacing = UiStyles.Spacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailContentWidth,
            HeightUnits = DimensionUnitType.RelativeToChildren,
            Height = 0
        };
        _itemsPanel = CreateTileRow();
        _actionsPanel = CreateTileRow();
        _eventFeed = new SideRailEventFeed();
        _quickItemButton = CreateTile();
        _quickItemButton.Click += (_, _) =>
        {
            if (_quickItemState.IsAvailable)
            {
                QuickItemClicked?.Invoke();
            }

            RefreshQuickItem();
        };
        _inventoryButton = CreateTile();
        _inventoryButton.Click += (_, _) =>
        {
            InventoryClicked?.Invoke();
            RestoreOverlayState();
        };
        _menuButton = CreateTile();
        _saveButton = CreateTile();
        _menuButton.Click += (_, _) =>
        {
            MenuClicked?.Invoke();
            RestoreOverlayState();
        };
        _saveButton.Click += (_, _) =>
        {
            SaveClicked?.Invoke();
            RestoreOverlayState();
        };
        _itemsPanel.AddChild(_quickItemButton);
        _actionsPanel.AddChild(_menuButton);
        _actionsPanel.AddChild(_saveButton);
        contentPanel.AddChild(_verbsPanel);
        contentPanel.AddChild(_itemsPanel);
        contentPanel.AddChild(_actionsPanel);
        contentPanel.AddChild(_eventFeed.Root);
        _root.AddChild(contentPanel);
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <summary>Inline event feed visual placed beneath the side-rail actions.</summary>
    public IMessageLogVisual EventFeed => _eventFeed;

    /// <inheritdoc />
    public event Action<string>? VerbClicked;

    /// <inheritdoc />
    public event Action? QuickItemClicked;

    /// <inheritdoc />
    public event Action? InventoryClicked;

    /// <inheritdoc />
    public event Action? MenuClicked;

    /// <inheritdoc />
    public event Action? SaveClicked;

    /// <inheritdoc />
    public void SetVerbs(IReadOnlyList<VerbVisualState> verbs)
    {
        ArgumentNullException.ThrowIfNull(verbs);
        foreach (var entry in _verbEntries)
        {
            _verbsPanel.RemoveChild(entry);
        }

        _verbEntries.Clear();
        _verbButtons.Clear();
        for (var index = 0; index < verbs.Count; index += UiStyles.SideRailTileColumns)
        {
            var row = CreateTileRow();
            var end = Math.Min(index + UiStyles.SideRailTileColumns, verbs.Count);
            for (var column = index; column < end; column++)
            {
                var verb = verbs[column];
                var button = CreateTile();
                button.SetContent(verb.CursorKey, verb.Text);
                button.IsChecked = verb.IsSelected;
                button.ToolTip = verb.Text;
                var verbId = verb.Id;
                var wasSelected = verb.IsSelected;
                button.Click += (_, _) =>
                {
                    VerbClicked?.Invoke(verbId);
                    if (_verbButtons.Contains(button))
                    {
                        button.IsChecked = wasSelected;
                    }
                };
                row.AddChild(button);
                _verbButtons.Add(button);
            }

            _verbEntries.Add(row);
            _verbsPanel.AddChild(row);
        }
    }

    /// <inheritdoc />
    public void SetQuickItem(QuickItemVisualState quickItem)
    {
        ArgumentNullException.ThrowIfNull(quickItem);
        _quickItemState = quickItem;
        RefreshQuickItem();
    }

    /// <inheritdoc />
    public void SetInventoryAvailable(bool isAvailable, string? iconKey)
    {
        if (isAvailable)
        {
            _inventoryButton.SetContent(iconKey, _labels.Inventory);
            if (!_inventoryEntryAttached)
            {
                _itemsPanel.AddChild(_inventoryButton);
                _inventoryEntryAttached = true;
            }

            return;
        }

        if (_inventoryEntryAttached)
        {
            _itemsPanel.RemoveChild(_inventoryButton);
            _inventoryEntryAttached = false;
        }
    }

    /// <inheritdoc />
    public void SetLabels(ToolbarLabels labels)
    {
        ArgumentNullException.ThrowIfNull(labels);
        _labels = labels;
        RefreshLabels();
        RefreshQuickItem();
    }

    /// <inheritdoc />
    public void SetOverlayState(bool inventoryOpen, bool saveLoadOpen, bool menuOpen)
    {
        _inventoryOpen = inventoryOpen;
        _saveLoadOpen = saveLoadOpen;
        _menuOpen = menuOpen;
        RestoreOverlayState();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _eventFeed.Dispose();
        GC.SuppressFinalize(this);
    }

    private static StackPanel CreateTileRow() => new()
    {
        Orientation = Orientation.Horizontal,
        Spacing = UiStyles.Spacing,
        WidthUnits = DimensionUnitType.Absolute,
        Width = UiStyles.SideRailContentWidth,
        HeightUnits = DimensionUnitType.Absolute,
        Height = UiStyles.SideRailTileHeight
    };

    private static IconTileButton CreateTile() =>
        new(UiStyles.SideRailTileWidth, UiStyles.SideRailTileHeight);

    private void RestoreOverlayState()
    {
        _inventoryButton.IsChecked = _inventoryOpen;
        _menuButton.IsChecked = _menuOpen;
        _saveButton.IsChecked = _saveLoadOpen;
    }

    private void RefreshLabels()
    {
        _inventoryButton.SetText(_labels.Inventory);
        _menuButton.SetText(_labels.Menu);
        _saveButton.SetText(_labels.Save);
    }

    private void RefreshQuickItem()
    {
        var isAvailable = _quickItemState.IsAvailable;
        var hasIcon = isAvailable && !string.IsNullOrWhiteSpace(_quickItemState.IconKey);
        _quickItemButton.SetIcon(hasIcon ? _quickItemState.IconKey : null);
        _quickItemButton.SetText(isAvailable ? _quickItemState.Name : string.Empty);
        _quickItemButton.IsEnabled = isAvailable;
        _quickItemButton.IsChecked = isAvailable && _quickItemState.IsSelected;
        _quickItemButton.ToolTip = isAvailable
            ? (_quickItemState.ToolTip.Length > 0 ? _quickItemState.ToolTip : _quickItemState.Name)
            : _labels.QuickItem;
    }
}
