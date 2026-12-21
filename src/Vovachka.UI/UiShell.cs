using Gum.DataTypes;
using Gum.Forms.Controls;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Input;
using Sanet.Vovachka.UI.Screens;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI;

/// <summary>Top-level Gum UI shell that owns the main menu and game screens.</summary>
public sealed class UiShell : IDisposable
{
    private readonly Panel _root;
    private readonly MainMenuScreen _mainMenu;
    private readonly GameScreen _game;
    private UiScreenKind _activeScreen = UiScreenKind.None;
    private bool _isDisposed;

    /// <summary>Creates the shell screens. Construct after the Gum renderer has been initialized.</summary>
    public UiShell(GameViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        _root = new Panel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.DesignWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ShellHeight,
            IsVisible = false
        };
        _mainMenu = new MainMenuScreen(viewModel);
        _game = new GameScreen(viewModel);
        _root.AddChild(_mainMenu.Root);
        _root.AddChild(_game.Root);
        _mainMenu.GameStarted += OnGameStarted;
    }

    /// <summary>Root Gum element for the host to add to its Gum root layer.</summary>
    public FrameworkElement Root => _root;

    /// <summary>Currently active top-level screen.</summary>
    public UiScreenKind ActiveScreen => _activeScreen;

    /// <summary>Minimal main menu screen.</summary>
    public MainMenuScreen MainMenu => _mainMenu;

    /// <summary>Game/room screen.</summary>
    public GameScreen GameScreen => _game;

    /// <summary>Snapshot of active game overlays and gameplay input state.</summary>
    public GameOverlayState OverlayState => _game.OverlayState;

    /// <summary>Adds the shell root to the active Gum root layer.</summary>
    public void AttachToRoot() => _root.AddToRoot();

    /// <summary>Removes the shell root from the active Gum root layer.</summary>
    public void DetachFromRoot() => _root.Visual.RemoveFromRoot();

    /// <summary>Shows the main menu screen and hides the game screen.</summary>
    public void ShowMainMenu()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        _game.Hide();
        _mainMenu.Show();
        _root.IsVisible = true;
        _activeScreen = UiScreenKind.MainMenu;
    }

    /// <summary>Shows the game screen and hides the main menu.</summary>
    public void ShowGame()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        _mainMenu.Hide();
        _game.Show();
        _root.IsVisible = true;
        _activeScreen = UiScreenKind.Game;
    }

    /// <summary>Routes a logical hotkey when the game screen is active.</summary>
    public bool HandleHotkey(GameHotkey hotkey) =>
        _activeScreen == UiScreenKind.Game && _game.HandleHotkey(hotkey);

    /// <inheritdoc />
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        _mainMenu.GameStarted -= OnGameStarted;
        _mainMenu.Dispose();
        _game.Dispose();
        _root.Visual.RemoveFromRoot();
        GC.SuppressFinalize(this);
    }

    private void OnGameStarted(object? sender, EventArgs e) => ShowGame();
}
