using Microsoft.Xna.Framework.Input;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI;
using Sanet.Vovachka.UI.Input;

namespace Sanet.Vovachka.Monogame;

internal sealed class MonogameInputAdapter
{
    private KeyboardState _previousKeyboardState;

    public void Update(GameViewModel game, UiShell shell)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(shell);
        var current = Keyboard.GetState();
        foreach (var key in current.GetPressedKeys())
        {
            if (_previousKeyboardState.IsKeyDown(key))
            {
                continue;
            }

            if (MapKey(key, game) is { } hotkey)
            {
                shell.HandleHotkey(hotkey);
            }
        }

        _previousKeyboardState = current;
    }

    private static GameHotkey? MapKey(Keys key, GameViewModel game) => key switch
    {
        Keys.W or Keys.D1 or Keys.NumPad1 => GameHotkey.Walk,
        Keys.U or Keys.D2 or Keys.NumPad2 => GameHotkey.Use,
        Keys.L or Keys.D3 or Keys.NumPad3 => GameHotkey.Look,
        Keys.I => GameHotkey.Inventory,
        Keys.M => GameHotkey.Menu,
        Keys.F5 => GameHotkey.SaveLoad,
        Keys.Space => GameHotkey.AdvanceMessage,
        Keys.Back => GameHotkey.SkipMessage,
        Keys.Enter => game.Dialogue.IsActive ? GameHotkey.ContinueDialogue : GameHotkey.AdvanceMessage,
        Keys.Escape => GameHotkey.Cancel,
        _ => null
    };
}
