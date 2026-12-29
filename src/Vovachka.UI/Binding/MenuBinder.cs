using System.ComponentModel;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Binds pause menu state and actions to an <see cref="IMenuVisual"/>.</summary>
public sealed class MenuBinder : IDisposable
{
    private readonly GameViewModel _game;
    private readonly IMenuVisual _visual;
    private readonly BindingScope _scope = new();
    private bool _isAttached;

    /// <summary>Creates a pause menu binder for the supplied game view model and visual target.</summary>
    public MenuBinder(GameViewModel game, IMenuVisual visual)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(visual);
        _game = game;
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
        _scope.AddPropertyChanged(_game, OnGamePropertyChanged);
        _visual.ResumeClicked += Resume;
        _visual.SaveLoadClicked += OpenSaveLoad;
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
        _visual.ResumeClicked -= Resume;
        _visual.SaveLoadClicked -= OpenSaveLoad;
        _visual.SettingsClicked -= OpenSettings;
        _scope.Clear();
    }

    /// <summary>Closes the pause menu and resumes the game.</summary>
    public void Resume() => _game.CloseMenuCommand.Execute(null);

    /// <summary>Closes the pause menu and opens the save/load overlay.</summary>
    public void OpenSaveLoad()
    {
        if (_game.IsMenuOpen)
        {
            _game.CloseMenuCommand.Execute(null);
        }

        _game.SaveLoad.OpenCommand.Execute(null);
    }

    /// <summary>Opens the shared settings overlay from the pause menu.</summary>
    public void OpenSettings() => _game.OpenSettingsCommand.Execute(null);

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        GC.SuppressFinalize(this);
    }

    private void ApplyAll()
    {
        _visual.SetVisible(_game.IsMenuOpen && !_game.IsSettingsOpen);
        _visual.SetLabels(new MenuLabels(
            _game.MenuTitle,
            _game.ResumeLabel,
            _game.SaveLoadLabel,
            _game.SettingsLabel));
    }

    private void OnGamePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(GameViewModel.IsMenuOpen)
            or nameof(GameViewModel.IsSettingsOpen)
            or nameof(GameViewModel.MenuTitle)
            or nameof(GameViewModel.ResumeLabel)
            or nameof(GameViewModel.SaveLoadLabel)
            or nameof(GameViewModel.SettingsLabel))
        {
            ApplyAll();
        }
    }
}
