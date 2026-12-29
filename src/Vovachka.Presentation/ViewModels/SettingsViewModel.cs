using System.Windows.Input;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Owns shared settings overlay state, localization selection, and labels.</summary>
public sealed class SettingsViewModel : BaseViewModel
{
    private readonly ILocalizationService _localization;
    private readonly Action? _openStateChanged;
    private readonly Func<bool>? _canOpen;
    private readonly RelayCommand _openCommand;
    private readonly RelayCommand _closeCommand;
    private readonly RelayCommand<string> _selectLanguageCommand;
    private bool _isAttached;
    private bool _isOpen;
    private string _titleLabel;
    private string _languageLabel;
    private string _closeLabel;

    /// <summary>Creates the settings view model for the supplied localization service.</summary>
    public SettingsViewModel(
        ILocalizationService localization,
        Action? openStateChanged = null,
        Func<bool>? canOpen = null)
    {
        ArgumentNullException.ThrowIfNull(localization);
        _localization = localization;
        _openStateChanged = openStateChanged;
        _canOpen = canOpen;
        _titleLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SettingsTitle);
        _languageLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SettingsLanguage);
        _closeLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SettingsClose);
        _openCommand = new RelayCommand(Open, () => !IsOpen && CanOpen());
        _closeCommand = new RelayCommand(Close, () => IsOpen);
        _selectLanguageCommand = new RelayCommand<string>(SelectLanguage, CanSelectLanguage);
        OpenCommand = _openCommand;
        CloseCommand = _closeCommand;
        SelectLanguageCommand = _selectLanguageCommand;
    }

    /// <summary>Whether the settings overlay is open.</summary>
    public bool IsOpen
    {
        get => _isOpen;
        private set
        {
            if (_isOpen == value)
            {
                return;
            }

            SetProperty(ref _isOpen, value, nameof(IsOpen));
            _openCommand.RaiseCanExecuteChanged();
            _closeCommand.RaiseCanExecuteChanged();
            _openStateChanged?.Invoke();
        }
    }

    /// <summary>Languages available for selection.</summary>
    public IReadOnlyList<Language> Languages => _localization.Languages ?? [];

    /// <summary>Currently selected language from the shared localization service.</summary>
    public Language? SelectedLanguage => _localization.ActiveLanguage;

    /// <summary>Available language options with their current selection state.</summary>
    public IReadOnlyList<SettingsLanguageOption> LanguageOptions
    {
        get
        {
            var languages = _localization.Languages ?? [];
            var selected = _localization.ActiveLanguage;
            var options = new List<SettingsLanguageOption>(languages.Count);
            foreach (var language in languages)
            {
                options.Add(new SettingsLanguageOption(
                    language.Code,
                    language.Name ?? language.Code,
                    string.Equals(language.Code, selected?.Code, StringComparison.Ordinal)));
            }

            return options;
        }
    }

    /// <summary>Localized settings overlay title.</summary>
    public string TitleLabel
    {
        get => _titleLabel;
        private set => SetProperty(ref _titleLabel, value);
    }

    /// <summary>Localized language selector label.</summary>
    public string LanguageLabel
    {
        get => _languageLabel;
        private set => SetProperty(ref _languageLabel, value);
    }

    /// <summary>Localized settings close label.</summary>
    public string CloseLabel
    {
        get => _closeLabel;
        private set => SetProperty(ref _closeLabel, value);
    }

    /// <summary>Opens the settings overlay.</summary>
    public ICommand OpenCommand { get; }

    /// <summary>Closes the settings overlay.</summary>
    public ICommand CloseCommand { get; }

    /// <summary>Selects a language by its language code.</summary>
    public ICommand SelectLanguageCommand { get; }

    /// <inheritdoc />
    public override void AttachHandlers()
    {
        base.AttachHandlers();
        if (_isAttached)
        {
            return;
        }

        _localization.LanguageChanged += OnLanguageChanged;
        _isAttached = true;
        RefreshLocalization();
    }

    /// <inheritdoc />
    public override void DetachHandlers()
    {
        if (_isAttached)
        {
            _localization.LanguageChanged -= OnLanguageChanged;
            _isAttached = false;
        }

        base.DetachHandlers();
    }

    /// <summary>Opens the settings overlay when its host allows it.</summary>
    public void Open()
    {
        if (CanOpen())
        {
            IsOpen = true;
        }
    }

    /// <summary>Closes the settings overlay.</summary>
    public void Close() => IsOpen = false;

    internal void RaiseCommandStates()
    {
        _openCommand.RaiseCanExecuteChanged();
        _closeCommand.RaiseCanExecuteChanged();
        _selectLanguageCommand.RaiseCanExecuteChanged();
    }

    private bool CanOpen() => _canOpen?.Invoke() ?? true;

    /// <summary>Selects an available language by its code and applies it immediately.</summary>
    public void SelectLanguage(string languageCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(languageCode);
        var languages = _localization.Languages ?? [];
        var language = languages.Find(item =>
            string.Equals(item.Code, languageCode, StringComparison.Ordinal));
        if (language is null)
        {
            return;
        }

        _localization.SetActiveLanguage(language);
    }

    private bool CanSelectLanguage(string languageCode)
    {
        if (string.IsNullOrWhiteSpace(languageCode))
        {
            return false;
        }

        var languages = _localization.Languages ?? [];
        return languages.Exists(item =>
            string.Equals(item.Code, languageCode, StringComparison.Ordinal));
    }

    private void RefreshLocalization()
    {
        TitleLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SettingsTitle);
        LanguageLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SettingsLanguage);
        CloseLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SettingsClose);
        NotifyPropertyChanged(nameof(SelectedLanguage));
        NotifyPropertyChanged(nameof(LanguageOptions));
        _selectLanguageCommand.RaiseCanExecuteChanged();
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshLocalization();
}
