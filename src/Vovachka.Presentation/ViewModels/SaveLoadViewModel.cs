using System.Windows.Input;
using AsyncAwaitBestPractices.MVVM;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Drives save-slot listing, save, load, continue, and delete commands through the game facade.</summary>
public sealed class SaveLoadViewModel : BaseViewModel, IDisposable
{
    private readonly IGameSessionHost _host;
    private readonly ILocalizationService _localization;
    private readonly RelayCommand _openCommand;
    private readonly RelayCommand _closeCommand;
    private readonly AsyncCommand _confirmDeleteCommand;
    private readonly List<SaveSlotViewModel> _slotMutationHistory = [];
    private bool _isAttached;
    private CancellationTokenSource? _lifetimeCts;
    private CancellationTokenSource? _operationCts;
    private int _operationVersion;
    private int _slotsVersion;
    private IReadOnlyList<SaveSlotViewModel> _slots = [];
    private string? _pendingDeleteSlotId;
    private string? _pendingDeleteSaveId;
    private TextKey? _statusKey;
    private TextKey? _errorKey;
    private string? _statusMessage;
    private string? _errorMessage;
    private Exception? _lastException;
    private bool _isOpen;
    private string _title;
    private string _saveLabel;
    private string _loadLabel;
    private string _deleteLabel;
    private string _refreshLabel;
    private string _confirmDeleteLabel;
    private string _cancelDeleteLabel;
    private string _closeLabel;

    /// <summary>Creates the save/load view model for the supplied host.</summary>
    public SaveLoadViewModel(IGameSessionHost host, ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(localization);
        _host = host;
        _localization = localization;
        _title = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadTitle);
        _saveLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadSave);
        _loadLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadLoad);
        _deleteLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadDelete);
        _refreshLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadRefresh);
        _confirmDeleteLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadConfirmDelete);
        _cancelDeleteLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadCancelDelete);
        _closeLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadClose);
        _openCommand = new RelayCommand(Open, () => !IsOpen && _host.CanOpenSaveLoad);
        _closeCommand = new RelayCommand(Close, () => IsOpen);
        OpenCommand = _openCommand;
        CloseCommand = _closeCommand;
        SaveCommand = new AsyncCommand<string>(
            slotId => SaveSlotAsync(slotId),
            _ => true,
            exception => HandleCommandException(PresentationTexts.SaveFailed, exception));
        SaveNewCommand = new AsyncCommand(
            () => SaveNewAsync(CancellationToken.None),
            _ => true,
            exception => HandleCommandException(PresentationTexts.SaveFailed, exception));
        LoadCommand = new AsyncCommand<string>(
            slotId => LoadSlotAsync(slotId),
            _ => true,
            exception => HandleCommandException(PresentationTexts.LoadFailed, exception));
        RefreshCommand = new AsyncCommand(
            () => RefreshAsync(CancellationToken.None),
            _ => true,
            exception => HandleCommandException(PresentationTexts.SavesLoadFailed, exception));
        ContinueCommand = new AsyncCommand(
            () => ContinueLatestAsync(CancellationToken.None),
            _ => true,
            exception => HandleCommandException(PresentationTexts.LoadFailed, exception));
        _confirmDeleteCommand = new AsyncCommand(
            () => ConfirmDeleteAsync(CancellationToken.None),
            _ => IsDeleteConfirmationOpen,
            exception => HandleCommandException(PresentationTexts.DeleteFailed, exception));
        ConfirmDeleteCommand = _confirmDeleteCommand;
        RequestDeleteCommand = new RelayCommand<string>(RequestDelete);
        CancelDeleteCommand = new RelayCommand(CancelDelete);
        CancelCommand = new RelayCommand(CancelPendingOperation);
    }

    /// <summary>Whether the save/load overlay is open.</summary>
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

    /// <summary>Save slots listed by the game facade.</summary>
    public IReadOnlyList<SaveSlotViewModel> Slots
    {
        get => _slots;
        private set
        {
            SetProperty(ref _slots, value, nameof(Slots));
            _slotsVersion++;
            NotifySlotsState();
        }
    }

    /// <summary>Whether any save slots exist.</summary>
    public bool HasSlots => Slots.Count > 0;

    /// <summary>Whether no save slots exist.</summary>
    public bool IsEmpty => Slots.Count == 0;

    /// <summary>Localized placeholder shown when there are no save slots.</summary>
    public string EmptyMessage => LocalizationHelper.Resolve(_localization, PresentationTexts.SavesEmpty);

    /// <summary>Localized save/load panel title.</summary>
    public string Title
    {
        get => _title;
        private set => SetProperty(ref _title, value);
    }

    /// <summary>Localized save action label.</summary>
    public string SaveLabel
    {
        get => _saveLabel;
        private set => SetProperty(ref _saveLabel, value);
    }

    /// <summary>Localized load action label.</summary>
    public string LoadLabel
    {
        get => _loadLabel;
        private set => SetProperty(ref _loadLabel, value);
    }

    /// <summary>Localized delete action label.</summary>
    public string DeleteLabel
    {
        get => _deleteLabel;
        private set => SetProperty(ref _deleteLabel, value);
    }

    /// <summary>Localized refresh action label.</summary>
    public string RefreshLabel
    {
        get => _refreshLabel;
        private set => SetProperty(ref _refreshLabel, value);
    }

    /// <summary>Localized delete confirmation label.</summary>
    public string ConfirmDeleteLabel
    {
        get => _confirmDeleteLabel;
        private set => SetProperty(ref _confirmDeleteLabel, value);
    }

    /// <summary>Localized delete cancellation label.</summary>
    public string CancelDeleteLabel
    {
        get => _cancelDeleteLabel;
        private set => SetProperty(ref _cancelDeleteLabel, value);
    }

    /// <summary>Localized save/load close label.</summary>
    public string CloseLabel
    {
        get => _closeLabel;
        private set => SetProperty(ref _closeLabel, value);
    }

    /// <summary>Slot identifier awaiting delete confirmation.</summary>
    public string? PendingDeleteSlotId => _pendingDeleteSlotId;

    /// <summary>Save identity captured when the delete confirmation was requested.</summary>
    public string? PendingDeleteSaveId => _pendingDeleteSaveId;

    /// <summary>Whether a delete confirmation prompt is open.</summary>
    public bool IsDeleteConfirmationOpen => PendingDeleteSlotId is not null;

    /// <summary>Localized delete confirmation prompt.</summary>
    public string? ConfirmationMessage =>
        IsDeleteConfirmationOpen
            ? LocalizationHelper.Resolve(_localization, PresentationTexts.DeleteConfirm)
            : null;

    /// <summary>Localization key for the latest status message, if any.</summary>
    public TextKey? StatusMessageKey => _statusKey;

    /// <summary>Localized latest status message.</summary>
    public string? StatusMessage
    {
        get => _statusMessage;
        private set
        {
            SetProperty(ref _statusMessage, value, nameof(StatusMessage));
            NotifyPropertyChanged(nameof(HasStatus));
        }
    }

    /// <summary>Whether a status message is present.</summary>
    public bool HasStatus => StatusMessage is not null;

    /// <summary>Localization key for the latest error message, if any.</summary>
    public TextKey? ErrorMessageKey => _errorKey;

    /// <summary>Localized latest error message.</summary>
    public string? ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            SetProperty(ref _errorMessage, value, nameof(ErrorMessage));
            NotifyPropertyChanged(nameof(HasError));
        }
    }

    /// <summary>Whether an error message is present.</summary>
    public bool HasError => ErrorMessage is not null;

    /// <summary>Exception captured from the most recent failed operation, for host diagnostics.</summary>
    public Exception? LastException
    {
        get => _lastException;
        private set => SetProperty(ref _lastException, value);
    }

    /// <summary>Opens the save/load overlay.</summary>
    public ICommand OpenCommand { get; }

    /// <summary>Closes the save/load overlay.</summary>
    public ICommand CloseCommand { get; }

    /// <summary>Async command saving the active session to a slot identifier.</summary>
    public IAsyncCommand<string> SaveCommand { get; }

    /// <summary>Async command saving the active session to a newly allocated slot.</summary>
    public IAsyncCommand SaveNewCommand { get; }

    /// <summary>Async command loading a slot identifier into the session.</summary>
    public IAsyncCommand<string> LoadCommand { get; }

    /// <summary>Async command listing save slots from the facade.</summary>
    public IAsyncCommand RefreshCommand { get; }

    /// <summary>Async command loading the most recently written save slot.</summary>
    public IAsyncCommand ContinueCommand { get; }

    /// <summary>Requests delete confirmation for a slot identifier.</summary>
    public ICommand RequestDeleteCommand { get; }

    /// <summary>Confirms deletion of the pending slot.</summary>
    public IAsyncCommand ConfirmDeleteCommand { get; }

    /// <summary>Cancels the pending delete confirmation.</summary>
    public ICommand CancelDeleteCommand { get; }

    /// <summary>Cancels the current asynchronous operation.</summary>
    public ICommand CancelCommand { get; }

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
        RefreshLocalizedState();
        _ = RefreshAsync(_lifetimeCts.Token);
    }

    /// <inheritdoc />
    public override void DetachHandlers()
    {
        if (_isAttached)
        {
            _localization.LanguageChanged -= OnLanguageChanged;
            _isAttached = false;
        }

        SetPendingDelete(null, null);
        var lifetime = _lifetimeCts;
        _lifetimeCts = null;
        lifetime?.Cancel();
        InvalidatePendingOperation();
        lifetime?.Dispose();
        base.DetachHandlers();
    }

    /// <summary>Opens the save/load overlay.</summary>
    public void Open()
    {
        if (IsOpen || !_host.CanOpenSaveLoad)
        {
            return;
        }

        IsOpen = true;
    }

    /// <summary>Closes the save/load overlay and dismisses any pending delete confirmation.</summary>
    public void Close()
    {
        SetPendingDelete(null, null);
        IsOpen = false;
    }

    /// <summary>Lists save slots from the game facade.</summary>
    public Task RefreshAsync(CancellationToken cancellationToken = default) =>
        RunOperationAsync(
            PresentationTexts.SavesLoadFailed,
            async (operationId, token) =>
            {
                var infos = await _host.Quest.ListSavesAsync(token);
                if (!IsCurrentOperation(operationId))
                {
                    return;
                }

                SetSlots(infos);
            },
            cancellationToken);

    /// <summary>Saves the active session to <paramref name="slotId"/>.</summary>
    public Task SaveAsync(string slotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        return SaveOperationAsync(
            token => _host.Quest.SaveAsync(slotId, token),
            cancellationToken);
    }

    /// <summary>Saves the active session to a newly allocated slot.</summary>
    public Task SaveNewAsync(CancellationToken cancellationToken = default) =>
        SaveOperationAsync(
            token => _host.Quest.SaveNewAsync(token),
            cancellationToken);

    private Task SaveOperationAsync(
        Func<CancellationToken, Task<SaveSlotInfo>> save,
        CancellationToken cancellationToken) =>
        RunOperationAsync(
            PresentationTexts.SaveFailed,
            async (operationId, token) =>
            {
                var info = await save(token);
                var slotId = info.SlotId;
                if (!IsStaleSlotMutation(slotId, operationId))
                {
                    ReplaceOrAddSlot(info);
                    EnsurePendingDeleteIsCurrent();
                    RecordSlotMutation(slotId, operationId);
                }

                if (!IsCurrentOperation(operationId))
                {
                    return;
                }

                SetStatus(PresentationTexts.SaveCompleted);
            },
            cancellationToken);

    /// <summary>Loads <paramref name="slotId"/> into a fresh session without touching the current one on failure.</summary>
    public Task LoadAsync(string slotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        return RunOperationAsync(
            PresentationTexts.LoadFailed,
            async (operationId, token) =>
            {
                var result = await _host.Quest.LoadGameAsync(slotId, token);
                HandleLoadResult(operationId, result, isContinue: false);
            },
            cancellationToken);
    }

    /// <summary>
    /// Loads the most recently written save slot into a fresh session and reports whether a saved
    /// session became active.
    /// </summary>
    public async Task<bool> ContinueLatestAsync(CancellationToken cancellationToken = default)
    {
        var succeeded = false;
        await RunOperationAsync(
            PresentationTexts.LoadFailed,
            async (operationId, token) =>
            {
                var slots = await _host.Quest.ListSavesAsync(token);
                if (!IsCurrentOperation(operationId))
                {
                    return;
                }

                var latest = LatestSaveLoader.FindLatestSlot(slots);
                if (latest is null)
                {
                    _host.ReportStatus(PresentationTexts.ContinueNoSave);
                    return;
                }

                var result = await _host.Quest.LoadGameAsync(latest.SlotId, token);
                HandleLoadResult(operationId, result, isContinue: true);
                succeeded = result == QuestLoadResult.Loaded && IsCurrentOperation(operationId);
            },
            cancellationToken,
            () => _host.ReportStatus(PresentationTexts.LoadFailed));
        return succeeded;
    }

    /// <summary>Deletes <paramref name="slotId"/> using its currently listed or stored save identity.</summary>
    public Task DeleteAsync(string slotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        return RunOperationAsync(
            PresentationTexts.DeleteFailed,
            async (operationId, token) =>
            {
                var expectedSaveId = FindSlot(slotId)?.SaveId;
                if (string.IsNullOrWhiteSpace(expectedSaveId))
                {
                    await DeleteResolvedWithoutCachedIdentityAsync(operationId, slotId, token);
                    return;
                }

                await DeleteResolvedAsync(operationId, slotId, expectedSaveId, token);
            },
            cancellationToken);
    }

    /// <summary>Deletes <paramref name="slotId"/> only when its stored identity matches <paramref name="expectedSaveId"/>.</summary>
    public Task DeleteAsync(
        string slotId,
        string expectedSaveId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedSaveId);
        return DeleteConditionalAsync(slotId, expectedSaveId, cancellationToken);
    }

    /// <summary>Opens delete confirmation for <paramref name="slotId"/> and captures its save identity.</summary>
    public void RequestDelete(string slotId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        var slot = FindSlot(slotId);
        if (slot is null || string.IsNullOrWhiteSpace(slot.SaveId))
        {
            SetPendingDelete(null, null);
            SetError(PresentationTexts.DeleteFailed);
            return;
        }

        SetPendingDelete(slot.SlotId, slot.SaveId);
    }

    /// <summary>Confirms deletion of the pending slot identity.</summary>
    public Task ConfirmDeleteAsync(CancellationToken cancellationToken = default)
    {
        var slotId = PendingDeleteSlotId;
        var saveId = PendingDeleteSaveId;
        SetPendingDelete(null, null);
        if (slotId is null || saveId is null)
        {
            return Task.CompletedTask;
        }

        return DeleteConditionalAsync(slotId, saveId, cancellationToken);
    }

    /// <summary>Cancels the pending delete confirmation.</summary>
    public void CancelDelete() => SetPendingDelete(null, null);

    /// <summary>Cancels the currently running operation and reports cancellation.</summary>
    public void CancelPendingOperation() => CancelSafe(_operationCts);

    /// <summary>Clears status, error, and exception diagnostics.</summary>
    public void ClearMessages()
    {
        _statusKey = null;
        _errorKey = null;
        StatusMessage = null;
        ErrorMessage = null;
        LastException = null;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        DetachHandlers();
        GC.SuppressFinalize(this);
    }

    internal void InvalidatePendingOperation()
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

    internal void RaiseCommandStates()
    {
        _openCommand.RaiseCanExecuteChanged();
        _closeCommand.RaiseCanExecuteChanged();
    }

    private Task DeleteConditionalAsync(
        string slotId,
        string expectedSaveId,
        CancellationToken cancellationToken) =>
        RunOperationAsync(
            PresentationTexts.DeleteFailed,
            (operationId, token) => DeleteResolvedAsync(operationId, slotId, expectedSaveId, token),
            cancellationToken);

    private async Task DeleteResolvedAsync(
        int operationId,
        string slotId,
        string expectedSaveId,
        CancellationToken token)
    {
        var deleted = await _host.Quest.DeleteSaveAsync(slotId, expectedSaveId, token);
        if (!IsCurrentOperation(operationId))
        {
            if (deleted && !IsStaleSlotMutation(slotId, operationId))
            {
                RemoveSlot(slotId, expectedSaveId);
                RecordSlotMutation(slotId, operationId);
            }

            return;
        }

        if (!deleted)
        {
            var infos = await _host.Quest.ListSavesAsync(token);
            if (!IsCurrentOperation(operationId))
            {
                return;
            }

            SetSlots(infos);
            SetError(PresentationTexts.DeleteStale);
            return;
        }

        RemoveSlot(slotId, expectedSaveId);
        RecordSlotMutation(slotId, operationId);
        SetStatus(PresentationTexts.DeleteCompleted);
    }

    private async Task DeleteResolvedWithoutCachedIdentityAsync(
        int operationId,
        string slotId,
        CancellationToken token)
    {
        var deleted = await _host.Quest.DeleteSaveAsync(slotId, token);
        if (!IsCurrentOperation(operationId))
        {
            if (deleted && !IsStaleSlotMutation(slotId, operationId))
            {
                await ReconcileSlotsFromStorageAsync();
                RecordSlotMutation(slotId, operationId);
            }

            return;
        }

        if (!deleted)
        {
            SetError(PresentationTexts.DeleteFailed);
            return;
        }

        RemoveSlot(slotId);
        RecordSlotMutation(slotId, operationId);
        SetStatus(PresentationTexts.DeleteCompleted);
    }

    private void HandleLoadResult(int operationId, QuestLoadResult result, bool isContinue)
    {
        if (result == QuestLoadResult.Loaded)
        {
            _host.OnSessionReplaced();
        }

        if (!IsCurrentOperation(operationId))
        {
            return;
        }

        switch (result)
        {
            case QuestLoadResult.Loaded:
                _host.ReportStatus(null);
                if (!isContinue)
                {
                    SetStatus(PresentationTexts.LoadCompleted);
                }

                break;
            case QuestLoadResult.Missing:
                if (isContinue)
                {
                    _host.ReportStatus(PresentationTexts.LoadFailed);
                }
                else
                {
                    SetError(PresentationTexts.LoadMissing);
                }

                break;
            case QuestLoadResult.Failed:
                if (isContinue)
                {
                    _host.ReportStatus(PresentationTexts.LoadFailed);
                }
                else
                {
                    SetError(PresentationTexts.LoadFailed);
                }

                break;
            case QuestLoadResult.Superseded:
                break;
        }
    }

    private Task SaveSlotAsync(string? slotId)
    {
        if (string.IsNullOrWhiteSpace(slotId))
        {
            SetError(PresentationTexts.SaveFailed);
            return Task.CompletedTask;
        }

        return SaveAsync(slotId, CancellationToken.None);
    }

    private Task LoadSlotAsync(string? slotId)
    {
        if (string.IsNullOrWhiteSpace(slotId))
        {
            SetError(PresentationTexts.LoadFailed);
            return Task.CompletedTask;
        }

        return LoadAsync(slotId, CancellationToken.None);
    }

    private async Task RunOperationAsync(
        TextKey failureKey,
        Func<int, CancellationToken, Task> operation,
        CancellationToken cancellationToken,
        Action? onFailure = null)
    {
        var lifetimeToken = _lifetimeCts?.Token ?? CancellationToken.None;
        var operationCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, lifetimeToken);
        var previous = _operationCts;
        _operationCts = operationCts;
        var operationId = ++_operationVersion;
        if (previous is not null)
        {
            CancelSafe(previous);
        }

        ClearMessages();
        SetBusy(true);
        try
        {
            await operation(operationId, operationCts.Token);
        }
        catch (OperationCanceledException) when (operationCts.IsCancellationRequested)
        {
            if (IsCurrentOperation(operationId))
            {
                SetStatus(PresentationTexts.OperationCancelled);
            }
        }
        catch (Exception exception)
        {
            if (IsCurrentOperation(operationId))
            {
                LastException = exception;
                SetError(failureKey);
                onFailure?.Invoke();
            }
        }
        finally
        {
            if (IsCurrentOperation(operationId))
            {
                _operationCts = null;
                SetBusy(false);
            }

            operationCts.Dispose();
        }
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
        _host.OnOperationStateChanged();
    }

    private void HandleCommandException(TextKey failureKey, Exception exception)
    {
        LastException = exception;
        SetError(failureKey);
    }

    private void SetSlots(IReadOnlyList<SaveSlotInfo> infos)
    {
        var views = new List<SaveSlotViewModel>(infos.Count);
        foreach (var info in infos)
        {
            views.Add(new SaveSlotViewModel(info, _localization));
        }

        Slots = views;
        EnsurePendingDeleteIsCurrent();
    }

    private void ReplaceOrAddSlot(SaveSlotInfo info)
    {
        var updated = new List<SaveSlotViewModel>(Slots.Count + 1);
        var replaced = false;
        foreach (var slot in Slots)
        {
            if (slot.SlotId == info.SlotId)
            {
                updated.Add(new SaveSlotViewModel(info, _localization));
                replaced = true;
            }
            else
            {
                updated.Add(slot);
            }
        }

        if (!replaced)
        {
            updated.Add(new SaveSlotViewModel(info, _localization));
        }

        Slots = updated;
    }

    private void RemoveSlot(string slotId, string? expectedSaveId = null)
    {
        var updated = new List<SaveSlotViewModel>(Slots.Count);
        var removed = false;
        foreach (var slot in Slots)
        {
            if (slot.SlotId == slotId &&
                (expectedSaveId is null ||
                 string.Equals(slot.SaveId, expectedSaveId, StringComparison.Ordinal)))
            {
                removed = true;
            }
            else
            {
                updated.Add(slot);
            }
        }

        if (removed)
        {
            Slots = updated;
        }

        EnsurePendingDeleteIsCurrent();
    }

    private bool IsStaleSlotMutation(string slotId, int operationId)
    {
        foreach (var slot in _slotMutationHistory)
        {
            if (string.Equals(slot.SlotId, slotId, StringComparison.Ordinal))
            {
                return slot.MutationVersion > operationId;
            }
        }

        return false;
    }

    private void RecordSlotMutation(string slotId, int operationId)
    {
        foreach (var slot in _slotMutationHistory)
        {
            if (string.Equals(slot.SlotId, slotId, StringComparison.Ordinal))
            {
                if (operationId > slot.MutationVersion)
                {
                    slot.MutationVersion = operationId;
                }

                return;
            }
        }

        _slotMutationHistory.Add(new SaveSlotViewModel(slotId) { MutationVersion = operationId });
    }

    private async Task ReconcileSlotsFromStorageAsync()
    {
        var version = _slotsVersion;
        var infos = await _host.Quest.ListSavesAsync(CancellationToken.None);
        if (_slotsVersion != version)
        {
            return;
        }

        SetSlots(infos);
    }

    private SaveSlotViewModel? FindSlot(string slotId)
    {
        foreach (var slot in Slots)
        {
            if (string.Equals(slot.SlotId, slotId, StringComparison.Ordinal))
            {
                return slot;
            }
        }

        return null;
    }

    private void EnsurePendingDeleteIsCurrent()
    {
        if (PendingDeleteSlotId is null || PendingDeleteSaveId is null)
        {
            return;
        }

        var slot = FindSlot(PendingDeleteSlotId);
        if (slot is null || !string.Equals(slot.SaveId, PendingDeleteSaveId, StringComparison.Ordinal))
        {
            SetPendingDelete(null, null);
        }
    }

    private void SetPendingDelete(string? slotId, string? saveId)
    {
        if (string.Equals(_pendingDeleteSlotId, slotId, StringComparison.Ordinal) &&
            string.Equals(_pendingDeleteSaveId, saveId, StringComparison.Ordinal))
        {
            return;
        }

        _pendingDeleteSlotId = slotId;
        _pendingDeleteSaveId = saveId;
        NotifyPropertyChanged(nameof(PendingDeleteSlotId));
        NotifyPropertyChanged(nameof(PendingDeleteSaveId));
        NotifyPropertyChanged(nameof(IsDeleteConfirmationOpen));
        NotifyPropertyChanged(nameof(ConfirmationMessage));
        _confirmDeleteCommand.RaiseCanExecuteChanged();
    }

    private void NotifySlotsState()
    {
        NotifyPropertyChanged(nameof(HasSlots));
        NotifyPropertyChanged(nameof(IsEmpty));
        NotifyPropertyChanged(nameof(EmptyMessage));
    }

    private void SetStatus(TextKey key)
    {
        _statusKey = key;
        _errorKey = null;
        StatusMessage = LocalizationHelper.Resolve(_localization, key);
        ErrorMessage = null;
    }

    private void SetError(TextKey key)
    {
        _errorKey = key;
        _statusKey = null;
        ErrorMessage = LocalizationHelper.Resolve(_localization, key);
        StatusMessage = null;
    }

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

    private void RefreshLocalizedState()
    {
        foreach (var slot in Slots)
        {
            slot.RefreshLocalization(_localization);
        }

        if (_statusKey is not null)
        {
            StatusMessage = LocalizationHelper.Resolve(_localization, _statusKey.Value);
        }

        if (_errorKey is not null)
        {
            ErrorMessage = LocalizationHelper.Resolve(_localization, _errorKey.Value);
        }

        Title = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadTitle);
        SaveLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadSave);
        LoadLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadLoad);
        DeleteLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadDelete);
        RefreshLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadRefresh);
        ConfirmDeleteLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadConfirmDelete);
        CancelDeleteLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadCancelDelete);
        CloseLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.SaveLoadClose);
        NotifyPropertyChanged(nameof(Slots));
        NotifyPropertyChanged(nameof(ConfirmationMessage));
        NotifyPropertyChanged(nameof(EmptyMessage));
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshLocalizedState();
}
