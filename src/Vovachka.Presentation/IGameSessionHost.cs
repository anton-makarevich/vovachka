using Sanet.Localization;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

/// <summary>Presentation-internal bridge between child view models and the game host.</summary>
public interface IGameSessionHost
{
    /// <summary>Game facade owning the active quest session.</summary>
    VovachkaQuest Quest { get; }

    /// <summary>Injected localization service.</summary>
    ILocalizationService Localization { get; }

    /// <summary>Toolbar view model owning active verb and tool state.</summary>
    ToolbarViewModel Toolbar { get; }

    /// <summary>Whether gameplay input is currently locked.</summary>
    bool InputLocked { get; }

    /// <summary>Whether the session is running and accepts scene input.</summary>
    bool CanAcceptGameplayInput { get; }

    /// <summary>Whether inventory item interactions may execute right now.</summary>
    bool CanInteractWithInventory { get; }

    /// <summary>Whether the inventory overlay may open right now.</summary>
    bool CanOpenInventory { get; }

    /// <summary>Whether the menu overlay may open right now.</summary>
    bool CanOpenMenu { get; }

    /// <summary>Whether the save/load overlay may open right now.</summary>
    bool CanOpenSaveLoad { get; }

    /// <summary>Whether the shared settings overlay is open.</summary>
    bool IsSettingsOpen { get; }

    /// <summary>Whether the settings overlay may open right now.</summary>
    bool CanOpenSettings { get; }

    /// <summary>Notifies the host that an asynchronous save/load operation busy state changed.</summary>
    void OnOperationStateChanged();

    /// <summary>Notifies the host that an overlay visibility flag changed.</summary>
    void OnOverlayStateChanged();

    /// <summary>Notifies the host that the shared settings overlay state changed.</summary>
    void OnSettingsStateChanged();

    /// <summary>Executes a session command and routes its outcome through presentation.</summary>
    InteractionOutcome Execute(Func<QuestSession, InteractionOutcome> command);

    /// <summary>Notifies the host that the active verb or tool changed.</summary>
    void OnToolSelectionChanged();

    /// <summary>Notifies the host that the active quest session was replaced.</summary>
    void OnSessionReplaced();

    /// <summary>Builds the rejection outcome for gameplay input that cannot be accepted.</summary>
    InteractionOutcome RejectInput();

    /// <summary>Opens the save/load overlay.</summary>
    void OpenSaveLoad();

    /// <summary>Navigates back to the main menu screen.</summary>
    Task NavigateToMainMenuAsync();

    /// <summary>Requests application shutdown through the host abstraction.</summary>
    void RequestExit();
}
