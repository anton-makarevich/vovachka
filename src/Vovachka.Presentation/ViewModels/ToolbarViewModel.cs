using System.Windows.Input;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;
using Assets = Sanet.Vovachka.Game.Ids.Assets;
using VerbIds = Sanet.Vovachka.Game.Ids.Verbs;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Owns content verbs, the active verb, and the active inventory tool cursor.</summary>
public sealed class ToolbarViewModel : BaseViewModel
{
    private readonly IGameSessionHost _host;
    private readonly ILocalizationService _localization;
    private readonly RelayCommand _selectQuickItemCommand;
    private readonly List<VerbViewModel> _verbs = [];
    private bool _isAttached;
    private VerbId? _activeVerbId;
    private ItemId? _activeToolId;
    private ItemId? _projectedQuickItemId;
    private string? _quickItemName;
    private bool _hasInventory;
    private string _inventoryLabel;
    private string _menuLabel;
    private string _saveLabel;
    private string _quickItemLabel;
    private int _score;
    private string _scoreLabel;

    /// <summary>Creates the toolbar from the quest definition.</summary>
    public ToolbarViewModel(IGameSessionHost host, ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(localization);
        _host = host;
        _localization = localization;
        _inventoryLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.ToolbarInventory);
        _menuLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.ToolbarMenu);
        _saveLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.ToolbarSave);
        _quickItemLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.ToolbarQuickItem);
        _score = host.Quest.Session.State.Score;
        _scoreLabel = ResolveScoreLabel(_score);
        _projectedQuickItemId = ResolveQuickItemId();
        _quickItemName = ResolveQuickItemName(_projectedQuickItemId);
        _hasInventory = ResolveHasInventory();
        foreach (var verb in host.Quest.Definition.Verbs)
        {
            _verbs.Add(new VerbViewModel(verb, localization));
        }

        Verbs = _verbs;
        _activeVerbId = ResolveDefaultVerbId();
        _selectQuickItemCommand = new RelayCommand(SelectQuickItem, () => HasQuickItem);
        UpdateSelectionFlags();
        SelectVerbCommand = new RelayCommand<VerbId>(SelectVerb);
        SelectToolCommand = new RelayCommand<ItemId>(SelectTool);
        SelectWalkCommand = new RelayCommand(() => SelectVerb(VerbIds.Walk));
        SelectUseCommand = new RelayCommand(() => SelectVerb(VerbIds.Use));
        SelectLookCommand = new RelayCommand(() => SelectVerb(VerbIds.Look));
        SelectQuickItemCommand = _selectQuickItemCommand;
        ClearToolCommand = new RelayCommand(ClearTool, () => ActiveToolId is not null);
        SelectVerbByIdCommand = new RelayCommand<string>(id =>
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                SelectVerb(new VerbId(id));
            }
        });
        SelectToolByIdCommand = new RelayCommand<string>(id =>
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                SelectTool(new ItemId(id));
            }
        });
    }

    /// <summary>Verbs exposed by content in declaration order.</summary>
    public IReadOnlyList<VerbViewModel> Verbs { get; }

    /// <summary>Active verb identifier, or null while an inventory tool cursor is active.</summary>
    public VerbId? ActiveVerbId
    {
        get => _activeVerbId;
        private set => SetProperty(ref _activeVerbId, value);
    }

    /// <summary>String form of the active verb identifier for UI bindings.</summary>
    public string? ActiveVerbKey => _activeVerbId?.Value;

    /// <summary>Active inventory tool identifier, or null when no tool is selected.</summary>
    public ItemId? ActiveToolId
    {
        get => _activeToolId;
        private set => SetProperty(ref _activeToolId, value);
    }

    /// <summary>String form of the active tool identifier for UI bindings.</summary>
    public string? ActiveToolKey => _activeToolId?.Value;

    /// <summary>Active verb view model, if a verb is selected.</summary>
    public VerbViewModel? ActiveVerb => ActiveVerbId is null ? null : FindVerb(ActiveVerbId.Value);

    /// <summary>Localized active verb name.</summary>
    public string? ActiveVerbName => ActiveVerb?.Name;

    /// <summary>Localized active tool name.</summary>
    public string? ActiveToolName
    {
        get
        {
            if (ActiveToolId is null)
            {
                return null;
            }

            var definition = _host.Quest.Definition.FindItem(ActiveToolId.Value);
            return definition is null ? null : LocalizationHelper.Resolve(_localization, definition.Name);
        }
    }

    /// <summary>Whether an inventory tool is currently selected.</summary>
    public bool HasActiveTool => ActiveToolId is not null;

    /// <summary>Last owned inventory item selected as a tool, or null when unavailable.</summary>
    public ItemId? QuickItemId => ResolveQuickItemId();

    /// <summary>String form of the quick item identifier for UI bindings.</summary>
    public string? QuickItemKey => QuickItemId?.Value;

    /// <summary>Whether a quick item shortcut is currently available.</summary>
    public bool HasQuickItem => QuickItemId is not null;

    /// <summary>Localized name of the quick item, when available.</summary>
    public string? QuickItemName => _quickItemName;

    /// <summary>Asset key for the quick item's icon/cursor, when available.</summary>
    public string? QuickItemIconKey
    {
        get
        {
            if (QuickItemId is not { } itemId)
            {
                return null;
            }

            return _host.Quest.Definition.FindItem(itemId)?.IconKey;
        }
    }

    /// <summary>Asset key for the active cursor.</summary>
    public string? CursorKey
    {
        get
        {
            if (ActiveToolId is not null)
            {
                return _host.Quest.Definition.FindItem(ActiveToolId.Value)?.IconKey;
            }

            return ActiveVerb?.CursorKey;
        }
    }

    /// <summary>Whether the hero has picked up the bag that unlocks inventory access.</summary>
    public bool HasInventory => _hasInventory;

    /// <summary>Asset key for the inventory toolbar action icon.</summary>
    public string InventoryIconKey { get; } = Assets.BagIcon;

    /// <summary>Asset key for the menu toolbar action icon.</summary>
    public string MenuIconKey { get; } = Assets.MenuIcon;

    /// <summary>Asset key for the save toolbar action icon.</summary>
    public string SaveIconKey { get; } = Assets.SaveIcon;

    /// <summary>Localized inventory button label.</summary>
    public string InventoryLabel
    {
        get => _inventoryLabel;
        private set => SetProperty(ref _inventoryLabel, value);
    }

    /// <summary>Localized menu button label.</summary>
    public string MenuLabel
    {
        get => _menuLabel;
        private set => SetProperty(ref _menuLabel, value);
    }

    /// <summary>Localized save button label.</summary>
    public string SaveLabel
    {
        get => _saveLabel;
        private set => SetProperty(ref _saveLabel, value);
    }

    /// <summary>Localized quick-item shortcut label.</summary>
    public string QuickItemLabel
    {
        get => _quickItemLabel;
        private set => SetProperty(ref _quickItemLabel, value);
    }

    /// <summary>Current session score.</summary>
    public int Score => _score;

    /// <summary>Localized score display text.</summary>
    public string ScoreLabel
    {
        get => _scoreLabel;
        private set => SetProperty(ref _scoreLabel, value);
    }

    /// <summary>Selects a verb by identifier, clearing any active tool.</summary>
    public ICommand SelectVerbCommand { get; }

    /// <summary>Selects an owned item as the active tool.</summary>
    public ICommand SelectToolCommand { get; }

    /// <summary>Recalls the stored quick item as the active tool without replacing it.</summary>
    public ICommand SelectQuickItemCommand { get; }

    /// <summary>UI-safe command selecting a verb by its stable identifier string.</summary>
    public ICommand SelectVerbByIdCommand { get; }

    /// <summary>UI-safe command selecting a tool by its stable item identifier string.</summary>
    public ICommand SelectToolByIdCommand { get; }

    /// <summary>Hotkey command selecting the walk verb.</summary>
    public ICommand SelectWalkCommand { get; }

    /// <summary>Hotkey command selecting the use verb.</summary>
    public ICommand SelectUseCommand { get; }

    /// <summary>Hotkey command selecting the look verb.</summary>
    public ICommand SelectLookCommand { get; }

    /// <summary>Clears the active inventory tool and restores a verb.</summary>
    public ICommand ClearToolCommand { get; }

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

    /// <summary>Selects a content verb and clears the active tool.</summary>
    public void SelectVerb(VerbId verbId)
    {
        if (_host.Quest.Definition.FindVerb(verbId) is null)
        {
            return;
        }

        if (ActiveToolId is null && ActiveVerbId == verbId)
        {
            return;
        }

        ActiveToolId = null;
        ActiveVerbId = verbId;
        OnSelectionChanged();
    }

    /// <summary>Selects an owned inventory item as the tool cursor and records it as the quick item.</summary>
    public void SelectTool(ItemId itemId)
    {
        if (_host.Quest.Definition.FindItem(itemId) is null ||
            !_host.Quest.Session.State.Inventory.Contains(itemId))
        {
            return;
        }

        _host.Quest.Session.State.RecordQuickItem(itemId);
        RefreshFromSession();
        if (ActiveToolId == itemId)
        {
            return;
        }

        ActiveToolId = itemId;
        ActiveVerbId = null;
        OnSelectionChanged();
    }

    /// <summary>Recalls the quick item as the active tool cursor without changing the stored quick item.</summary>
    public void SelectQuickItem()
    {
        if (QuickItemId is not { } itemId || ActiveToolId == itemId)
        {
            return;
        }

        ActiveToolId = itemId;
        ActiveVerbId = null;
        OnSelectionChanged();
    }

    /// <summary>Clears the active tool and restores the default verb when needed.</summary>
    public void ClearTool()
    {
        if (ActiveToolId is null)
        {
            return;
        }

        ActiveToolId = null;
        ActiveVerbId ??= ResolveDefaultVerbId();
        OnSelectionChanged();
    }

    /// <summary>Resets selection to the default verb and no tool.</summary>
    public void ResetToDefault()
    {
        ActiveToolId = null;
        ActiveVerbId = ResolveDefaultVerbId();
        OnSelectionChanged();
        RefreshFromSession();
    }

    /// <summary>Refreshes quick-item, score, and inventory-availability projection from the active session.</summary>
    public void RefreshFromSession()
    {
        var score = _host.Quest.Session.State.Score;
        if (score != _score)
        {
            _score = score;
            NotifyPropertyChanged(nameof(Score));
            ScoreLabel = ResolveScoreLabel(score);
        }

        var currentQuickItemId = ResolveQuickItemId();
        if (currentQuickItemId != _projectedQuickItemId)
        {
            _projectedQuickItemId = currentQuickItemId;
            _quickItemName = ResolveQuickItemName(currentQuickItemId);
            NotifyPropertyChanged(nameof(QuickItemId));
            NotifyPropertyChanged(nameof(QuickItemKey));
            NotifyPropertyChanged(nameof(HasQuickItem));
            NotifyPropertyChanged(nameof(QuickItemName));
            NotifyPropertyChanged(nameof(QuickItemIconKey));
            _selectQuickItemCommand.RaiseCanExecuteChanged();
        }

        var hasInventory = ResolveHasInventory();
        if (hasInventory == _hasInventory)
        {
            return;
        }

        _hasInventory = hasInventory;
        NotifyPropertyChanged(nameof(HasInventory));
    }

    internal void RaiseCommandStates()
    {
        if (ClearToolCommand is RelayCommand clearTool)
        {
            clearTool.RaiseCanExecuteChanged();
        }

        _selectQuickItemCommand.RaiseCanExecuteChanged();
    }

    private bool ResolveHasInventory() =>
        _host.Quest.HasInventory;

    private ItemId? ResolveQuickItemId()
    {
        var quickItemId = _host.Quest.Session.State.QuickItemId;
        if (quickItemId is null ||
            _host.Quest.Definition.FindItem(quickItemId.Value) is null ||
            !_host.Quest.Session.State.Inventory.Contains(quickItemId.Value))
        {
            return null;
        }

        return quickItemId;
    }

    private string? ResolveQuickItemName(ItemId? quickItemId)
    {
        if (quickItemId is not { } itemId)
        {
            return null;
        }

        var definition = _host.Quest.Definition.FindItem(itemId);
        return definition is null ? null : LocalizationHelper.Resolve(_localization, definition.Name);
    }

    private string ResolveScoreLabel(int score) =>
        LocalizationHelper.Resolve(_localization, PresentationTexts.ToolbarScore, [score]);

    private VerbViewModel? FindVerb(VerbId id)
    {
        foreach (var verb in _verbs)
        {
            if (verb.Id == id)
            {
                return verb;
            }
        }

        return null;
    }

    private VerbId? ResolveDefaultVerbId()
    {
        VerbId? firstSceneVerb = null;
        VerbId? firstVerb = null;
        foreach (var verb in _verbs)
        {
            firstVerb ??= verb.Id;
            if (verb.Id == VerbIds.Walk)
            {
                return verb.Id;
            }

            if (firstSceneVerb is null && verb.AcceptsScenePosition)
            {
                firstSceneVerb = verb.Id;
            }
        }

        return firstSceneVerb ?? firstVerb;
    }

    private void OnSelectionChanged()
    {
        UpdateSelectionFlags();
        NotifyPropertyChanged(nameof(ActiveVerb));
        NotifyPropertyChanged(nameof(ActiveVerbKey));
        NotifyPropertyChanged(nameof(ActiveVerbName));
        NotifyPropertyChanged(nameof(ActiveToolKey));
        NotifyPropertyChanged(nameof(ActiveToolName));
        NotifyPropertyChanged(nameof(HasActiveTool));
        NotifyPropertyChanged(nameof(CursorKey));
        RaiseCommandStates();
        _host.OnToolSelectionChanged();
    }

    private void UpdateSelectionFlags()
    {
        foreach (var verb in _verbs)
        {
            verb.IsSelected = ActiveToolId is null && verb.Id == ActiveVerbId;
        }
    }

    private void RefreshLocalization()
    {
        foreach (var verb in _verbs)
        {
            verb.RefreshLocalization(_localization);
        }

        InventoryLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.ToolbarInventory);
        MenuLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.ToolbarMenu);
        SaveLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.ToolbarSave);
        QuickItemLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.ToolbarQuickItem);
        ScoreLabel = ResolveScoreLabel(_score);
        _quickItemName = ResolveQuickItemName(_projectedQuickItemId);
        NotifyPropertyChanged(nameof(ActiveVerb));
        NotifyPropertyChanged(nameof(ActiveVerbName));
        NotifyPropertyChanged(nameof(ActiveToolName));
        NotifyPropertyChanged(nameof(CursorKey));
        NotifyPropertyChanged(nameof(QuickItemName));
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshLocalization();
}
