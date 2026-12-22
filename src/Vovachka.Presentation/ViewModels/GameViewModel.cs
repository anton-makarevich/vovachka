using System.Windows.Input;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest;
using Sanet.Vovachka.Game;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Root view model that owns the quest facade and coordinates child view models.</summary>
public sealed class GameViewModel : BaseViewModel, IGameSessionHost
{
    private readonly ILocalizationService _localization;
    private bool _isAttached;
    private QuestSession? _projectedSession;
    private QuestSession? _startupEventsSession;
    private QuestStatus _status = QuestStatus.Running;
    private bool _inputLocked;
    private bool _isPaused;
    private bool _isEnded;
    private EndingId? _endingId;
    private TextKey? _statusMessageKey;
    private string? _statusMessage;
    private string _mainMenuTitle;
    private string _newGameLabel;
    private string _continueLabel;
    private string _menuTitle;
    private string _resumeLabel;
    private string _saveLoadLabel;
    private string _inventoryTitleLabel;
    private string _inventoryCloseLabel;
    private string _inventoryClearToolLabel;
    private string _inventorySelectToolLabel;

    /// <summary>Creates the root game view model and its child view models.</summary>
    public GameViewModel(VovachkaQuest quest, ILocalizationService localization)
        : this(GameViewModelFactory.CreateDefaultComponents(quest, localization))
    {
    }

    internal GameViewModel(GameViewModelComponents components)
    {
        ArgumentNullException.ThrowIfNull(components);
        var host = components.Host;
        Quest = host.Quest;
        _localization = host.Localization;
        _mainMenuTitle = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuTitle);
        _newGameLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuNewGame);
        _continueLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuContinue);
        _menuTitle = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuTitle);
        _resumeLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuResume);
        _saveLoadLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuSaveLoad);
        _inventoryTitleLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryTitle);
        _inventoryCloseLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryClose);
        _inventoryClearToolLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryClearTool);
        _inventorySelectToolLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventorySelectTool);
        Toolbar = components.Toolbar;
        Scene = components.Scene;
        Inventory = components.Inventory;
        MessageLog = components.MessageLog;
        Dialogue = components.Dialogue;
        SaveLoad = components.SaveLoad;
        Menu = components.Menu;
        host.AttachGame(this);
        _projectedSession = Quest.Session;
        NewGameCommand = components.ChildFactory.CreateNewGameCommand(this);
        ContinueCommand = SaveLoad.ContinueCommand;
        RefreshFromSession();
    }

    /// <summary>Raised when the host should perform an audio, animation, or transition cue.</summary>
    public event EventHandler<HostCue>? HostCueRequested;

    /// <inheritdoc />
    public VovachkaQuest Quest { get; }

    /// <summary>Active quest session owned by the facade.</summary>
    public QuestSession Session => Quest.Session;

    /// <inheritdoc />
    public ILocalizationService Localization => _localization;

    /// <summary>Scene and hero state.</summary>
    public SceneViewModel Scene { get; }

    /// <inheritdoc />
    public ToolbarViewModel Toolbar { get; }

    /// <summary>Inventory and item combination state.</summary>
    public InventoryViewModel Inventory { get; }

    /// <summary>Non-blocking message log state.</summary>
    public MessageLogViewModel MessageLog { get; }

    /// <summary>Dialogue and choice state.</summary>
    public DialogueViewModel Dialogue { get; }

    /// <summary>Save slot, load, and delete state.</summary>
    public SaveLoadViewModel SaveLoad { get; }

    /// <summary>Pause/menu overlay state.</summary>
    public MenuViewModel Menu { get; }

    /// <summary>Current session status.</summary>
    public QuestStatus Status
    {
        get => _status;
        private set => SetProperty(ref _status, value);
    }

    /// <summary>Whether gameplay input is currently locked.</summary>
    public bool InputLocked
    {
        get => _inputLocked;
        private set => SetProperty(ref _inputLocked, value);
    }

    /// <inheritdoc />
    public bool CanAcceptGameplayInput =>
        Quest.Session.Status == QuestStatus.Running &&
        !InputLocked &&
        !IsMenuOpen &&
        !Inventory.IsOpen &&
        !Dialogue.IsActive &&
        !SaveLoad.IsOpen;

    /// <summary>Whether the session has at least one active pause reason.</summary>
    public bool IsPaused
    {
        get => _isPaused;
        private set => SetProperty(ref _isPaused, value);
    }

    /// <summary>Whether the main/pause menu is open.</summary>
    public bool IsMenuOpen => Menu.IsOpen;

    /// <summary>Whether the game reached an ending.</summary>
    public bool IsEnded
    {
        get => _isEnded;
        private set => SetProperty(ref _isEnded, value);
    }

    /// <summary>Ending reached by the session, if any.</summary>
    public EndingId? EndingId
    {
        get => _endingId;
        private set => SetProperty(ref _endingId, value);
    }

    /// <summary>Localization key for the latest root status message.</summary>
    public TextKey? StatusMessageKey => _statusMessageKey;

    /// <summary>Localized latest root status message.</summary>
    public string? StatusMessage
    {
        get => _statusMessage;
        private set
        {
            SetProperty(ref _statusMessage, value, nameof(StatusMessage));
            NotifyPropertyChanged(nameof(HasStatus));
        }
    }

    /// <summary>Whether a root status message is present.</summary>
    public bool HasStatus => StatusMessage is not null;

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

    /// <summary>Localized pause menu title.</summary>
    public string MenuTitle
    {
        get => _menuTitle;
        private set => SetProperty(ref _menuTitle, value);
    }

    /// <summary>Localized resume label.</summary>
    public string ResumeLabel
    {
        get => _resumeLabel;
        private set => SetProperty(ref _resumeLabel, value);
    }

    /// <summary>Localized save/load menu label.</summary>
    public string SaveLoadLabel
    {
        get => _saveLoadLabel;
        private set => SetProperty(ref _saveLoadLabel, value);
    }

    /// <summary>Localized inventory overlay title.</summary>
    public string InventoryTitleLabel
    {
        get => _inventoryTitleLabel;
        private set => SetProperty(ref _inventoryTitleLabel, value);
    }

    /// <summary>Localized inventory close label.</summary>
    public string InventoryCloseLabel
    {
        get => _inventoryCloseLabel;
        private set => SetProperty(ref _inventoryCloseLabel, value);
    }

    /// <summary>Localized inventory clear-tool label.</summary>
    public string InventoryClearToolLabel
    {
        get => _inventoryClearToolLabel;
        private set => SetProperty(ref _inventoryClearToolLabel, value);
    }

    /// <summary>Localized inventory item selection label.</summary>
    public string InventorySelectToolLabel
    {
        get => _inventorySelectToolLabel;
        private set => SetProperty(ref _inventorySelectToolLabel, value);
    }

    /// <inheritdoc />
    public bool CanInteractWithInventory
    {
        get
        {
            var session = Quest.Session;
            if (session.Status != QuestStatus.Running ||
                session.IsBusy ||
                IsMenuOpen ||
                Dialogue.IsActive)
            {
                return false;
            }

            return !session.IsPaused || Inventory.IsOpen;
        }
    }

    /// <inheritdoc />
    public bool CanOpenInventory
    {
        get
        {
            var session = Quest.Session;
            return session.Status == QuestStatus.Running &&
                   !IsMenuOpen &&
                   !Dialogue.IsActive &&
                   !session.IsPaused &&
                   !session.IsBusy;
        }
    }

    /// <inheritdoc />
    public bool CanOpenMenu
    {
        get
        {
            var session = Quest.Session;
            return session.Status == QuestStatus.Running &&
                   !Inventory.IsOpen &&
                   !Dialogue.IsActive &&
                   !SaveLoad.IsOpen &&
                   !session.IsPaused;
        }
    }

    /// <inheritdoc />
    public bool CanOpenSaveLoad
    {
        get
        {
            var session = Quest.Session;
            return session.Status == QuestStatus.Running &&
                   !Inventory.IsOpen &&
                   !Dialogue.IsActive &&
                   !IsMenuOpen &&
                   !session.IsPaused;
        }
    }

    /// <summary>Starts a new game at the Act I start.</summary>
    public ICommand NewGameCommand { get; }

    /// <summary>Loads the most recently saved game.</summary>
    public ICommand ContinueCommand { get; }

    /// <summary>Opens the pause/menu overlay and pauses with <see cref="PauseReason.Menu"/>.</summary>
    public ICommand OpenMenuCommand => Menu.OpenMenuCommand;

    /// <summary>Closes the pause/menu overlay and resumes the menu pause reason.</summary>
    public ICommand CloseMenuCommand => Menu.CloseMenuCommand;

    /// <summary>Toggles the pause/menu overlay.</summary>
    public ICommand ToggleMenuCommand => Menu.ToggleMenuCommand;

    /// <summary>Alias for <see cref="OpenMenuCommand"/>.</summary>
    public ICommand PauseCommand => Menu.PauseCommand;

    /// <summary>Alias for <see cref="CloseMenuCommand"/>.</summary>
    public ICommand ResumeCommand => Menu.ResumeCommand;

    /// <summary>Forwards saving the active session to a slot identifier.</summary>
    public ICommand SaveCommand => SaveLoad.SaveCommand;

    /// <summary>Forwards loading a slot identifier.</summary>
    public ICommand LoadCommand => SaveLoad.LoadCommand;

    /// <summary>Forwards requesting delete confirmation for a slot identifier.</summary>
    public ICommand RequestDeleteSaveCommand => SaveLoad.RequestDeleteCommand;

    /// <summary>Forwards refreshing the save-slot list.</summary>
    public ICommand RefreshSavesCommand => SaveLoad.RefreshCommand;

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
        Toolbar.AttachHandlers();
        Scene.AttachHandlers();
        Inventory.AttachHandlers();
        MessageLog.AttachHandlers();
        Dialogue.AttachHandlers();
        SaveLoad.AttachHandlers();
        OnLanguageChanged(this, EventArgs.Empty);
        RouteStartupEvents();
        Dialogue.SyncFromSession();
        RefreshFromSession();
    }

    /// <inheritdoc />
    public override void DetachHandlers()
    {
        if (_isAttached)
        {
            _localization.LanguageChanged -= OnLanguageChanged;
            _isAttached = false;
        }

        Dialogue.DetachHandlers();
        MessageLog.DetachHandlers();
        Inventory.DetachHandlers();
        Scene.DetachHandlers();
        Toolbar.DetachHandlers();
        SaveLoad.DetachHandlers();
        base.DetachHandlers();
    }

    /// <inheritdoc />
    public InteractionOutcome Execute(Func<QuestSession, InteractionOutcome> command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var outcome = command(Quest.Session);
        GameEventRouter.ProcessOutcome(this, outcome);
        return outcome;
    }

    /// <inheritdoc />
    public void OnToolSelectionChanged()
    {
        Inventory.SyncToolSelection();
        Toolbar.RaiseCommandStates();
    }

    /// <inheritdoc />
    public void ReportStatus(TextKey? key) => SetStatus(key);

    /// <inheritdoc />
    public void OnOperationStateChanged() => RefreshBusyState();

    /// <inheritdoc />
    public void OnOverlayStateChanged()
    {
        NotifyPropertyChanged(nameof(IsMenuOpen));
        NotifyPropertyChanged(nameof(CanAcceptGameplayInput));
        NotifyPropertyChanged(nameof(CanInteractWithInventory));
        NotifyPropertyChanged(nameof(CanOpenInventory));
        NotifyPropertyChanged(nameof(CanOpenMenu));
        NotifyPropertyChanged(nameof(CanOpenSaveLoad));
        Scene.RaiseCommandStates();
        Inventory.RaiseCommandStates();
        Menu.RaiseCommandStates();
        SaveLoad.RaiseCommandStates();
    }

    /// <inheritdoc />
    public void OnSessionReplaced()
    {
        var session = Quest.Session;
        if (ReferenceEquals(_projectedSession, session))
        {
            return;
        }

        _projectedSession = session;
        Menu.Reset();
        Toolbar.ResetToDefault();
        Inventory.ResetForSession();
        Dialogue.ResetForSession();
        MessageLog.Clear();
        RouteStartupEvents();
        Dialogue.SyncFromSession();
        RefreshFromSession();
    }

    /// <summary>Starts a new game and reprojects all presentation state.</summary>
    public void NewGame()
    {
        SaveLoad.InvalidatePendingOperation();
        Quest.NewGame();
        SaveLoad.ClearMessages();
        SetStatus(null);
        OnSessionReplaced();
    }

    /// <summary>Opens the menu overlay and pauses the session.</summary>
    public InteractionOutcome OpenMenu() => Menu.Open();

    /// <summary>Closes the menu overlay and resumes the session.</summary>
    public InteractionOutcome CloseMenu() => Menu.Close();

    /// <summary>Toggles the menu overlay.</summary>
    public InteractionOutcome ToggleMenu() => Menu.Toggle();

    /// <summary>Advances the session clock and routes timed events into presentation state.</summary>
    public void Update(TimeSpan delta) => GameEventRouter.Update(this, delta);

    /// <summary>Clears root status feedback.</summary>
    public void ClearStatus() => SetStatus(null);

    internal void RaiseHostCue(HostCue cue) => HostCueRequested?.Invoke(this, cue);

    private void RouteStartupEvents()
    {
        var session = Quest.Session;
        if (ReferenceEquals(_startupEventsSession, session))
        {
            return;
        }

        _startupEventsSession = session;
        GameEventRouter.ProcessStartupEvents(this);
    }

    internal void SetStatus(TextKey? key)
    {
        _statusMessageKey = key;
        StatusMessage = key is null ? null : LocalizationHelper.Resolve(_localization, key.Value);
        NotifyPropertyChanged(nameof(StatusMessageKey));
    }

    internal void RefreshFromSession()
    {
        var session = Quest.Session;
        Status = session.Status;
        InputLocked = session.InputLocked;
        IsPaused = session.IsPaused;
        IsEnded = session.Status == QuestStatus.Ended;
        EndingId = session.State.Ending;
        RefreshBusyState();
        if (Toolbar.ActiveToolId is { } activeTool &&
            !session.State.Inventory.Contains(activeTool))
        {
            Toolbar.ClearTool();
        }

        Scene.RefreshFromSession();
        Inventory.RefreshFromSession();
        Toolbar.RaiseCommandStates();
        Scene.RaiseCommandStates();
        Inventory.RaiseCommandStates();
        Dialogue.RaiseCommandStates();
        Menu.RaiseCommandStates();
        SaveLoad.RaiseCommandStates();
    }

    internal void RefreshFrameState()
    {
        var session = Quest.Session;
        var previousStatus = Status;
        var previousInputLocked = InputLocked;
        var previousIsPaused = IsPaused;
        Status = session.Status;
        InputLocked = session.InputLocked;
        IsPaused = session.IsPaused;
        IsEnded = session.Status == QuestStatus.Ended;
        EndingId = session.State.Ending;
        RefreshBusyState();
        Scene.RefreshHeroFromSession();
        if (previousStatus != Status ||
            previousInputLocked != InputLocked ||
            previousIsPaused != IsPaused)
        {
            Toolbar.RaiseCommandStates();
            Scene.RaiseCommandStates();
            Inventory.RaiseCommandStates();
            Dialogue.RaiseCommandStates();
            Menu.RaiseCommandStates();
            SaveLoad.RaiseCommandStates();
        }
    }

    internal void RefreshBusyState() => IsBusy = Quest.Session.IsBusy || SaveLoad.IsBusy;

    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        if (_statusMessageKey is not null)
        {
            StatusMessage = LocalizationHelper.Resolve(_localization, _statusMessageKey.Value);
        }

        MainMenuTitle = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuTitle);
        NewGameLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuNewGame);
        ContinueLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MainMenuContinue);
        MenuTitle = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuTitle);
        ResumeLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuResume);
        SaveLoadLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuSaveLoad);
        InventoryTitleLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryTitle);
        InventoryCloseLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryClose);
        InventoryClearToolLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryClearTool);
        InventorySelectToolLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventorySelectTool);
    }
}
