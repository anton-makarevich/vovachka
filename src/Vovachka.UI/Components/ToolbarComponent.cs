using Gum.DataTypes;
using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum toolbar component with verb buttons and overlay toggles.</summary>
public sealed class ToolbarComponent : IToolbarVisual, IDisposable
{
    private readonly Panel _root;
    private readonly StackPanel _verbsPanel;
    private readonly StackPanel _quickItemEntry;
    private readonly Image _quickItemIcon;
    private readonly Button _quickItemButton;
    private bool _quickItemIconAttached;
    private readonly StackPanel _actionsPanel;
    private readonly SideRailEventFeed _eventFeed;
    private readonly StackPanel _inventoryEntry;
    private readonly Image _inventoryIcon;
    private readonly ToggleButton _inventoryButton;
    private readonly ToggleButton _menuButton;
    private readonly ToggleButton _saveButton;
    private readonly List<FrameworkElement> _verbEntries = [];
    private readonly List<ToggleButton> _verbButtons = [];
    private ToolbarLabels _labels = new(string.Empty, string.Empty, string.Empty, string.Empty);
    private QuickItemVisualState _quickItemState = new(null, string.Empty, null, false, string.Empty);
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
        _actionsPanel = new StackPanel
        {
            Orientation = Orientation.Vertical,
            Spacing = UiStyles.Spacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailContentWidth,
            HeightUnits = DimensionUnitType.RelativeToChildren,
            Height = 0
        };
        _eventFeed = new SideRailEventFeed();
        _quickItemIcon = new Image
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailIconSize,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.SideRailIconSize
        };
        _quickItemIcon.Visual.HasEvents = false;
        _quickItemButton = new Button
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailContentWidth - UiStyles.SideRailIconSize - UiStyles.SideRailIconSpacing,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight,
            IsEnabled = false
        };
        _quickItemButton.Click += (_, _) =>
        {
            if (_quickItemState.IsAvailable)
            {
                QuickItemClicked?.Invoke();
            }
        };
        _quickItemEntry = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = UiStyles.SideRailIconSpacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailContentWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _quickItemEntry.AddChild(_quickItemButton);
        _inventoryIcon = new Image
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailIconSize,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.SideRailIconSize
        };
        _inventoryIcon.Visual.HasEvents = false;
        _inventoryButton = new ToggleButton
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailContentWidth - UiStyles.SideRailIconSize - UiStyles.SideRailIconSpacing,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _inventoryButton.Click += (_, _) =>
        {
            InventoryClicked?.Invoke();
            RestoreOverlayState();
        };
        _inventoryEntry = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = UiStyles.SideRailIconSpacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailContentWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _inventoryEntry.AddChild(_inventoryIcon);
        _inventoryEntry.AddChild(_inventoryButton);
        _menuButton = CreateActionButton();
        _saveButton = CreateActionButton();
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
        contentPanel.AddChild(_verbsPanel);
        contentPanel.AddChild(_quickItemEntry);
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
        foreach (var entry in _verbEntries)
        {
            _verbsPanel.RemoveChild(entry);
        }

        _verbEntries.Clear();
        _verbButtons.Clear();
        foreach (var verb in verbs)
        {
            var entry = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = UiStyles.SideRailIconSpacing,
                WidthUnits = DimensionUnitType.Absolute,
                Width = UiStyles.SideRailContentWidth,
                HeightUnits = DimensionUnitType.Absolute,
                Height = UiStyles.ControlHeight
            };
            if (!string.IsNullOrWhiteSpace(verb.CursorKey))
            {
                var icon = new Image
                {
                    WidthUnits = DimensionUnitType.Absolute,
                    Width = UiStyles.SideRailIconSize,
                    HeightUnits = DimensionUnitType.Absolute,
                    Height = UiStyles.SideRailIconSize,
                    Source = verb.CursorKey
                };
                icon.Visual.HasEvents = false;
                entry.AddChild(icon);
            }

            var button = new ToggleButton
            {
                Text = verb.Text,
                IsChecked = verb.IsSelected,
                WidthUnits = DimensionUnitType.Absolute,
                Width = UiStyles.SideRailContentWidth - UiStyles.SideRailIconSize - UiStyles.SideRailIconSpacing,
                HeightUnits = DimensionUnitType.Absolute,
                Height = UiStyles.ControlHeight
            };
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
            entry.AddChild(button);
            _verbEntries.Add(entry);
            _verbButtons.Add(button);
            _verbsPanel.AddChild(entry);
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
            if (!string.IsNullOrWhiteSpace(iconKey))
            {
                _inventoryIcon.Source = iconKey!;
            }

            if (!_inventoryEntryAttached)
            {
                _actionsPanel.RemoveChild(_menuButton);
                _actionsPanel.RemoveChild(_saveButton);
                _actionsPanel.AddChild(_inventoryEntry);
                _actionsPanel.AddChild(_menuButton);
                _actionsPanel.AddChild(_saveButton);
                _inventoryEntryAttached = true;
            }

            return;
        }

        if (_inventoryEntryAttached)
        {
            _actionsPanel.RemoveChild(_inventoryEntry);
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

    private void RestoreOverlayState()
    {
        _inventoryButton.IsChecked = _inventoryOpen;
        _menuButton.IsChecked = _menuOpen;
        _saveButton.IsChecked = _saveLoadOpen;
    }

    private static ToggleButton CreateActionButton() => new()
    {
        WidthUnits = DimensionUnitType.Absolute,
        Width = UiStyles.SideRailContentWidth,
        HeightUnits = DimensionUnitType.Absolute,
        Height = UiStyles.ControlHeight
    };

    private void RefreshLabels()
    {
        _inventoryButton.Text = _labels.Inventory;
        _menuButton.Text = _labels.Menu;
        _saveButton.Text = _labels.Save;
    }

    private void RefreshQuickItem()
    {
        var isAvailable = _quickItemState.IsAvailable;
        var hasIcon = isAvailable && !string.IsNullOrWhiteSpace(_quickItemState.IconKey);
        if (hasIcon)
        {
            _quickItemIcon.Source = _quickItemState.IconKey!;
            if (!_quickItemIconAttached)
            {
                _quickItemEntry.RemoveChild(_quickItemButton);
                _quickItemEntry.AddChild(_quickItemIcon);
                _quickItemEntry.AddChild(_quickItemButton);
                _quickItemIconAttached = true;
            }
        }
        else if (_quickItemIconAttached)
        {
            _quickItemEntry.RemoveChild(_quickItemIcon);
            _quickItemIconAttached = false;
        }

        _quickItemButton.Text = isAvailable ? _quickItemState.Name : string.Empty;
        _quickItemButton.IsEnabled = isAvailable;
        _quickItemButton.ToolTip = isAvailable
            ? (_quickItemState.ToolTip.Length > 0 ? _quickItemState.ToolTip : _quickItemState.Name)
            : _labels.QuickItem;
    }
}
