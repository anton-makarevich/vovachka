using Gum.DataTypes;
using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum toolbar component with verb buttons and overlay toggles.</summary>
public sealed class ToolbarComponent : IToolbarVisual, IDisposable
{
    private const float RailContentWidth = UiStyles.SideRailWidth - (UiStyles.SideRailPadding * 2);
    private readonly Panel _root;
    private readonly StackPanel _verbsPanel;
    private readonly StackPanel _actionsPanel;
    private readonly SideRailEventFeed _eventFeed;
    private readonly ToggleButton _inventoryButton;
    private readonly ToggleButton _menuButton;
    private readonly ToggleButton _saveButton;
    private readonly List<FrameworkElement> _verbEntries = [];
    private readonly List<ToggleButton> _verbButtons = [];
    private ToolbarLabels _labels = new(string.Empty, string.Empty, string.Empty);
    private bool _inventoryOpen;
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
            Width = RailContentWidth,
            HeightUnits = DimensionUnitType.RelativeToChildren,
            Height = 0
        };
        _verbsPanel = new StackPanel
        {
            Orientation = Orientation.Vertical,
            Spacing = UiStyles.Spacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = RailContentWidth,
            HeightUnits = DimensionUnitType.RelativeToChildren,
            Height = 0
        };
        _actionsPanel = new StackPanel
        {
            Orientation = Orientation.Vertical,
            Spacing = UiStyles.Spacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = RailContentWidth,
            HeightUnits = DimensionUnitType.RelativeToChildren,
            Height = 0
        };
        _eventFeed = new SideRailEventFeed();
        _inventoryButton = CreateActionButton();
        _menuButton = CreateActionButton();
        _saveButton = CreateActionButton();
        _inventoryButton.Click += (_, _) =>
        {
            InventoryClicked?.Invoke();
            RestoreOverlayState();
        };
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
        _actionsPanel.AddChild(_inventoryButton);
        _actionsPanel.AddChild(_menuButton);
        _actionsPanel.AddChild(_saveButton);
        contentPanel.AddChild(_verbsPanel);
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
                Spacing = 4,
                WidthUnits = DimensionUnitType.Absolute,
                Width = RailContentWidth,
                HeightUnits = DimensionUnitType.Absolute,
                Height = UiStyles.ControlHeight
            };
            if (!string.IsNullOrWhiteSpace(verb.CursorKey))
            {
                var icon = new Image
                {
                    WidthUnits = DimensionUnitType.Absolute,
                    Width = 32,
                    HeightUnits = DimensionUnitType.Absolute,
                    Height = 32,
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
                Width = RailContentWidth - 32 - 4,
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
    public void SetLabels(ToolbarLabels labels)
    {
        _labels = labels;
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

    private void RestoreOverlayState()
    {
        _inventoryButton.IsChecked = _inventoryOpen;
        _menuButton.IsChecked = _menuOpen;
        _saveButton.IsChecked = _saveLoadOpen;
    }

    private static ToggleButton CreateActionButton() => new()
    {
        WidthUnits = DimensionUnitType.Absolute,
        Width = RailContentWidth,
        HeightUnits = DimensionUnitType.Absolute,
        Height = UiStyles.ControlHeight
    };

    private void RefreshLabels()
    {
        _inventoryButton.Text = _labels.Inventory;
        _menuButton.Text = _labels.Menu;
        _saveButton.Text = _labels.Save;
    }
}
