using System.Windows.Input;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Input;

/// <summary>Routes logical hotkeys to view-model commands without building game rules.</summary>
public sealed class GameHotkeys
{
    private readonly GameViewModel _game;

    /// <summary>Creates a hotkey router for the supplied root game view model.</summary>
    public GameHotkeys(GameViewModel game)
    {
        ArgumentNullException.ThrowIfNull(game);
        _game = game;
    }

    /// <summary>Executes the command mapped to <paramref name="hotkey"/> and returns whether it ran.</summary>
    public bool Handle(GameHotkey hotkey)
    {
        if (_game.Settings.IsOpen)
        {
            return hotkey == GameHotkey.Cancel && Execute(_game.CloseSettingsCommand);
        }

        if (_game.GameOver.IsOpen)
        {
            return hotkey == GameHotkey.Cancel && CancelTopOverlay();
        }

        return hotkey switch
        {
            GameHotkey.Walk => Execute(_game.Toolbar.SelectWalkCommand),
            GameHotkey.Use => Execute(_game.Toolbar.SelectUseCommand),
            GameHotkey.Look => Execute(_game.Toolbar.SelectLookCommand),
            GameHotkey.QuickItem => Execute(_game.Toolbar.SelectQuickItemCommand),
            GameHotkey.Inventory => Execute(_game.Inventory.ToggleCommand),
            GameHotkey.Menu => Execute(_game.ToggleMenuCommand),
            GameHotkey.SaveLoad => OpenSaveLoad(),
            GameHotkey.ContinueDialogue => Execute(_game.Dialogue.ContinueCommand),
            GameHotkey.Cancel => CancelTopOverlay(),
            _ => false
        };
    }

    private static bool Execute(ICommand command)
    {
        if (!command.CanExecute(null))
        {
            return false;
        }

        command.Execute(null);
        return true;
    }

    private bool OpenSaveLoad()
    {
        _game.CloseMenuCommand.Execute(null);
        if (!_game.CanOpenSaveLoad)
        {
            return false;
        }

        return Execute(_game.SaveLoad.OpenCommand);
    }

    private bool CancelTopOverlay()
    {
        if (_game.Settings.IsOpen)
        {
            return Execute(_game.CloseSettingsCommand);
        }

        if (_game.SaveLoad.IsOpen)
        {
            return Execute(_game.SaveLoad.CloseCommand);
        }

        if (_game.Inventory.IsOpen)
        {
            return Execute(_game.Inventory.CloseCommand);
        }

        if (_game.IsMenuOpen)
        {
            return Execute(_game.CloseMenuCommand);
        }

        return false;
    }
}
