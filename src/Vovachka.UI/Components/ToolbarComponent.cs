using Gum.DataTypes;
using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum toolbar component with primary action tiles, inventory, and overlay toggles.</summary>
public sealed class ToolbarComponent : IToolbarVisual, IDisposable
{
    private readonly Panel _root;
    private readonly StackPanel _contentPanel;
    private readonly StackPanel _primaryPanel;
    private readonly StackPanel _actionsPanel;
    private readonly IconTileButton _quickItemButton;
    private readonly IconTileButton _inventoryButton;
    private readonly Label _scoreLabel;
    private readonly SideRailEventFeed _eventFeed;
    private readonly IconTileButton _menuButton;
    private readonly IconTileButton _saveButton;
    private readonly List<FrameworkElement> _primaryRows = [];
    private readonly List<IconTileButton> _verbButtons = [];
    private ToolbarLabels _labels = new(string.Empty, string.Empty, string.Empty, string.Empty);
    private QuickItemVisualState _quickItemState = new(null, string.Empty, null, false, false, string.Empty);
    private string _menuIconKey = string.Empty;
    private string _saveIconKey = string.Empty;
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
        _contentPanel = new StackPanel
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
        _primaryPanel = new StackPanel
        {
            Orientation = Orientation.Vertical,
            Spacing = UiStyles.Spacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailContentWidth,
            HeightUnits = DimensionUnitType.RelativeToChildren,
            Height = 0
        };
        _actionsPanel = CreateTileRow();
        _scoreLabel = new Label
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailContentWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ScoreHeight
        };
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
        _inventoryButton = new IconTileButton(
            UiStyles.SideRailWideTileWidth,
            UiStyles.SideRailTileHeight);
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
        _actionsPanel.AddChild(_menuButton);
        _actionsPanel.AddChild(_saveButton);
        _contentPanel.AddChild(_primaryPanel);
        _contentPanel.AddChild(_scoreLabel);
        _contentPanel.AddChild(_actionsPanel);
        _contentPanel.AddChild(_eventFeed.Root);
        _root.AddChild(_contentPanel);
        SetVerbs([]);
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
        foreach (var entry in _primaryRows)
        {
            _primaryPanel.RemoveChild(entry);
        }

        _primaryRows.Clear();
        _verbButtons.Clear();
        var tiles = new List<IconTileButton>(verbs.Count + 1);
        foreach (var verb in verbs)
        {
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
            _verbButtons.Add(button);
            tiles.Add(button);
        }

        tiles.Add(_quickItemButton);
        for (var index = 0; index < tiles.Count; index += UiStyles.SideRailTileColumns)
        {
            var row = CreateTileRow();
            var end = Math.Min(index + UiStyles.SideRailTileColumns, tiles.Count);
            for (var column = index; column < end; column++)
            {
                row.AddChild(tiles[column]);
            }

            _primaryRows.Add(row);
            _primaryPanel.AddChild(row);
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
                _contentPanel.RemoveChild(_scoreLabel);
                _contentPanel.RemoveChild(_actionsPanel);
                _contentPanel.RemoveChild(_eventFeed.Root);
                _contentPanel.AddChild(_inventoryButton);
                _contentPanel.AddChild(_scoreLabel);
                _contentPanel.AddChild(_actionsPanel);
                _contentPanel.AddChild(_eventFeed.Root);
                _inventoryEntryAttached = true;
            }

            return;
        }

        if (_inventoryEntryAttached)
        {
            _contentPanel.RemoveChild(_inventoryButton);
            _inventoryEntryAttached = false;
        }
    }

    /// <inheritdoc />
    public void SetScore(string scoreText)
    {
        ArgumentNullException.ThrowIfNull(scoreText);
        _scoreLabel.Text = scoreText;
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
    public void SetActionIcons(string menuIconKey, string saveIconKey)
    {
        ArgumentNullException.ThrowIfNull(menuIconKey);
        ArgumentNullException.ThrowIfNull(saveIconKey);
        _menuIconKey = menuIconKey;
        _saveIconKey = saveIconKey;
        RefreshLabels();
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
        _menuButton.SetContent(_menuIconKey, _labels.Menu);
        _saveButton.SetContent(_saveIconKey, _labels.Save);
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
