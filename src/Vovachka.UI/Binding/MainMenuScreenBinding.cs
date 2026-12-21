using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Owns the main-menu binder and the root view-model lifecycle.</summary>
public sealed class MainMenuScreenBinding : IDisposable
{
    private readonly GameViewModel _viewModel;
    private readonly MainMenuBinder _binder;
    private bool _isAttached;

    /// <summary>Creates the main menu binding for the supplied root view model.</summary>
    public MainMenuScreenBinding(GameViewModel viewModel, IMainMenuVisual visual)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        _viewModel = viewModel;
        _binder = new MainMenuBinder(viewModel, visual);
        _binder.GameStarted += OnGameStarted;
    }

    /// <summary>Raised after a new game or continue action has been invoked.</summary>
    public event EventHandler? GameStarted;

    /// <summary>Whether the screen binding is attached.</summary>
    public bool IsAttached => _isAttached;

    /// <summary>Whether a continue operation is currently pending.</summary>
    public bool IsContinuing => _binder.IsContinuing;

    /// <summary>Attaches view-model handlers and the main menu binder.</summary>
    public void Attach()
    {
        if (_isAttached)
        {
            return;
        }

        _isAttached = true;
        _viewModel.AttachHandlers();
        _binder.Attach();
    }

    /// <summary>Detaches the main menu binder and view-model handlers.</summary>
    public void Detach()
    {
        if (!_isAttached)
        {
            return;
        }

        _isAttached = false;
        _binder.Detach();
        _viewModel.DetachHandlers();
    }

    /// <summary>Invokes the new game action.</summary>
    public void NewGame() => _binder.NewGame();

    /// <summary>Starts the continue action; navigation happens only after it succeeds.</summary>
    public void Continue() => _binder.Continue();

    /// <summary>Continues the latest save and reports whether the game screen should be shown.</summary>
    public Task<bool> ContinueAsync(CancellationToken cancellationToken = default) =>
        _binder.ContinueAsync(cancellationToken);

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        _binder.GameStarted -= OnGameStarted;
        _binder.Dispose();
        GC.SuppressFinalize(this);
    }

    private void OnGameStarted(object? sender, EventArgs e) => GameStarted?.Invoke(this, EventArgs.Empty);
}
