using System.Windows.Input;
using Sanet.Quest.Core;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

/// <summary>UI-safe string command facade over <see cref="InventoryViewModel"/>.</summary>
public sealed class InventoryUiCommands
{
    private readonly InventoryViewModel _inventory;

    /// <summary>Creates UI-safe commands that forward to the supplied inventory view model.</summary>
    public InventoryUiCommands(InventoryViewModel inventory)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        _inventory = inventory;
        SelectItemByIdCommand = new RelayCommand<string>(
            SelectItemById,
            id => !string.IsNullOrWhiteSpace(id));
        InteractItemByIdCommand = new RelayCommand<string>(
            InteractItemById,
            CanInteractItemById);
    }

    /// <summary>Command selecting an owned item as the active tool by item id string.</summary>
    public ICommand SelectItemByIdCommand { get; }

    /// <summary>Command interacting with an owned item by item id string.</summary>
    public ICommand InteractItemByIdCommand { get; }

    private void SelectItemById(string id)
    {
        if (!string.IsNullOrWhiteSpace(id))
        {
            _inventory.SelectItem(new ItemId(id));
        }
    }

    private void InteractItemById(string id)
    {
        if (!string.IsNullOrWhiteSpace(id))
        {
            _inventory.InteractWithItem(new ItemId(id));
        }
    }

    private bool CanInteractItemById(string id) =>
        !string.IsNullOrWhiteSpace(id) &&
        _inventory.InteractItemCommand.CanExecute(new ItemId(id));
}
