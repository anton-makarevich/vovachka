namespace Sanet.Vovachka.UI.Input;

/// <summary>Logical game hotkeys that the host can map from platform keyboard input.</summary>
public enum GameHotkey
{
    /// <summary>Selects the walk verb.</summary>
    Walk,

    /// <summary>Selects the use verb.</summary>
    Use,

    /// <summary>Selects the look verb.</summary>
    Look,

    /// <summary>Toggles the inventory overlay.</summary>
    Inventory,

    /// <summary>Toggles the pause menu overlay.</summary>
    Menu,

    /// <summary>Opens the save/load overlay.</summary>
    SaveLoad,

    /// <summary>Advances the current message.</summary>
    AdvanceMessage,

    /// <summary>Skips queued messages.</summary>
    SkipMessage,

    /// <summary>Continues the active dialogue line.</summary>
    ContinueDialogue,

    /// <summary>Closes the topmost dismissible overlay.</summary>
    Cancel
}
