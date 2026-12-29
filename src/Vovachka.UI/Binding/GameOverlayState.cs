namespace Sanet.Vovachka.UI.Binding;

/// <summary>Current blocking overlay visibility and gameplay input state for the game screen.</summary>
public readonly record struct GameOverlayState(
    bool InventoryVisible,
    bool DialogueVisible,
    bool GameOverVisible,
    bool SaveLoadVisible,
    bool MenuVisible,
    bool CanAcceptGameplayInput,
    bool SettingsVisible = false)
{
    /// <summary>Whether any blocking overlay is currently visible.</summary>
    public bool AnyOverlayVisible =>
        InventoryVisible ||
        DialogueVisible ||
        GameOverVisible ||
        SaveLoadVisible ||
        MenuVisible ||
        SettingsVisible;
}
