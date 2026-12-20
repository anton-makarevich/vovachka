using Gum.Forms.Controls;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;

namespace Sanet.Vovachka.UI.Screens;

/// <summary>Gum minimal main menu screen with new game and continue actions.</summary>
public sealed class MainMenuScreen : IDisposable
{
    private readonly MainMenuView _view;
    private readonly MainMenuScreenBinding _binding;
    private bool _isShown;
    private bool _isDisposed;

    /// <summary>Creates the main menu screen. Construct after the Gum renderer has been initialized.</summary>
    public MainMenuScreen(GameViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        _view = new MainMenuView();
        _view.Root.IsVisible = false;
        _binding = new MainMenuScreenBinding(viewModel, _view);
        _binding.GameStarted += OnGameStarted;
    }

    /// <summary>Raised after new game or continue has been invoked.</summary>
    public event EventHandler? GameStarted;

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _view.Root;

    /// <summary>Screen binding and input adapter.</summary>
    public MainMenuScreenBinding Binding => _binding;

    /// <summary>Whether the screen is currently shown.</summary>
    public bool IsShown => _isShown;

    /// <summary>Attaches view-model handlers, input bindings, and makes the screen visible.</summary>
    public void Show()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (_isShown)
        {
            return;
        }

        _isShown = true;
        _view.Root.IsVisible = true;
        _binding.Attach();
    }

    /// <summary>Detaches view-model handlers, input bindings, and hides the screen.</summary>
    public void Hide()
    {
        if (!_isShown)
        {
            return;
        }

        _isShown = false;
        _binding.Detach();
        _view.Root.IsVisible = false;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        Hide();
        _binding.GameStarted -= OnGameStarted;
        _binding.Dispose();
        _view.Root.Visual.RemoveFromRoot();
        GC.SuppressFinalize(this);
    }

    private void OnGameStarted(object? sender, EventArgs e) => GameStarted?.Invoke(this, EventArgs.Empty);
}
