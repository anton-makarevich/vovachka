using System.Windows.Input;
using AsyncAwaitBestPractices.MVVM;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Owns the failure-ending Game Over overlay state, reason, and actions.</summary>
public sealed class GameOverViewModel : BaseViewModel
{
    private readonly IGameSessionHost _host;
    private readonly ILocalizationService _localization;
    private readonly RelayCommand _loadCommand;
    private readonly AsyncCommand _mainMenuCommand;
    private readonly RelayCommand _exitCommand;
    private bool _isAttached;
    private bool _isOpen;
    private bool _isNavigatingMainMenu;
    private EndingId? _endingId;
    private IReadOnlyList<TextKey> _reasonKeys = [];
    private string _title;
    private string _reason = string.Empty;
    private string _loadLabel;
    private string _mainMenuLabel;
    private string _exitLabel;

    /// <summary>Creates the Game Over view model for the supplied host and localization.</summary>
    public GameOverViewModel(IGameSessionHost host, ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(localization);
        _host = host;
        _localization = localization;
        _title = LocalizationHelper.Resolve(_localization, PresentationTexts.GameOverTitle);
        _loadLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.GameOverLoad);
        _mainMenuLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.GameOverMainMenu);
        _exitLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.GameOverExit);
        _loadCommand = new RelayCommand(Load, () => IsOpen);
        _mainMenuCommand = new AsyncCommand(
            NavigateToMainMenuAsync,
            _ => IsOpen && !_isNavigatingMainMenu,
            _ => HandleMainMenuException());
        _exitCommand = new RelayCommand(Exit, () => IsOpen);
        LoadCommand = _loadCommand;
        MainMenuCommand = _mainMenuCommand;
        ExitCommand = _exitCommand;
    }

    /// <summary>Whether the Game Over overlay is currently showing.</summary>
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
            RaiseCommandStates();
            _host.OnOverlayStateChanged();
        }
    }

    /// <summary>Failure ending that opened the Game Over overlay, if any.</summary>
    public EndingId? EndingId
    {
        get => _endingId;
        private set => SetProperty(ref _endingId, value);
    }

    /// <summary>Localized Game Over title.</summary>
    public string Title
    {
        get => _title;
        private set => SetProperty(ref _title, value);
    }

    /// <summary>Localized reason for reaching the failure ending.</summary>
    public string Reason
    {
        get => _reason;
        private set => SetProperty(ref _reason, value);
    }

    /// <summary>Localized load action label.</summary>
    public string LoadLabel
    {
        get => _loadLabel;
        private set => SetProperty(ref _loadLabel, value);
    }

    /// <summary>Localized main menu action label.</summary>
    public string MainMenuLabel
    {
        get => _mainMenuLabel;
        private set => SetProperty(ref _mainMenuLabel, value);
    }

    /// <summary>Localized exit action label.</summary>
    public string ExitLabel
    {
        get => _exitLabel;
        private set => SetProperty(ref _exitLabel, value);
    }

    /// <summary>Opens the save/load overlay from the Game Over screen.</summary>
    public ICommand LoadCommand { get; }

    /// <summary>Navigates back to the main menu screen.</summary>
    public IAsyncCommand MainMenuCommand { get; }

    /// <summary>Requests application shutdown from the Game Over screen.</summary>
    public ICommand ExitCommand { get; }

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

    /// <summary>Opens the save/load flow from the Game Over screen.</summary>
    public void Load()
    {
        if (!IsOpen)
        {
            return;
        }

        _host.OpenSaveLoad();
    }

    /// <summary>Requests application shutdown from the Game Over screen.</summary>
    public void Exit()
    {
        if (!IsOpen)
        {
            return;
        }

        _host.RequestExit();
    }

    internal void SyncFromSession(QuestSession session, VovachkaQuest quest)
    {
        var ending = session.State.Ending is { } endingId
            ? quest.Definition.FindEnding(endingId)
            : null;
        if (session.Status == QuestStatus.Ended &&
            ending is { Kind: EndingKind.Failure })
        {
            Sync(ending.Id, ending.TextSequence ?? []);
            return;
        }

        Sync(null, []);
    }

    internal void Sync(EndingId? endingId, IReadOnlyList<TextKey> reasonKeys)
    {
        EndingId = endingId;
        _reasonKeys = reasonKeys;
        Reason = ResolveReason();
        IsOpen = endingId is not null;
    }

    internal void Reset() => Sync(null, []);

    internal void RefreshLocalization()
    {
        Title = LocalizationHelper.Resolve(_localization, PresentationTexts.GameOverTitle);
        LoadLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.GameOverLoad);
        MainMenuLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.GameOverMainMenu);
        ExitLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.GameOverExit);
        Reason = ResolveReason();
    }

    private string ResolveReason()
    {
        if (_reasonKeys.Count == 0)
        {
            return string.Empty;
        }

        if (_reasonKeys.Count == 1)
        {
            return LocalizationHelper.Resolve(_localization, _reasonKeys[0]);
        }

        var parts = new string[_reasonKeys.Count];
        for (var index = 0; index < _reasonKeys.Count; index++)
        {
            parts[index] = LocalizationHelper.Resolve(_localization, _reasonKeys[index]);
        }

        return string.Join(Environment.NewLine, parts);
    }

    private async Task NavigateToMainMenuAsync()
    {
        if (_isNavigatingMainMenu)
        {
            return;
        }

        _isNavigatingMainMenu = true;
        _mainMenuCommand.RaiseCanExecuteChanged();
        try
        {
            await _host.NavigateToMainMenuAsync();
        }
        finally
        {
            _isNavigatingMainMenu = false;
            _mainMenuCommand.RaiseCanExecuteChanged();
        }
    }

    private void RaiseCommandStates()
    {
        _loadCommand.RaiseCanExecuteChanged();
        _mainMenuCommand.RaiseCanExecuteChanged();
        _exitCommand.RaiseCanExecuteChanged();
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshLocalization();

    private static void HandleMainMenuException()
    {
        // Navigation failures leave the Game Over screen open for another action.
    }
}
