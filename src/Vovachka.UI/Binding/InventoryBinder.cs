using System.ComponentModel;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Binds inventory state and actions to an <see cref="IInventoryVisual"/>.</summary>
public sealed class InventoryBinder : IDisposable
{
    private readonly GameViewModel _game;
    private readonly InventoryViewModel _inventory;
    private readonly InventoryUiCommands _commands;
    private readonly IInventoryVisual _visual;
    private readonly BindingScope _scope = new();
    private readonly BindingScope _itemScope = new();
    private bool _isAttached;

    /// <summary>Creates an inventory binder for the supplied game view model, command facade and visual target.</summary>
    public InventoryBinder(GameViewModel game, InventoryUiCommands commands, IInventoryVisual visual)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(commands);
        ArgumentNullException.ThrowIfNull(visual);
        _game = game;
        _inventory = game.Inventory;
        _commands = commands;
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
        _scope.AddPropertyChanged(_inventory, OnInventoryPropertyChanged);
        _scope.AddCollectionChanged(_inventory.Items, OnItemsChanged);
        _scope.AddPropertyChanged(_game, OnGamePropertyChanged);
        _visual.ItemClicked += ActivateItem;
        _visual.SelectModeClicked += SelectMode;
        _visual.LookModeClicked += LookMode;
        _visual.ClearToolClicked += ClearTool;
        _visual.CloseClicked += Close;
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
        _visual.ItemClicked -= ActivateItem;
        _visual.SelectModeClicked -= SelectMode;
        _visual.LookModeClicked -= LookMode;
        _visual.ClearToolClicked -= ClearTool;
        _visual.CloseClicked -= Close;
        _scope.Clear();
        _itemScope.Clear();
    }

    /// <summary>Activates an owned item by item identifier.</summary>
    public void ActivateItem(string itemId) => _commands.ActivateItemByIdCommand.Execute(itemId);

    /// <summary>Switches inventory clicks to selection/combination mode.</summary>
    public void SelectMode() => _inventory.SelectModeCommand.Execute(null);

    /// <summary>Switches inventory clicks to look mode.</summary>
    public void LookMode() => _inventory.LookModeCommand.Execute(null);

    /// <summary>Clears the active inventory tool.</summary>
    public void ClearTool() => _inventory.ClearToolCommand.Execute(null);

    /// <summary>Closes the inventory overlay.</summary>
    public void Close() => _inventory.CloseCommand.Execute(null);

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        GC.SuppressFinalize(this);
    }

    private void ApplyAll()
    {
        _visual.SetVisible(_inventory.IsOpen);
        ApplyLabels();
        ApplyModeIcons();
        _visual.SetMode(_inventory.Mode);
        ApplyInfo();
        ApplyItems();
    }

    private void ApplyItems()
    {
        _itemScope.Clear();
        var items = new List<InventoryItemVisualState>(_inventory.Items.Count);
        foreach (var item in _inventory.Items)
        {
            _itemScope.AddPropertyChanged(item, OnItemPropertyChanged);
            items.Add(new InventoryItemVisualState(
                item.IdValue,
                item.Name,
                item.IconKey,
                item.Count,
                item.IsActiveTool));
        }

        _visual.SetHasItems(_inventory.HasItems);
        _visual.SetItems(items);
    }

    private void ApplyLabels() =>
        _visual.SetLabels(new InventoryLabels(
            _game.InventoryTitleLabel,
            _game.InventoryCloseLabel,
            _game.InventoryClearToolLabel,
            _game.InventorySelectToolLabel,
            _game.InventoryLookLabel));

    private void ApplyModeIcons() =>
        _visual.SetModeIcons(_inventory.SelectModeIconKey, _inventory.LookModeIconKey);

    private void ApplyInfo() =>
        _visual.SetInfo(_inventory.InfoItemName, _inventory.InfoItemDescription);

    private void OnInventoryPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(InventoryViewModel.IsOpen))
        {
            _visual.SetVisible(_inventory.IsOpen);
            return;
        }

        if (e.PropertyName == nameof(InventoryViewModel.Mode))
        {
            _visual.SetMode(_inventory.Mode);
            return;
        }

        if (e.PropertyName is nameof(InventoryViewModel.InfoItemName)
            or nameof(InventoryViewModel.InfoItemDescription))
        {
            ApplyInfo();
            return;
        }

        if (e.PropertyName is nameof(InventoryViewModel.HasItems)
            or nameof(InventoryViewModel.ActiveToolKey))
        {
            ApplyItems();
        }
    }

    private void OnItemsChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) =>
        ApplyItems();

    private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e) => ApplyItems();

    private void OnGamePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(GameViewModel.InventoryTitleLabel)
            or nameof(GameViewModel.InventoryCloseLabel)
            or nameof(GameViewModel.InventoryClearToolLabel)
            or nameof(GameViewModel.InventorySelectToolLabel)
            or nameof(GameViewModel.InventoryLookLabel))
        {
            ApplyLabels();
            ApplyItems();
        }
    }
}
