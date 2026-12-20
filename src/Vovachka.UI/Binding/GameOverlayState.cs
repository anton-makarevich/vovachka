namespace Sanet.Vovachka.UI.Binding;

/// <summary>Current overlay visibility and gameplay input state for the game screen.</summary>
public readonly record struct GameOverlayState(
    bool InventoryVisible,
    bool MessageVisible,
    bool DialogueVisible,
    bool SaveLoadVisible,
    bool MenuVisible,
    bool CanAcceptGameplayInput)
{
    /// <summary>Whether any overlay is currently visible.</summary>
    public bool AnyOverlayVisible =>
        InventoryVisible || MessageVisible || DialogueVisible || SaveLoadVisible || MenuVisible;
}
