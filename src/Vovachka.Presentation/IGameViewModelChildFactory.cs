using Sanet.Localization;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

/// <summary>Creates the child view models wired into a <see cref="GameViewModel"/>.</summary>
public interface IGameViewModelChildFactory
{
    /// <summary>Creates the toolbar view model.</summary>
    ToolbarViewModel CreateToolbar(IGameSessionHost host, ILocalizationService localization);

    /// <summary>Creates the scene view model.</summary>
    SceneViewModel CreateScene(IGameSessionHost host, ILocalizationService localization);

    /// <summary>Creates the inventory view model.</summary>
    InventoryViewModel CreateInventory(IGameSessionHost host, ILocalizationService localization);

    /// <summary>Creates the side-rail event feed view model.</summary>
    MessageLogViewModel CreateMessageLog(ILocalizationService localization);

    /// <summary>Creates the dialogue view model.</summary>
    DialogueViewModel CreateDialogue(IGameSessionHost host, ILocalizationService localization);

    /// <summary>Creates the save/load view model.</summary>
    SaveLoadViewModel CreateSaveLoad(IGameSessionHost host, ILocalizationService localization);

    /// <summary>Creates the pause menu view model.</summary>
    MenuViewModel CreateMenu(IGameSessionHost host);

    /// <summary>Creates the shared settings view model.</summary>
    SettingsViewModel CreateSettings(IGameSessionHost host, ILocalizationService localization);

    /// <summary>Creates the Game Over view model.</summary>
    GameOverViewModel CreateGameOver(IGameSessionHost host, ILocalizationService localization);
}
