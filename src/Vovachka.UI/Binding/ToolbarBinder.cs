using System.ComponentModel;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Binds toolbar state and actions to an <see cref="IToolbarVisual"/>.</summary>
public sealed class ToolbarBinder : IDisposable
{
    private readonly GameViewModel _game;
    private readonly ToolbarViewModel _toolbar;
    private readonly IToolbarVisual _visual;
    private readonly BindingScope _scope = new();
    private readonly BindingScope _verbScope = new();
    private bool _isAttached;

    /// <summary>Creates a toolbar binder for the supplied game view model and visual target.</summary>
    public ToolbarBinder(GameViewModel game, IToolbarVisual visual)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(visual);
        _game = game;
        _toolbar = game.Toolbar;
        _visual = visual;
    }

    /// <summary>Whether this binder is attached to the view model and visual target.</summary>
    public bool IsAttached => _isAttached;

    /// <summary>Subscribes to view-model and visual input events and applies the current state.</summary>
    public void Attach()
    {
        if (_isAttached)
        {
            return;
        }

        _isAttached = true;
        _scope.AddPropertyChanged(_toolbar, OnToolbarPropertyChanged);
        _scope.AddPropertyChanged(_game, OnGamePropertyChanged);
        _scope.AddPropertyChanged(_game.Inventory, OnInventoryPropertyChanged);
        _scope.AddPropertyChanged(_game.SaveLoad, OnSaveLoadPropertyChanged);
        foreach (var verb in _toolbar.Verbs)
        {
            _verbScope.AddPropertyChanged(verb, OnVerbPropertyChanged);
        }

        _visual.VerbClicked += SelectVerb;
        _visual.QuickItemClicked += SelectQuickItem;
        _visual.InventoryClicked += ToggleInventory;
        _visual.MenuClicked += ToggleMenu;
        _visual.SaveClicked += OpenSaveLoad;
        ApplyAll();
    }

    /// <summary>Unsubscribes all view-model and visual input events.</summary>
    public void Detach()
    {
        if (!_isAttached)
        {
            return;
        }

        _isAttached = false;
        _visual.VerbClicked -= SelectVerb;
        _visual.QuickItemClicked -= SelectQuickItem;
        _visual.InventoryClicked -= ToggleInventory;
        _visual.MenuClicked -= ToggleMenu;
        _visual.SaveClicked -= OpenSaveLoad;
        _scope.Clear();
        _verbScope.Clear();
    }

    /// <summary>Selects a verb by its stable identifier.</summary>
    public void SelectVerb(string verbId) => _toolbar.SelectVerbByIdCommand.Execute(verbId);

    /// <summary>Selects an owned item as the active tool.</summary>
    public void SelectTool(string itemId) => _toolbar.SelectToolByIdCommand.Execute(itemId);

    /// <summary>Recalls the quick item as the active tool.</summary>
    public void SelectQuickItem() => _toolbar.SelectQuickItemCommand.Execute(null);

    /// <summary>Clears the active inventory tool.</summary>
    public void ClearTool() => _toolbar.ClearToolCommand.Execute(null);

    /// <summary>Toggles the inventory overlay.</summary>
    public void ToggleInventory() => _game.Inventory.ToggleCommand.Execute(null);

    /// <summary>Toggles the pause menu overlay.</summary>
    public void ToggleMenu() => _game.ToggleMenuCommand.Execute(null);

    /// <summary>Closes the pause menu when open and opens the save/load overlay.</summary>
    public void OpenSaveLoad()
    {
        _game.CloseMenuCommand.Execute(null);
        if (!_game.CanOpenSaveLoad || !_game.SaveLoad.OpenCommand.CanExecute(null))
        {
            return;
        }

        _game.SaveLoad.OpenCommand.Execute(null);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        GC.SuppressFinalize(this);
    }

    private void ApplyAll()
    {
        ApplyVerbs();
        ApplyLabels();
        ApplyActionIcons();
        ApplyQuickItem();
        ApplyInventoryAvailability();
        ApplyScore();
        ApplyOverlayState();
    }

    private void ApplyVerbs()
    {
        var verbs = new List<VerbVisualState>(_toolbar.Verbs.Count);
        foreach (var verb in _toolbar.Verbs)
        {
            verbs.Add(new VerbVisualState(verb.IdValue, verb.Name, verb.IsSelected, verb.CursorKey));
        }

        _visual.SetVerbs(verbs);
    }

    private void ApplyLabels() =>
        _visual.SetLabels(new ToolbarLabels(
            _toolbar.InventoryLabel,
            _toolbar.MenuLabel,
            _toolbar.SaveLabel,
            _toolbar.QuickItemLabel));

    private void ApplyActionIcons() =>
        _visual.SetActionIcons(_toolbar.MenuIconKey, _toolbar.SaveIconKey);

    private void ApplyScore() =>
        _visual.SetScore(_toolbar.ScoreLabel);

    private void ApplyQuickItem()
    {
        var isAvailable = _toolbar.HasQuickItem;
        var name = _toolbar.QuickItemName ?? string.Empty;
        var isSelected = isAvailable
            && !string.IsNullOrEmpty(_toolbar.ActiveToolKey)
            && string.Equals(_toolbar.ActiveToolKey, _toolbar.QuickItemKey, StringComparison.Ordinal);
        _visual.SetQuickItem(new QuickItemVisualState(
            _toolbar.QuickItemKey,
            name,
            _toolbar.QuickItemIconKey,
            isAvailable,
            isSelected,
            isAvailable ? name : _toolbar.QuickItemLabel));
    }

    private void ApplyInventoryAvailability() =>
        _visual.SetInventoryAvailable(_toolbar.HasInventory, _toolbar.InventoryIconKey);

    private void ApplyOverlayState() =>
        _visual.SetOverlayState(
            _game.Inventory.IsOpen,
            _game.SaveLoad.IsOpen,
            _game.IsMenuOpen);

    private void OnToolbarPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ToolbarViewModel.HasInventory))
        {
            ApplyInventoryAvailability();
            return;
        }

        if (e.PropertyName == nameof(ToolbarViewModel.ScoreLabel))
        {
            ApplyScore();
            return;
        }

        ApplyVerbs();
        ApplyLabels();
        ApplyQuickItem();
    }

    private void OnVerbPropertyChanged(object? sender, PropertyChangedEventArgs e) => ApplyVerbs();

    private void OnGamePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(GameViewModel.IsMenuOpen))
        {
            ApplyOverlayState();
        }
    }

    private void OnInventoryPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(InventoryViewModel.IsOpen))
        {
            ApplyOverlayState();
        }
    }

    private void OnSaveLoadPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SaveLoadViewModel.IsOpen))
        {
            ApplyOverlayState();
        }
    }
}
