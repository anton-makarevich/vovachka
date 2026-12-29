using System.ComponentModel;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Binds Game Over state and actions to an <see cref="IGameOverVisual"/>.</summary>
public sealed class GameOverBinder : IDisposable
{
    private readonly GameOverViewModel _viewModel;
    private readonly IGameOverVisual _visual;
    private readonly BindingScope _scope = new();
    private bool _isAttached;

    /// <summary>Creates a Game Over binder for the supplied view model and visual target.</summary>
    public GameOverBinder(GameOverViewModel viewModel, IGameOverVisual visual)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        ArgumentNullException.ThrowIfNull(visual);
        _viewModel = viewModel;
        _visual = visual;
    }

    /// <summary>Whether this binder is attached to the view model and visual target.</summary>
    public bool IsAttached => _isAttached;

    /// <summary>Subscribes to view-model and visual input events and applies the current state.</summary>
    public void Attach()
    {
        if (_isAttached)
        {
            return;
        }

        _isAttached = true;
        _scope.AddPropertyChanged(_viewModel, OnPropertyChanged);
        _visual.LoadClicked += Load;
        _visual.MainMenuClicked += MainMenu;
        _visual.ExitClicked += Exit;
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
        _visual.LoadClicked -= Load;
        _visual.MainMenuClicked -= MainMenu;
        _visual.ExitClicked -= Exit;
        _scope.Clear();
    }

    /// <summary>Opens the save/load overlay from the Game Over screen.</summary>
    public void Load() => _viewModel.LoadCommand.Execute(null);

    /// <summary>Navigates back to the main menu screen.</summary>
    public void MainMenu() => _viewModel.MainMenuCommand.Execute(null);

    /// <summary>Requests application shutdown.</summary>
    public void Exit() => _viewModel.ExitCommand.Execute(null);

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        GC.SuppressFinalize(this);
    }

    private void ApplyAll()
    {
        _visual.SetVisible(_viewModel.IsOpen);
        _visual.SetLabels(new GameOverLabels(
            _viewModel.Title,
            _viewModel.Reason,
            _viewModel.LoadLabel,
            _viewModel.MainMenuLabel,
            _viewModel.ExitLabel));
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(GameOverViewModel.IsOpen)
            or nameof(GameOverViewModel.Title)
            or nameof(GameOverViewModel.Reason)
            or nameof(GameOverViewModel.LoadLabel)
            or nameof(GameOverViewModel.MainMenuLabel)
            or nameof(GameOverViewModel.ExitLabel))
        {
            ApplyAll();
        }
    }
}
