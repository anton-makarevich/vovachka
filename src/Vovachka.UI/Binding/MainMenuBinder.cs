using System.ComponentModel;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Binds the minimal main menu state and actions to an <see cref="IMainMenuVisual"/>.</summary>
public sealed class MainMenuBinder : IDisposable
{
    private readonly MainMenuViewModel _viewModel;
    private readonly IMainMenuVisual _visual;
    private readonly BindingScope _scope = new();
    private bool _isAttached;

    /// <summary>Creates a main menu binder for the supplied view model and visual target.</summary>
    public MainMenuBinder(MainMenuViewModel viewModel, IMainMenuVisual visual)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        ArgumentNullException.ThrowIfNull(visual);
        _viewModel = viewModel;
        _visual = visual;
    }

    /// <summary>Whether this binder is attached to the view model and visual target.</summary>
    public bool IsAttached => _isAttached;

    /// <summary>Whether a continue operation is currently pending.</summary>
    public bool IsContinuing => _viewModel.IsBusy;

    /// <summary>Subscribes to view-model and visual input events and applies the current state.</summary>
    public void Attach()
    {
        if (_isAttached)
        {
            return;
        }

        _isAttached = true;
        _scope.AddPropertyChanged(_viewModel, OnPropertyChanged);
        _visual.NewGameClicked += NewGame;
        _visual.ContinueClicked += Continue;
        _visual.SettingsClicked += OpenSettings;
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
        _visual.NewGameClicked -= NewGame;
        _visual.ContinueClicked -= Continue;
        _visual.SettingsClicked -= OpenSettings;
        _scope.Clear();
    }

    /// <summary>Invokes the new game command unless settings are open.</summary>
    public void NewGame()
    {
        if (!_viewModel.Settings.IsOpen)
        {
            _viewModel.NewGameCommand.Execute(null);
        }
    }

    /// <summary>Starts a new game through the view model unless settings are open.</summary>
    public Task<bool> NewGameAsync(CancellationToken cancellationToken = default) =>
        _viewModel.Settings.IsOpen
            ? Task.FromResult(false)
            : _viewModel.NewGameAsync(cancellationToken);

    /// <summary>Invokes the continue command unless settings are open.</summary>
    public void Continue()
    {
        if (!_viewModel.Settings.IsOpen)
        {
            _viewModel.ContinueCommand.Execute(null);
        }
    }

    /// <summary>Continues the latest save through the view model unless settings are open.</summary>
    public Task<bool> ContinueAsync(CancellationToken cancellationToken = default) =>
        _viewModel.Settings.IsOpen
            ? Task.FromResult(false)
            : _viewModel.ContinueLatestAsync(cancellationToken);

    /// <summary>Opens the shared settings overlay.</summary>
    public void OpenSettings()
    {
        if (!_viewModel.Settings.IsOpen)
        {
            _viewModel.OpenSettingsCommand.Execute(null);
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
            _viewModel.MainMenuTitle,
            _viewModel.NewGameLabel,
            _viewModel.ContinueLabel,
            _viewModel.SettingsLabel));
        _visual.SetStatus(_viewModel.StatusMessage, _viewModel.HasStatus);
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(MainMenuViewModel.MainMenuTitle)
            or nameof(MainMenuViewModel.NewGameLabel)
            or nameof(MainMenuViewModel.ContinueLabel)
            or nameof(MainMenuViewModel.SettingsLabel)
            or nameof(MainMenuViewModel.StatusMessage)
            or nameof(MainMenuViewModel.HasStatus))
        {
            ApplyAll();
        }
    }
}
