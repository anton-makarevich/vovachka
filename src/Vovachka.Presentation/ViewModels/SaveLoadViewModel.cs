using System.Windows.Input;
using AsyncAwaitBestPractices.MVVM;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Drives save-slot listing, save, load, and delete commands through the game facade.</summary>
public sealed class SaveLoadViewModel : BaseViewModel, IDisposable
{
    private readonly IGameSessionHost _host;
    private readonly ILocalizationService _localization;
    private readonly AsyncCommand _confirmDeleteCommand;
    private bool _isAttached;
    private CancellationTokenSource? _lifetimeCts;
    private CancellationTokenSource? _operationCts;
    private IReadOnlyList<SaveSlotViewModel> _slots = [];
    private string? _pendingDeleteSlotId;
    private TextKey? _statusKey;
    private TextKey? _errorKey;
    private string? _statusMessage;
    private string? _errorMessage;

    /// <summary>Creates the save/load view model for the supplied host.</summary>
    public SaveLoadViewModel(IGameSessionHost host, ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(localization);
        _host = host;
        _localization = localization;
        SaveCommand = new AsyncCommand<string>(
            slotId => SaveSlotAsync(slotId),
            _ => true,
            _ => SetError(PresentationTexts.ActionFailed));
        LoadCommand = new AsyncCommand<string>(
            slotId => LoadSlotAsync(slotId),
            _ => true,
            _ => SetError(PresentationTexts.ActionFailed));
        RefreshCommand = new AsyncCommand(
            () => RefreshAsync(CancellationToken.None),
            _ => true,
            _ => SetError(PresentationTexts.ActionFailed));
        _confirmDeleteCommand = new AsyncCommand(
            () => ConfirmDeleteAsync(CancellationToken.None),
            _ => IsDeleteConfirmationOpen,
            _ => SetError(PresentationTexts.ActionFailed));
        ConfirmDeleteCommand = _confirmDeleteCommand;
        RequestDeleteCommand = new RelayCommand<string>(RequestDelete);
        CancelDeleteCommand = new RelayCommand(CancelDelete);
        CancelCommand = new RelayCommand(CancelPendingOperation);
    }

    /// <summary>Save slots listed by the game facade.</summary>
    public IReadOnlyList<SaveSlotViewModel> Slots
    {
        get => _slots;
        private set
        {
            SetProperty(ref _slots, value, nameof(Slots));
            NotifySlotsState();
        }
    }

    /// <summary>Whether any save slots exist.</summary>
    public bool HasSlots => Slots.Count > 0;

    /// <summary>Whether no save slots exist.</summary>
    public bool IsEmpty => Slots.Count == 0;

    /// <summary>Localized placeholder shown when there are no save slots.</summary>
    public string EmptyMessage => LocalizationHelper.Resolve(_localization, PresentationTexts.SavesEmpty);

    /// <summary>Slot identifier awaiting delete confirmation.</summary>
    public string? PendingDeleteSlotId
    {
        get => _pendingDeleteSlotId;
        private set
        {
            SetProperty(ref _pendingDeleteSlotId, value, nameof(PendingDeleteSlotId));
            NotifyPropertyChanged(nameof(IsDeleteConfirmationOpen));
            NotifyPropertyChanged(nameof(ConfirmationMessage));
            _confirmDeleteCommand.RaiseCanExecuteChanged();
        }
    }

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

    /// <summary>Async command saving the active session to a slot identifier.</summary>
    public IAsyncCommand<string> SaveCommand { get; }

    /// <summary>Async command loading a slot identifier into the session.</summary>
    public IAsyncCommand<string> LoadCommand { get; }

    /// <summary>Async command listing save slots from the facade.</summary>
    public IAsyncCommand RefreshCommand { get; }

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

        CancelPendingOperation();
        var lifetime = _lifetimeCts;
        _lifetimeCts = null;
        if (lifetime is not null)
        {
            lifetime.Cancel();
            lifetime.Dispose();
        }

        base.DetachHandlers();
    }

    /// <summary>Lists save slots from the game facade.</summary>
    public Task RefreshAsync(CancellationToken cancellationToken = default) =>
        RunOperationAsync(
            PresentationTexts.SavesLoadFailed,
            async token =>
            {
                var infos = await _host.Quest.ListSavesAsync(token);
                SetSlots(infos);
            },
            cancellationToken);

    /// <summary>Saves the active session to <paramref name="slotId"/>.</summary>
    public Task SaveAsync(string slotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        return RunOperationAsync(
            PresentationTexts.SaveFailed,
            async token =>
            {
                var info = await _host.Quest.SaveAsync(slotId, token);
                ReplaceOrAddSlot(info);
                SetStatus(PresentationTexts.SaveCompleted);
            },
            cancellationToken);
    }

    /// <summary>Loads <paramref name="slotId"/> into a fresh session without touching the current one on failure.</summary>
    public Task LoadAsync(string slotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        return RunOperationAsync(
            PresentationTexts.LoadFailed,
            async token =>
            {
                var loaded = await _host.Quest.LoadAsync(slotId, token);
                if (!loaded)
                {
                    SetError(PresentationTexts.LoadMissing);
                    return;
                }

                _host.OnSessionReplaced();
                SetStatus(PresentationTexts.LoadCompleted);
            },
            cancellationToken);
    }

    /// <summary>Deletes <paramref name="slotId"/> from the save store.</summary>
    public Task DeleteAsync(string slotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        return RunOperationAsync(
            PresentationTexts.DeleteFailed,
            async token =>
            {
                var deleted = await _host.Quest.DeleteSaveAsync(slotId, token);
                if (!deleted)
                {
                    SetError(PresentationTexts.DeleteFailed);
                    return;
                }

                RemoveSlot(slotId);
                SetStatus(PresentationTexts.DeleteCompleted);
            },
            cancellationToken);
    }

    /// <summary>Opens delete confirmation for <paramref name="slotId"/>.</summary>
    public void RequestDelete(string slotId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        PendingDeleteSlotId = slotId;
    }

    /// <summary>Confirms deletion of the pending slot.</summary>
    public Task ConfirmDeleteAsync(CancellationToken cancellationToken = default)
    {
        var slotId = PendingDeleteSlotId;
        if (slotId is null)
        {
            return Task.CompletedTask;
        }

        PendingDeleteSlotId = null;
        return DeleteAsync(slotId, cancellationToken);
    }

    /// <summary>Cancels the pending delete confirmation.</summary>
    public void CancelDelete() => PendingDeleteSlotId = null;

    /// <summary>Cancels the currently running save/load operation.</summary>
    public void CancelPendingOperation()
    {
        var operation = _operationCts;
        if (operation is null)
        {
            return;
        }

        try
        {
            operation.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // The operation already completed between the read and the cancel call.
        }
    }

    /// <summary>Clears status and error messages.</summary>
    public void ClearMessages()
    {
        _statusKey = null;
        _errorKey = null;
        StatusMessage = null;
        ErrorMessage = null;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        DetachHandlers();
        GC.SuppressFinalize(this);
    }

    private Task SaveSlotAsync(string? slotId)
    {
        if (string.IsNullOrWhiteSpace(slotId))
        {
            SetError(PresentationTexts.ActionFailed);
            return Task.CompletedTask;
        }

        return SaveAsync(slotId, CancellationToken.None);
    }

    private Task LoadSlotAsync(string? slotId)
    {
        if (string.IsNullOrWhiteSpace(slotId))
        {
            SetError(PresentationTexts.ActionFailed);
            return Task.CompletedTask;
        }

        return LoadAsync(slotId, CancellationToken.None);
    }

    private async Task RunOperationAsync(
        TextKey failureKey,
        Func<CancellationToken, Task> operation,
        CancellationToken cancellationToken)
    {
        var lifetimeToken = _lifetimeCts?.Token ?? CancellationToken.None;
        var operationCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, lifetimeToken);
        var previous = _operationCts;
        _operationCts = operationCts;
        if (previous is not null)
        {
            previous.Cancel();
        }

        IsBusy = true;
        ClearMessages();
        try
        {
            await operation(operationCts.Token);
        }
        catch (OperationCanceledException) when (operationCts.IsCancellationRequested)
        {
            SetStatus(PresentationTexts.OperationCancelled);
        }
        catch (Exception)
        {
            SetError(failureKey);
        }
        finally
        {
            if (ReferenceEquals(_operationCts, operationCts))
            {
                _operationCts = null;
            }

            operationCts.Dispose();
            IsBusy = false;
        }
    }

    private void SetSlots(IReadOnlyList<SaveSlotInfo> infos)
    {
        var views = new List<SaveSlotViewModel>(infos.Count);
        foreach (var info in infos)
        {
            views.Add(new SaveSlotViewModel(info, _localization));
        }

        Slots = views;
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

    private void RemoveSlot(string slotId)
    {
        var updated = new List<SaveSlotViewModel>(Slots.Count);
        var removed = false;
        foreach (var slot in Slots)
        {
            if (slot.SlotId == slotId)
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

    private void OnLanguageChanged(object? sender, EventArgs e)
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

        NotifyPropertyChanged(nameof(Slots));
        NotifyPropertyChanged(nameof(ConfirmationMessage));
        NotifyPropertyChanged(nameof(EmptyMessage));
    }
}
