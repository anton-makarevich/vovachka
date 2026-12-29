using System.Windows.Input;
using AsyncAwaitBestPractices.MVVM;
using Sanet.Localization;
using Sanet.MVVM.Core.Services;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Owns main-menu state and navigates to the game screen.</summary>
public sealed class MainMenuViewModel : BaseViewModel, IDisposable
{
    private readonly VovachkaQuest _quest;
    private readonly ILocalizationService _localization;
    private readonly AsyncCommand _continueCommand;
    private bool _isAttached;
    private CancellationTokenSource? _lifetimeCts;
    private CancellationTokenSource? _operationCts;
    private int _operationVersion;
    private int? _navigatingOperationId;
    private TextKey? _statusMessageKey;
    private string? _statusMessage;
    private string _mainMenuTitle;
    private string _newGameLabel;
    private string _continueLabel;
    private string _settingsLabel;

    /// <summary>Creates the main-menu view model using the default child view models.</summary>
    public MainMenuViewModel(VovachkaQuest quest, ILocalizationService localization)
        : this(quest, localization, DefaultMainMenuViewModelChildFactory.Instance)
    {
    }

    /// <summary>Creates the main-menu view model with the supplied child factory.</summary>
    public MainMenuViewModel(
        VovachkaQuest quest,
        ILocalizationService localization,
        IMainMenuViewModelChildFactory childFactory)
    {
        ArgumentNullException.ThrowIfNull(quest);
        ArgumentNullException.ThrowIfNull(localization);
        ArgumentNullException.ThrowIfNull(childFactory);
        _quest = quest;
        _localization = localization;
        _mainMenuTitle = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuTitle);
        _newGameLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuNewGame);
        _continueLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuContinue);
        _settingsLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuSettings);
        Settings = childFactory.CreateSettings(localization, () => !IsBusy);
        NewGameCommand = new AsyncCommand(
            () => NewGameAsync(CancellationToken.None),
            _ => true,
            _ => HandleCommandException(PresentationTexts.ActionFailed));
        _continueCommand = new AsyncCommand(
            ContinueCommandAsync,
            _ => !IsBusy,
            _ => HandleCommandException(PresentationTexts.LoadFailed));
        ContinueCommand = _continueCommand;
    }

    /// <summary>Localized main menu title.</summary>
    public string MainMenuTitle
    {
        get => _mainMenuTitle;
        private set => SetProperty(ref _mainMenuTitle, value);
    }

    /// <summary>Localized main menu new game label.</summary>
    public string NewGameLabel
    {
        get => _newGameLabel;
        private set => SetProperty(ref _newGameLabel, value);
    }

    /// <summary>Localized main menu continue label.</summary>
    public string ContinueLabel
    {
        get => _continueLabel;
        private set => SetProperty(ref _continueLabel, value);
    }

    /// <summary>Localized main menu settings entry label.</summary>
    public string SettingsLabel
    {
        get => _settingsLabel;
        private set => SetProperty(ref _settingsLabel, value);
    }

    /// <summary>Shared settings overlay state.</summary>
    public SettingsViewModel Settings { get; }

    /// <summary>Localization key for the latest main menu status message, if any.</summary>
    public TextKey? StatusMessageKey => _statusMessageKey;

    /// <summary>Localized latest main menu status message.</summary>
    public string? StatusMessage
    {
        get => _statusMessage;
        private set
        {
            SetProperty(ref _statusMessage, value, nameof(StatusMessage));
            NotifyPropertyChanged(nameof(HasStatus));
        }
    }

    /// <summary>Whether a main menu status message is present.</summary>
    public bool HasStatus => StatusMessage is not null;

    /// <summary>Starts a new game and navigates to the game screen.</summary>
    public IAsyncCommand NewGameCommand { get; }

    /// <summary>Loads the latest save and navigates to the game screen on success.</summary>
    public IAsyncCommand ContinueCommand { get; }

    /// <summary>Opens the settings overlay.</summary>
    public ICommand OpenSettingsCommand => Settings.OpenCommand;

    /// <summary>Closes the settings overlay.</summary>
    public ICommand CloseSettingsCommand => Settings.CloseCommand;

    /// <inheritdoc />
    public override void AttachHandlers()
    {
        base.AttachHandlers();
        if (_isAttached)
        {
            return;
        }

        _lifetimeCts?.Dispose();
        _lifetimeCts = new CancellationTokenSource();
        _localization.LanguageChanged += OnLanguageChanged;
        _isAttached = true;
        Settings.AttachHandlers();
        RefreshLocalizedState();
    }

    /// <inheritdoc />
    public override void DetachHandlers()
    {
        if (_isAttached)
        {
            _localization.LanguageChanged -= OnLanguageChanged;
            Settings.DetachHandlers();
            _isAttached = false;
        }

        var lifetime = _lifetimeCts;
        _lifetimeCts = null;
        var isNavigating = _navigatingOperationId is { } navigatingOperationId &&
            IsCurrentOperation(navigatingOperationId);
        if (!isNavigating)
        {
            lifetime?.Cancel();
            InvalidatePendingOperation();
        }

        lifetime?.Dispose();
        base.DetachHandlers();
    }

    /// <summary>Starts a new game and navigates to a fresh game view model.</summary>
    public async Task<bool> NewGameAsync(CancellationToken cancellationToken = default)
    {
        if (Settings.IsOpen)
        {
            return false;
        }

        var operationCts = BeginOperation(cancellationToken, out var operationId);
        try
        {
            operationCts.Token.ThrowIfCancellationRequested();
            return await NavigateToGameAsync(
                PresentationTexts.ActionFailed,
                operationId,
                operationCts.Token,
                game =>
                {
                    _quest.NewGame();
                    game.OnSessionReplaced();
                });
        }
        catch (OperationCanceledException) when (operationCts.IsCancellationRequested)
        {
            return HandleCancelled(operationId);
        }
        catch (Exception)
        {
            if (IsCurrentOperation(operationId))
            {
                SetStatus(PresentationTexts.ActionFailed);
            }

            return false;
        }
        finally
        {
            CompleteOperation(operationId, operationCts);
        }
    }

    /// <summary>
    /// Loads the most recently written compatible save and navigates to the game screen on
    /// success. Reports no-save, load-failure, cancellation, and superseded outcomes without
    /// navigating.
    /// </summary>
    public async Task<bool> ContinueLatestAsync(CancellationToken cancellationToken = default)
    {
        if (Settings.IsOpen)
        {
            return false;
        }

        var operationCts = BeginOperation(cancellationToken, out var operationId);
        try
        {
            var slots = await _quest.ListSavesAsync(operationCts.Token);
            if (!IsCurrentOperation(operationId))
            {
                return false;
            }

            var candidates = LatestSaveLoader.OrderByRecency(slots);
            if (candidates.Count == 0)
            {
                SetStatus(PresentationTexts.ContinueNoSave);
                return false;
            }

            foreach (var candidate in candidates)
            {
                var result = await _quest.LoadGameAsync(candidate.SlotId, operationCts.Token);
                if (!IsCurrentOperation(operationId))
                {
                    return false;
                }

                if (result == QuestLoadResult.Loaded)
                {
                    SetStatus(null);
                    return await NavigateToGameAsync(
                        PresentationTexts.ActionFailed,
                        operationId,
                        operationCts.Token);
                }

                if (result == QuestLoadResult.Superseded)
                {
                    return false;
                }
            }

            SetStatus(PresentationTexts.LoadFailed);
            return false;
        }
        catch (OperationCanceledException) when (operationCts.IsCancellationRequested)
        {
            return HandleCancelled(operationId);
        }
        catch (Exception)
        {
            if (IsCurrentOperation(operationId))
            {
                SetStatus(PresentationTexts.LoadFailed);
            }

            return false;
        }
        finally
        {
            CompleteOperation(operationId, operationCts);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        DetachHandlers();
        GC.SuppressFinalize(this);
    }

    private Task<bool> ContinueCommandAsync() =>
        IsBusy ? Task.FromResult(false) : ContinueLatestAsync(CancellationToken.None);

    private CancellationTokenSource BeginOperation(
        CancellationToken cancellationToken,
        out int operationId)
    {
        var lifetimeToken = _lifetimeCts?.Token ?? CancellationToken.None;
        var operationCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, lifetimeToken);
        var previous = _operationCts;
        _operationCts = operationCts;
        operationId = ++_operationVersion;
        if (previous is not null)
        {
            CancelSafe(previous);
        }

        SetStatus(null);
        SetBusy(true);
        return operationCts;
    }

    private async Task<bool> NavigateToGameAsync(
        TextKey failureKey,
        int operationId,
        CancellationToken cancellationToken,
        Action<GameViewModel>? onNavigated = null)
    {
        if (!IsCurrentOperation(operationId))
        {
            return false;
        }

        INavigationService navigation;
        try
        {
            navigation = NavigationService;
        }
        catch (ArgumentNullException)
        {
            SetStatus(failureKey);
            return false;
        }

        try
        {
            var game = await navigation.GetNewViewModelAsync<GameViewModel>();
            cancellationToken.ThrowIfCancellationRequested();
            if (!IsCurrentOperation(operationId))
            {
                return false;
            }

            if (game is null)
            {
                SetStatus(failureKey);
                return false;
            }

            _navigatingOperationId = operationId;
            await navigation.NavigateToViewModelAsync(game);
            cancellationToken.ThrowIfCancellationRequested();
            if (!IsCurrentOperation(operationId))
            {
                return false;
            }

            onNavigated?.Invoke(game);
            return true;
        }
        catch (InvalidOperationException)
        {
            if (IsCurrentOperation(operationId))
            {
                SetStatus(failureKey);
            }

            return false;
        }
        finally
        {
            if (_navigatingOperationId == operationId)
            {
                _navigatingOperationId = null;
            }
        }
    }

    private void CompleteOperation(int operationId, CancellationTokenSource operationCts)
    {
        if (IsCurrentOperation(operationId))
        {
            _operationCts = null;
            SetBusy(false);
        }

        operationCts.Dispose();
    }

    private void InvalidatePendingOperation()
    {
        _operationVersion++;
        var operation = _operationCts;
        _operationCts = null;
        if (operation is not null)
        {
            CancelSafe(operation);
        }

        SetBusy(false);
    }

    private bool IsCurrentOperation(int operationId) =>
        _operationVersion == operationId && _operationCts is not null;

    private void SetBusy(bool value)
    {
        if (IsBusy == value)
        {
            return;
        }

        IsBusy = value;
        _continueCommand.RaiseCanExecuteChanged();
        Settings.RaiseCommandStates();
    }

    private void SetStatus(TextKey? key)
    {
        _statusMessageKey = key;
        StatusMessage = key is null ? null : LocalizationHelper.Resolve(_localization, key.Value);
        NotifyPropertyChanged(nameof(StatusMessageKey));
    }

    private void HandleCommandException(TextKey failureKey) => SetStatus(failureKey);

    private bool HandleCancelled(int operationId)
    {
        if (IsCurrentOperation(operationId))
        {
            SetStatus(PresentationTexts.OperationCancelled);
        }

        return false;
    }

    private void RefreshLocalizedState()
    {
        if (_statusMessageKey is not null)
        {
            StatusMessage = LocalizationHelper.Resolve(_localization, _statusMessageKey.Value);
        }

        MainMenuTitle = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuTitle);
        NewGameLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuNewGame);
        ContinueLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuContinue);
        SettingsLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuSettings);
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshLocalizedState();

    private static void CancelSafe(CancellationTokenSource? source)
    {
        if (source is null)
        {
            return;
        }

        try
        {
            source.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // The operation already completed between the read and the cancel call.
        }
    }
}
