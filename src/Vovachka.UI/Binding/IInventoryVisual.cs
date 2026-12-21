namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual surface for the inventory overlay.</summary>
public interface IInventoryVisual
{
    /// <summary>Raised when an inventory item is selected as the active tool.</summary>
    event Action<string>? ItemClicked;

    /// <summary>Raised when an inventory item is interacted with using the active verb or tool.</summary>
    event Action<string>? ItemInteracted;

    /// <summary>Raised when the clear-tool button is clicked.</summary>
    event Action? ClearToolClicked;

    /// <summary>Raised when the inventory close button is clicked.</summary>
    event Action? CloseClicked;

    /// <summary>Applies whether the inventory overlay is visible.</summary>
    void SetVisible(bool visible);

    /// <summary>Applies the owned inventory items.</summary>
    void SetItems(IReadOnlyList<InventoryItemVisualState> items);

    /// <summary>Applies whether the inventory contains any items.</summary>
    void SetHasItems(bool hasItems);

    /// <summary>Applies localized inventory labels.</summary>
    void SetLabels(InventoryLabels labels);
}
