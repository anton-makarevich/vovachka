using System.Windows.Input;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Root view model that owns the quest facade and coordinates child view models.</summary>
public sealed class GameViewModel : BaseViewModel
{
    private readonly ILocalizationService _localization;
    private bool _isAttached;
    private bool _hasInventory;
    private QuestSession? _projectedSession;
    private QuestSession? _startupEventsSession;
    private ChapterId? _reportedChapter;
    internal double StepElapsedSeconds;
    internal string? ActiveAmbienceCue;
    private string _menuTitle;
    private string _resumeLabel;
    private string _saveLoadLabel;
    private string _settingsLabel;
    private string _inventoryTitleLabel;
    private string _inventoryCloseLabel;
    private string _inventoryClearToolLabel;
    private string _inventorySelectToolLabel;
    private string _inventoryLookLabel;

    /// <summary>Creates the root game view model and its child view models.</summary>
    public GameViewModel(VovachkaQuest quest, ILocalizationService localization)
        : this(GameViewModelFactory.CreateDefaultComponents(quest, localization))
    {
    }

    /// <summary>Creates the root game view model with a host exit abstraction.</summary>
    public GameViewModel(
        VovachkaQuest quest,
        ILocalizationService localization,
        IApplicationExitService applicationExit)
        : this(GameViewModelFactory.CreateDefaultComponents(quest, localization, applicationExit))
    {
    }

    internal GameViewModel(GameViewModelComponents components)
    {
        ArgumentNullException.ThrowIfNull(components);
        var host = components.Host;
        Quest = host.Quest;
        _localization = host.Localization;
        _menuTitle = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuTitle);
        _resumeLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuResume);
        _saveLoadLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuSaveLoad);
        _settingsLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuSettings);
        _inventoryTitleLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryTitle);
        _inventoryCloseLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryClose);
        _inventoryClearToolLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryClearTool);
        _inventorySelectToolLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventorySelectTool);
        _inventoryLookLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryLook);
        Toolbar = components.Toolbar;
        Scene = components.Scene;
        Inventory = components.Inventory;
        MessageLog = components.MessageLog;
        Dialogue = components.Dialogue;
        SaveLoad = components.SaveLoad;
        Menu = components.Menu;
        Settings = components.Settings;
        GameOver = components.GameOver;
        host.AttachGame(this);
        _projectedSession = Quest.Session;
        _hasInventory = Quest.HasInventory;
        RefreshFromSession();
    }

    private EventHandler<HostCue>? _hostCueRequested;

    /// <summary>Raised when the host should perform an audio, animation, or transition cue.</summary>
    public event EventHandler<HostCue>? HostCueRequested
    {
        add => _hostCueRequested += value;
        remove
        {
            _hostCueRequested -= value;
            if (_hostCueRequested is null)
            {
                ActiveAmbienceCue = null;
                _reportedChapter = null;
            }
        }
    }

    internal bool HasHostCueSubscribers => _hostCueRequested is not null;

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

    /// <summary>Non-blocking side-rail event feed state.</summary>
    public MessageLogViewModel MessageLog { get; }

    /// <summary>Dialogue and choice state.</summary>
    public DialogueViewModel Dialogue { get; }

    /// <summary>Save slot, load, and delete state.</summary>
    public SaveLoadViewModel SaveLoad { get; }

    /// <summary>Pause/menu overlay state.</summary>
    public MenuViewModel Menu { get; }

    /// <summary>Shared settings overlay state.</summary>
    public SettingsViewModel Settings { get; }

    /// <summary>Failure-ending Game Over overlay state.</summary>
    public GameOverViewModel GameOver { get; }

    /// <summary>Current session status.</summary>
    public QuestStatus Status
    {
        get;
        private set => SetProperty(ref field, value);
    } = QuestStatus.Running;

    /// <summary>Whether gameplay input is currently locked.</summary>
    public bool InputLocked
    {
        get;
        private set => SetProperty(ref field, value);
    }

    /// <inheritdoc />
    public bool CanAcceptGameplayInput =>
        Quest.Session.Status == QuestStatus.Running &&
        !InputLocked &&
        !IsMenuOpen &&
        !IsSettingsOpen &&
        !Inventory.IsOpen &&
        !Dialogue.IsActive &&
        !SaveLoad.IsOpen &&
        !GameOver.IsOpen;

    /// <summary>Whether the session has at least one active pause reason.</summary>
    public bool IsPaused
    {
        get;
        private set => SetProperty(ref field, value);
    }

    /// <summary>Whether the main/pause menu is open.</summary>
    public bool IsMenuOpen => Menu.IsOpen;

    /// <summary>Whether the shared settings overlay is open.</summary>
    public bool IsSettingsOpen => Settings.IsOpen;

    /// <summary>Whether the shared settings overlay may open from the pause menu.</summary>
    public bool CanOpenSettings => IsMenuOpen && !Settings.IsOpen;

    /// <summary>
    /// Whether any blocking overlay (inventory, dialogue, save/load, menu, settings, or Game Over)
    /// is open.
    /// </summary>
    public bool HasBlockingOverlay =>
        IsMenuOpen ||
        IsSettingsOpen ||
        Inventory.IsOpen ||
        Dialogue.IsActive ||
        SaveLoad.IsOpen ||
        GameOver.IsOpen;

    /// <summary>Whether the game reached an ending.</summary>
    public bool IsEnded
    {
        get;
        private set => SetProperty(ref field, value);
    }

    /// <summary>Ending reached by the session, if any.</summary>
    public EndingId? EndingId
    {
        get;
        private set => SetProperty(ref field, value);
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

    /// <summary>Localized settings menu label.</summary>
    public string SettingsLabel
    {
        get => _settingsLabel;
        private set => SetProperty(ref _settingsLabel, value);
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

    /// <summary>Localized inventory item look-mode label.</summary>
    public string InventoryLookLabel
    {
        get => _inventoryLookLabel;
        private set => SetProperty(ref _inventoryLookLabel, value);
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
                IsSettingsOpen ||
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
            return Quest.HasInventory &&
                   session.Status == QuestStatus.Running &&
                   !IsMenuOpen &&
                   !IsSettingsOpen &&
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
                   !IsSettingsOpen &&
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
            return (session.Status == QuestStatus.Running || GameOver.IsOpen) &&
                   !IsSettingsOpen &&
                   !Inventory.IsOpen &&
                   !Dialogue.IsActive &&
                   !IsMenuOpen &&
                   !session.IsPaused;
        }
    }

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

    /// <summary>Opens the settings overlay while the pause menu is open.</summary>
    public ICommand OpenSettingsCommand => Settings.OpenCommand;

    /// <summary>Closes the settings overlay.</summary>
    public ICommand CloseSettingsCommand => Settings.CloseCommand;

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
        Settings.AttachHandlers();
        GameOver.AttachHandlers();
        OnLanguageChanged(this, EventArgs.Empty);
        RouteStartupEvents();
        Dialogue.SyncFromSession();
        RefreshFromSession();
        GameEventRouter.UpdateSceneAmbience(this);
        NotifyChapterScope();
    }

    /// <inheritdoc />
    public override void DetachHandlers()
    {
        if (_isAttached)
        {
            _localization.LanguageChanged -= OnLanguageChanged;
            _isAttached = false;
        }

        GameOver.DetachHandlers();
        Settings.DetachHandlers();
        SaveLoad.DetachHandlers();
        Dialogue.DetachHandlers();
        MessageLog.DetachHandlers();
        Inventory.DetachHandlers();
        Scene.DetachHandlers();
        Toolbar.DetachHandlers();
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
    public void OnOperationStateChanged() => RefreshBusyState();

    /// <inheritdoc />
    public InteractionOutcome RejectInput()
    {
        var session = Quest.Session;
        var reason = session.Status == QuestStatus.Ended ? "game ended" : "input locked";
        return InteractionOutcome.Rejected(session.Status, session.InputLocked, reason);
    }

    /// <inheritdoc />
    public void OnOverlayStateChanged()
    {
        NotifyPropertyChanged(nameof(IsMenuOpen));
        NotifyPropertyChanged(nameof(CanOpenSettings));
        NotifyPropertyChanged(nameof(HasBlockingOverlay));
        NotifyPropertyChanged(nameof(CanAcceptGameplayInput));
        NotifyPropertyChanged(nameof(CanInteractWithInventory));
        NotifyPropertyChanged(nameof(CanOpenInventory));
        NotifyPropertyChanged(nameof(CanOpenMenu));
        NotifyPropertyChanged(nameof(CanOpenSaveLoad));
        RaiseOverlayCommandStates();
    }

    internal void OnSettingsStateChanged()
    {
        NotifyPropertyChanged(nameof(IsSettingsOpen));
        NotifyPropertyChanged(nameof(CanOpenSettings));
        NotifyPropertyChanged(nameof(HasBlockingOverlay));
        NotifyPropertyChanged(nameof(CanAcceptGameplayInput));
        NotifyPropertyChanged(nameof(CanInteractWithInventory));
        NotifyPropertyChanged(nameof(CanOpenInventory));
        NotifyPropertyChanged(nameof(CanOpenMenu));
        NotifyPropertyChanged(nameof(CanOpenSaveLoad));
        RaiseOverlayCommandStates();
    }

    private void RaiseOverlayCommandStates()
    {
        Scene.RaiseCommandStates();
        Inventory.RaiseCommandStates();
        Menu.RaiseCommandStates();
        SaveLoad.RaiseCommandStates();
        Settings.RaiseCommandStates();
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
        StepElapsedSeconds = 0;
        Settings.Close();
        Menu.Reset();
        GameOver.Reset();
        SaveLoad.Close();
        Toolbar.ResetToDefault();
        Inventory.ResetForSession();
        Dialogue.ResetForSession();
        MessageLog.Clear();
        RouteStartupEvents();
        Dialogue.SyncFromSession();
        RefreshFromSession();
        GameEventRouter.UpdateSceneAmbience(this);
        NotifyChapterScope(force: true);
    }

    /// <summary>Opens the menu overlay and pauses the session.</summary>
    public InteractionOutcome OpenMenu() => Menu.Open();

    /// <summary>Closes the menu overlay and resumes the session.</summary>
    public InteractionOutcome CloseMenu() => Menu.Close();

    /// <summary>Toggles the menu overlay.</summary>
    public InteractionOutcome ToggleMenu() => Menu.Toggle();

    /// <summary>Opens the settings overlay while the pause menu remains open.</summary>
    public void OpenSettings() => Settings.Open();

    /// <summary>Closes the settings overlay and returns to the open pause menu.</summary>
    public void CloseSettings() => Settings.Close();

    /// <summary>Advances the session clock and routes timed events into presentation state.</summary>
    public void Update(TimeSpan delta) => GameEventRouter.Update(this, delta);

    internal void RaiseHostCue(HostCue cue) => _hostCueRequested?.Invoke(this, cue);

    internal void NotifyChapterScope(bool force = false)
    {
        if (!HasHostCueSubscribers)
        {
            _reportedChapter = null;
            return;
        }

        var chapter = Quest.Session.State.Chapter;
        if (!force && _reportedChapter == chapter)
        {
            return;
        }

        _reportedChapter = chapter;
        RaiseHostCue(new ChapterChangedHostCue(chapter));
    }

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

    internal void RefreshFromSession()
    {
        var session = Quest.Session;
        Status = session.Status;
        InputLocked = session.InputLocked;
        IsPaused = session.IsPaused;
        IsEnded = session.Status == QuestStatus.Ended;
        EndingId = session.State.Ending;
        RefreshGameOver(session);
        RefreshBusyState();
        var hasInventory = Quest.HasInventory;
        if (hasInventory != _hasInventory)
        {
            _hasInventory = hasInventory;
            NotifyPropertyChanged(nameof(CanOpenInventory));
        }

        if (Toolbar.ActiveToolId is { } activeTool &&
            !session.State.Inventory.Contains(activeTool))
        {
            Toolbar.ClearTool();
        }

        Toolbar.RefreshFromSession();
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
        RefreshGameOver(session);
        RefreshBusyState();
        Scene.RefreshFrameState();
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

    private void RefreshGameOver(QuestSession session) => GameOver.SyncFromSession(session, Quest);

    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        MenuTitle = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuTitle);
        ResumeLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuResume);
        SaveLoadLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuSaveLoad);
        SettingsLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MenuSettings);
        InventoryTitleLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryTitle);
        InventoryCloseLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryClose);
        InventoryClearToolLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryClearTool);
        InventorySelectToolLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventorySelectTool);
        InventoryLookLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.InventoryLook);
    }
}
