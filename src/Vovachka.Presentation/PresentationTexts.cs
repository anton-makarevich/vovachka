using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation;

/// <summary>Localization keys owned by presentation-level UI feedback.</summary>
public static class PresentationTexts
{
    /// <summary>Generic action failure fallback.</summary>
    public static readonly TextKey ActionFailed = new("ui.action.failed");

    /// <summary>Message shown when there is no save slot to continue from.</summary>
    public static readonly TextKey ContinueNoSave = new("ui.continue.no-save");

    /// <summary>Confirmation prompt for deleting a save slot.</summary>
    public static readonly TextKey DeleteConfirm = new("ui.delete.confirm");

    /// <summary>Status shown after a save slot is deleted.</summary>
    public static readonly TextKey DeleteCompleted = new("ui.delete.completed");

    /// <summary>Error shown when a save slot cannot be deleted.</summary>
    public static readonly TextKey DeleteFailed = new("ui.delete.failed");

    /// <summary>Error shown when a confirmed delete target no longer matches the stored save.</summary>
    public static readonly TextKey DeleteStale = new("ui.delete.stale");

    /// <summary>Status shown after a save is loaded.</summary>
    public static readonly TextKey LoadCompleted = new("ui.load.completed");

    /// <summary>Error shown when a save cannot be loaded.</summary>
    public static readonly TextKey LoadFailed = new("ui.load.failed");

    /// <summary>Error shown when the selected save slot does not exist.</summary>
    public static readonly TextKey LoadMissing = new("ui.load.missing");

    /// <summary>Status shown after an operation is cancelled.</summary>
    public static readonly TextKey OperationCancelled = new("ui.operation.cancelled");

    /// <summary>Status shown after the current game is saved.</summary>
    public static readonly TextKey SaveCompleted = new("ui.save.completed");

    /// <summary>Error shown when the current game cannot be saved.</summary>
    public static readonly TextKey SaveFailed = new("ui.save.failed");

    /// <summary>Placeholder shown when there are no save slots.</summary>
    public static readonly TextKey SavesEmpty = new("ui.saves.empty");

    /// <summary>Error shown when save slots cannot be listed.</summary>
    public static readonly TextKey SavesLoadFailed = new("ui.saves.load-failed");

    /// <summary>Main menu title.</summary>
    public static readonly TextKey MainMenuTitle = new("ui.mainmenu.title");

    /// <summary>Main menu new game action.</summary>
    public static readonly TextKey MainMenuNewGame = new("ui.mainmenu.new-game");

    /// <summary>Main menu continue action.</summary>
    public static readonly TextKey MainMenuContinue = new("ui.mainmenu.continue");

    /// <summary>Main menu settings entry label.</summary>
    public static readonly TextKey MainMenuSettings = new("ui.mainmenu.settings");

    /// <summary>Toolbar inventory button label.</summary>
    public static readonly TextKey ToolbarInventory = new("ui.toolbar.inventory");

    /// <summary>Toolbar menu button label.</summary>
    public static readonly TextKey ToolbarMenu = new("ui.toolbar.menu");

    /// <summary>Toolbar save button label.</summary>
    public static readonly TextKey ToolbarSave = new("ui.toolbar.save");

    /// <summary>Toolbar quick-item shortcut label.</summary>
    public static readonly TextKey ToolbarQuickItem = new("ui.toolbar.quick-item");

    /// <summary>Toolbar score display format.</summary>
    public static readonly TextKey ToolbarScore = new("ui.toolbar.score");

    /// <summary>Inventory panel title.</summary>
    public static readonly TextKey InventoryTitle = new("ui.inventory.title");

    /// <summary>Inventory close button label.</summary>
    public static readonly TextKey InventoryClose = new("ui.inventory.close");

    /// <summary>Inventory clear tool button label.</summary>
    public static readonly TextKey InventoryClearTool = new("ui.inventory.clear-tool");

    /// <summary>Inventory item tool-selection label.</summary>
    public static readonly TextKey InventorySelectTool = new("ui.inventory.select-tool");

    /// <summary>Inventory item look-mode label.</summary>
    public static readonly TextKey InventoryLook = new("ui.inventory.look");

    /// <summary>Dialogue continue button label.</summary>
    public static readonly TextKey DialogueContinue = new("ui.dialogue.continue");

    /// <summary>Save/load panel title.</summary>
    public static readonly TextKey SaveLoadTitle = new("ui.saveload.title");

    /// <summary>Save slot save action.</summary>
    public static readonly TextKey SaveLoadSave = new("ui.saveload.save");

    /// <summary>Save slot load action.</summary>
    public static readonly TextKey SaveLoadLoad = new("ui.saveload.load");

    /// <summary>Save slot delete action.</summary>
    public static readonly TextKey SaveLoadDelete = new("ui.saveload.delete");

    /// <summary>Save slot refresh action.</summary>
    public static readonly TextKey SaveLoadRefresh = new("ui.saveload.refresh");

    /// <summary>Save slot delete confirmation action.</summary>
    public static readonly TextKey SaveLoadConfirmDelete = new("ui.saveload.confirm-delete");

    /// <summary>Save slot delete cancellation action.</summary>
    public static readonly TextKey SaveLoadCancelDelete = new("ui.saveload.cancel-delete");

    /// <summary>Save/load close action.</summary>
    public static readonly TextKey SaveLoadClose = new("ui.saveload.close");

    /// <summary>Menu overlay title.</summary>
    public static readonly TextKey MenuTitle = new("ui.menu.title");

    /// <summary>Menu resume action.</summary>
    public static readonly TextKey MenuResume = new("ui.menu.resume");

    /// <summary>Menu save/load action.</summary>
    public static readonly TextKey MenuSaveLoad = new("ui.menu.save-load");

    /// <summary>Menu settings entry label.</summary>
    public static readonly TextKey MenuSettings = new("ui.menu.settings");

    /// <summary>Settings overlay title.</summary>
    public static readonly TextKey SettingsTitle = new("ui.settings.title");

    /// <summary>Settings language selector label.</summary>
    public static readonly TextKey SettingsLanguage = new("ui.settings.language");

    /// <summary>Settings close action.</summary>
    public static readonly TextKey SettingsClose = new("ui.settings.close");

    /// <summary>Game Over overlay title.</summary>
    public static readonly TextKey GameOverTitle = new("ui.gameover.title");

    /// <summary>Game Over load action.</summary>
    public static readonly TextKey GameOverLoad = new("ui.gameover.load");

    /// <summary>Game Over main menu action.</summary>
    public static readonly TextKey GameOverMainMenu = new("ui.gameover.main-menu");

    /// <summary>Game Over exit action.</summary>
    public static readonly TextKey GameOverExit = new("ui.gameover.exit");
}
