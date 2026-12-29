namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual surface for the save/load overlay.</summary>
public interface ISaveLoadVisual
{
    /// <summary>Raised when saving to a slot is requested.</summary>
    event Action<string>? SaveClicked;

    /// <summary>Raised when loading a slot is requested.</summary>
    event Action<string>? LoadClicked;

    /// <summary>Raised when deleting a slot is requested.</summary>
    event Action<string>? DeleteClicked;

    /// <summary>Raised when refreshing the slot list is requested.</summary>
    event Action? RefreshClicked;

    /// <summary>Raised when delete confirmation is confirmed.</summary>
    event Action? ConfirmDeleteClicked;

    /// <summary>Raised when delete confirmation is cancelled.</summary>
    event Action? CancelDeleteClicked;

    /// <summary>Raised when creating a new save slot is requested.</summary>
    event Action? NewSlotClicked;

    /// <summary>Raised when the overlay close button is clicked.</summary>
    event Action? CloseClicked;

    /// <summary>Applies whether the save/load overlay is visible.</summary>
    void SetVisible(bool visible);

    /// <summary>Applies the save slot list.</summary>
    void SetSlots(IReadOnlyList<SaveSlotVisualState> slots);

    /// <summary>Applies the empty-list state and localized placeholder.</summary>
    void SetEmptyState(bool isEmpty, string emptyMessage);

    /// <summary>Applies the latest status message.</summary>
    void SetStatus(string? statusMessage);

    /// <summary>Applies the latest error message.</summary>
    void SetError(string? errorMessage);

    /// <summary>Applies delete confirmation visibility and prompt.</summary>
    void SetDeleteConfirmation(bool isOpen, string? message);

    /// <summary>Applies whether save actions are available or the overlay is load-only.</summary>
    void SetLoadOnly(bool isLoadOnly);

    /// <summary>Applies whether a save/load operation is busy.</summary>
    void SetBusy(bool isBusy);

    /// <summary>Applies localized save/load labels.</summary>
    void SetLabels(SaveLoadLabels labels);
}
