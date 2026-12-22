using System.ComponentModel;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Binds the minimal main menu state and actions to an <see cref="IMainMenuVisual"/>.</summary>
public sealed class MainMenuBinder : IDisposable
{
    private readonly GameViewModel _game;
    private readonly IMainMenuVisual _visual;
    private readonly BindingScope _scope = new();
    private bool _isAttached;
    private bool _isContinuing;
    private int _attachmentId;

    /// <summary>Creates a main menu binder for the supplied game view model and visual target.</summary>
    public MainMenuBinder(GameViewModel game, IMainMenuVisual visual)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(visual);
        _game = game;
        _visual = visual;
    }

    /// <summary>Raised after a new game action or a successful continue action.</summary>
    public event EventHandler? GameStarted;

    /// <summary>Whether this binder is attached to the view model and visual target.</summary>
    public bool IsAttached => _isAttached;

    /// <summary>Whether a continue operation is currently pending.</summary>
    public bool IsContinuing => _isContinuing;

    /// <summary>Subscribes to view-model and visual input events and applies the current state.</summary>
    public void Attach()
    {
        if (_isAttached)
        {
            return;
        }

        _isAttached = true;
        _attachmentId++;
        _scope.AddPropertyChanged(_game, OnGamePropertyChanged);
        _visual.NewGameClicked += NewGame;
        _visual.ContinueClicked += Continue;
        ApplyAll();
    }

    /// <summary>Unsubscribes all view-model and visual input events.</summary>
    public void Detach()
    {
        if (!_isAttached)
        {
            return;
        }

        _isAttached = false;
        _attachmentId++;
        _visual.NewGameClicked -= NewGame;
        _visual.ContinueClicked -= Continue;
        _scope.Clear();
    }

    /// <summary>Invokes the new game command and signals that the game screen should be shown.</summary>
    public void NewGame()
    {
        _game.NewGameCommand.Execute(null);
        GameStarted?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Starts a continue operation and raises <see cref="GameStarted"/> only on success.</summary>
    public void Continue() => _ = ContinueAsync();

    /// <summary>
    /// Loads the latest save and raises <see cref="GameStarted"/> only when a saved session became
    /// active; failure, cancellation, and superseded loads leave the menu in place.
    /// </summary>
    public async Task<bool> ContinueAsync(CancellationToken cancellationToken = default)
    {
        if (_isContinuing)
        {
            return false;
        }

        _isContinuing = true;
        var attachment = _attachmentId;
        try
        {
            var succeeded = await _game.SaveLoad.ContinueLatestAsync(cancellationToken);
            if (!succeeded || attachment != _attachmentId || !_isAttached)
            {
                return false;
            }

            GameStarted?.Invoke(this, EventArgs.Empty);
            return true;
        }
        finally
        {
            _isContinuing = false;
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        GC.SuppressFinalize(this);
    }

    private void ApplyAll()
    {
        _visual.SetLabels(new MainMenuLabels(
            _game.MainMenuTitle,
            _game.NewGameLabel,
            _game.ContinueLabel));
        _visual.SetStatus(_game.StatusMessage, _game.HasStatus);
    }

    private void OnGamePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(GameViewModel.MainMenuTitle)
            or nameof(GameViewModel.NewGameLabel)
            or nameof(GameViewModel.ContinueLabel)
            or nameof(GameViewModel.StatusMessage)
            or nameof(GameViewModel.HasStatus))
        {
            ApplyAll();
        }
    }
}
