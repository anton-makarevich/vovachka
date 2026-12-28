namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual surface for the verb and overlay toolbar.</summary>
public interface IToolbarVisual
{
    /// <summary>Raised when a verb button is clicked.</summary>
    event Action<string>? VerbClicked;

    /// <summary>Raised when the quick-item shortcut is clicked.</summary>
    event Action? QuickItemClicked;

    /// <summary>Raised when the inventory button is clicked.</summary>
    event Action? InventoryClicked;

    /// <summary>Raised when the menu button is clicked.</summary>
    event Action? MenuClicked;

    /// <summary>Raised when the save button is clicked.</summary>
    event Action? SaveClicked;

    /// <summary>Applies the available verbs and their active-state feedback.</summary>
    void SetVerbs(IReadOnlyList<VerbVisualState> verbs);

    /// <summary>Applies the quick-item shortcut state.</summary>
    void SetQuickItem(QuickItemVisualState quickItem);

    /// <summary>Applies whether the inventory action and its icon are visible.</summary>
    void SetInventoryAvailable(bool isAvailable, string? iconKey);

    /// <summary>Applies localized toolbar button labels.</summary>
    void SetLabels(ToolbarLabels labels);

    /// <summary>Applies icon asset keys for the menu and save actions.</summary>
    void SetActionIcons(string menuIconKey, string saveIconKey);

    /// <summary>Applies the current score display text.</summary>
    void SetScore(string scoreText);

    /// <summary>Applies active-state feedback for overlay toggle buttons.</summary>
    void SetOverlayState(bool inventoryOpen, bool saveLoadOpen, bool menuOpen);
}
