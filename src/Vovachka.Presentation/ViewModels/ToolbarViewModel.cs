using System.Windows.Input;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest;
using VerbIds = Sanet.Vovachka.Game.Ids.Verbs;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Owns content verbs, the active verb, and the active inventory tool cursor.</summary>
public sealed class ToolbarViewModel : BaseViewModel
{
    private readonly IGameSessionHost _host;
    private readonly ILocalizationService _localization;
    private readonly List<VerbViewModel> _verbs = [];
    private bool _isAttached;
    private VerbId? _activeVerbId;
    private ItemId? _activeToolId;

    /// <summary>Creates the toolbar from the quest definition.</summary>
    public ToolbarViewModel(IGameSessionHost host, ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(localization);
        _host = host;
        _localization = localization;
        foreach (var verb in host.Quest.Definition.Verbs)
        {
            _verbs.Add(new VerbViewModel(verb, localization));
        }

        Verbs = _verbs;
        _activeVerbId = ResolveDefaultVerbId();
        UpdateSelectionFlags();
        SelectVerbCommand = new RelayCommand<VerbId>(SelectVerb);
        SelectToolCommand = new RelayCommand<ItemId>(SelectTool);
        SelectWalkCommand = new RelayCommand(() => SelectVerb(VerbIds.Walk));
        SelectUseCommand = new RelayCommand(() => SelectVerb(VerbIds.Use));
        SelectLookCommand = new RelayCommand(() => SelectVerb(VerbIds.Look));
        ClearToolCommand = new RelayCommand(ClearTool, () => ActiveToolId is not null);
    }

    /// <summary>Verbs exposed by content in declaration order.</summary>
    public IReadOnlyList<VerbViewModel> Verbs { get; }

    /// <summary>Active verb identifier, or null while an inventory tool cursor is active.</summary>
    public VerbId? ActiveVerbId
    {
        get => _activeVerbId;
        private set => SetProperty(ref _activeVerbId, value);
    }

    /// <summary>Active inventory tool identifier, or null when no tool is selected.</summary>
    public ItemId? ActiveToolId
    {
        get => _activeToolId;
        private set => SetProperty(ref _activeToolId, value);
    }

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

    /// <summary>Selects a verb by identifier, clearing any active tool.</summary>
    public ICommand SelectVerbCommand { get; }

    /// <summary>Selects an owned item as the active tool.</summary>
    public ICommand SelectToolCommand { get; }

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

    /// <summary>Selects an owned inventory item as the tool cursor.</summary>
    public void SelectTool(ItemId itemId)
    {
        if (_host.Quest.Definition.FindItem(itemId) is null ||
            !_host.Quest.Session.State.Inventory.Contains(itemId) ||
            ActiveToolId == itemId)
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
    }

    internal void RaiseCommandStates()
    {
        if (ClearToolCommand is RelayCommand clearTool)
        {
            clearTool.RaiseCanExecuteChanged();
        }
    }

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
        NotifyPropertyChanged(nameof(ActiveVerbName));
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

        NotifyPropertyChanged(nameof(ActiveVerb));
        NotifyPropertyChanged(nameof(ActiveVerbName));
        NotifyPropertyChanged(nameof(ActiveToolName));
        NotifyPropertyChanged(nameof(CursorKey));
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshLocalization();
}
