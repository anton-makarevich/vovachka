using System.ComponentModel;
using System.Windows.Input;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Binds shared settings state and actions to an <see cref="ISettingsVisual"/>.</summary>
public sealed class SettingsBinder : IDisposable
{
    private readonly SettingsViewModel _viewModel;
    private readonly ISettingsVisual _visual;
    private readonly BindingScope _scope = new();
    private bool _isAttached;

    /// <summary>Creates a settings binder for the supplied view model and visual target.</summary>
    public SettingsBinder(SettingsViewModel viewModel, ISettingsVisual visual)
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
        _visual.CloseClicked += Close;
        _visual.LanguageSelected += SelectLanguage;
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
        _visual.CloseClicked -= Close;
        _visual.LanguageSelected -= SelectLanguage;
        _scope.Clear();
    }

    /// <summary>Opens the settings overlay.</summary>
    public void Open() => Execute(_viewModel.OpenCommand);

    /// <summary>Closes the settings overlay.</summary>
    public void Close() => Execute(_viewModel.CloseCommand);

    /// <summary>Selects a language by its code.</summary>
    public void SelectLanguage(string languageCode) =>
        _viewModel.SelectLanguageCommand.Execute(languageCode);

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        GC.SuppressFinalize(this);
    }

    private static void Execute(ICommand? command) => command?.Execute(null);

    private void ApplyAll()
    {
        _visual.SetVisible(_viewModel.IsOpen);
        _visual.SetLabels(new SettingsLabels(
            _viewModel.TitleLabel,
            _viewModel.LanguageLabel,
            _viewModel.CloseLabel));
        var languageOptions = _viewModel.LanguageOptions;
        var options = new List<SettingsLanguageVisualState>(languageOptions.Count);
        foreach (var option in languageOptions)
        {
            options.Add(new SettingsLanguageVisualState(
                option.Code,
                option.DisplayName,
                option.IsSelected));
        }

        _visual.SetLanguages(options);
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) => ApplyAll();
}
