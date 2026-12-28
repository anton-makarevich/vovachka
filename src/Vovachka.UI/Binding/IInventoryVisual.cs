using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual surface for the inventory overlay.</summary>
public interface IInventoryVisual
{
    /// <summary>Raised when an inventory item is clicked.</summary>
    event Action<string>? ItemClicked;

    /// <summary>Raised when the select/use action mode is clicked.</summary>
    event Action? SelectModeClicked;

    /// <summary>Raised when the look action mode is clicked.</summary>
    event Action? LookModeClicked;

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

    /// <summary>Applies icon asset keys for the select/use and look action modes.</summary>
    void SetModeIcons(string selectModeIconKey, string lookModeIconKey);

    /// <summary>Applies the current item click mode.</summary>
    void SetMode(InventoryActionMode mode);

    /// <summary>Applies the dedicated item info area content.</summary>
    void SetInfo(string? itemName, string? description);
}
