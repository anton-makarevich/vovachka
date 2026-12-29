using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal sealed record GameViewModelComponents(
    GameSessionHost Host,
    ToolbarViewModel Toolbar,
    SceneViewModel Scene,
    InventoryViewModel Inventory,
    MessageLogViewModel MessageLog,
    DialogueViewModel Dialogue,
    SaveLoadViewModel SaveLoad,
    MenuViewModel Menu,
    SettingsViewModel Settings,
    GameOverViewModel GameOver);
