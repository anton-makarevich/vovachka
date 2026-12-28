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
        ActivateItemByIdCommand = new RelayCommand<string>(
            ActivateItemById,
            CanActivateItemById);
    }

    /// <summary>Command activating an owned inventory item by item id string.</summary>
    public ICommand ActivateItemByIdCommand { get; }

    private void ActivateItemById(string id)
    {
        if (!string.IsNullOrWhiteSpace(id))
        {
            _inventory.ActivateItem(new ItemId(id));
        }
    }

    private bool CanActivateItemById(string id) =>
        !string.IsNullOrWhiteSpace(id) &&
        _inventory.ActivateItemCommand.CanExecute(new ItemId(id));
}
