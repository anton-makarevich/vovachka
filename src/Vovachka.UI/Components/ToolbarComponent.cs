using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum toolbar component with verb buttons and overlay toggles.</summary>
public sealed class ToolbarComponent : IToolbarVisual
{
    private readonly StackPanel _root;
    private readonly StackPanel _verbsPanel;
    private readonly StackPanel _actionsPanel;
    private readonly ToggleButton _inventoryButton;
    private readonly ToggleButton _menuButton;
    private readonly ToggleButton _saveButton;
    private readonly List<ToggleButton> _verbButtons = [];
    private ToolbarLabels _labels = new(string.Empty, string.Empty, string.Empty);

    /// <summary>Creates the Gum toolbar controls.</summary>
    public ToolbarComponent()
    {
        _root = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = UiStyles.Spacing,
            Width = UiStyles.DesignWidth,
            Height = UiStyles.ToolbarHeight
        };
        _verbsPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = UiStyles.Spacing
        };
        _actionsPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = UiStyles.Spacing
        };
        _inventoryButton = CreateActionButton();
        _menuButton = CreateActionButton();
        _saveButton = CreateActionButton();
        _inventoryButton.Click += (_, _) => InventoryClicked?.Invoke();
        _menuButton.Click += (_, _) => MenuClicked?.Invoke();
        _saveButton.Click += (_, _) => SaveClicked?.Invoke();
        _actionsPanel.AddChild(_inventoryButton);
        _actionsPanel.AddChild(_menuButton);
        _actionsPanel.AddChild(_saveButton);
        _root.AddChild(_verbsPanel);
        _root.AddChild(_actionsPanel);
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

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
        foreach (var button in _verbButtons)
        {
            _verbsPanel.RemoveChild(button);
        }

        _verbButtons.Clear();
        foreach (var verb in verbs)
        {
            var button = new ToggleButton
            {
                Text = verb.Text,
                IsChecked = verb.IsSelected,
                Width = 96,
                Height = UiStyles.ControlHeight
            };
            var verbId = verb.Id;
            button.Click += (_, _) => VerbClicked?.Invoke(verbId);
            _verbButtons.Add(button);
            _verbsPanel.AddChild(button);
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
        _inventoryButton.IsChecked = inventoryOpen;
        _menuButton.IsChecked = menuOpen;
        _saveButton.IsChecked = saveLoadOpen;
    }

    private static ToggleButton CreateActionButton() => new()
    {
        Width = 104,
        Height = UiStyles.ControlHeight
    };

    private void RefreshLabels()
    {
        _inventoryButton.Text = _labels.Inventory;
        _menuButton.Text = _labels.Menu;
        _saveButton.Text = _labels.Save;
    }
}
