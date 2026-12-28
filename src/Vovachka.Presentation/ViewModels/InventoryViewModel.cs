using System.Collections.ObjectModel;
using System.Windows.Input;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;
using Sanet.Quest.Runtime;
using Assets = Sanet.Vovachka.Game.Ids.Assets;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Projects owned inventory, tool selection, look mode, and item combination into UI state.</summary>
public sealed class InventoryViewModel : BaseViewModel
{
    private readonly IGameSessionHost _host;
    private readonly ILocalizationService _localization;
    private readonly InventoryInteractionRunner _interactions;
    private readonly List<InventoryItemViewModel> _itemViews = [];
    private readonly RelayCommand _openCommand;
    private readonly RelayCommand _closeCommand;
    private readonly RelayCommand _toggleCommand;
    private readonly RelayCommand<ItemId> _activateItemCommand;
    private bool _isAttached;
    private bool _reopenAfterDialogue;
    private bool _isOpen;
    private InventoryActionMode _mode = InventoryActionMode.Select;
    private ItemId? _infoItemId;
    private string _infoItemName = string.Empty;
    private string _infoItemDescription = string.Empty;

    /// <summary>Creates the inventory view model and projects the current inventory.</summary>
    public InventoryViewModel(IGameSessionHost host, ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(localization);
        _host = host;
        _localization = localization;
        _interactions = new InventoryInteractionRunner(host);
        _openCommand = new RelayCommand(() => Open(), () => !IsOpen && _host.CanOpenInventory);
        _closeCommand = new RelayCommand(() => Close(), () => IsOpen);
        _toggleCommand = new RelayCommand(() => Toggle(), () => IsOpen || _host.CanOpenInventory);
        OpenCommand = _openCommand;
        CloseCommand = _closeCommand;
        ToggleCommand = _toggleCommand;
        _activateItemCommand = new RelayCommand<ItemId>(
            itemId => ActivateItem(itemId),
            _ => _host.CanInteractWithInventory);
        ActivateItemCommand = _activateItemCommand;
        ClearToolCommand = new RelayCommand(ClearTool);
        SelectModeCommand = new RelayCommand(SelectMode);
        LookModeCommand = new RelayCommand(LookMode);
        RefreshFromSession();
    }

    /// <summary>Owned items with localized names, descriptions, and counts.</summary>
    public ObservableCollection<InventoryItemViewModel> Items { get; } = [];

    /// <summary>Whether the inventory overlay is open.</summary>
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

    /// <summary>Whether the inventory contains any items.</summary>
    public bool HasItems => Items.Count > 0;

    /// <summary>Identifier of the item currently selected as the active tool.</summary>
    public ItemId? ActiveToolId => _host.Toolbar.ActiveToolId;

    /// <summary>String form of the active tool identifier for UI bindings.</summary>
    public string? ActiveToolKey => _host.Toolbar.ActiveToolKey;

    /// <summary>Current inventory click mode.</summary>
    public InventoryActionMode Mode
    {
        get => _mode;
        private set
        {
            if (_mode == value)
            {
                return;
            }

            SetProperty(ref _mode, value, nameof(Mode));
            NotifyPropertyChanged(nameof(IsLookMode));
        }
    }

    /// <summary>Whether item clicks use the look verb.</summary>
    public bool IsLookMode => _mode == InventoryActionMode.Look;

    /// <summary>Asset key for the select/use action mode icon.</summary>
    public string SelectModeIconKey { get; } = Assets.UseCursor;

    /// <summary>Asset key for the look action mode icon.</summary>
    public string LookModeIconKey { get; } = Assets.LookCursor;

    /// <summary>Localized name of the item currently shown in the info area.</summary>
    public string InfoItemName
    {
        get => _infoItemName;
        private set => SetProperty(ref _infoItemName, value);
    }

    /// <summary>Localized description of the item currently shown in the info area.</summary>
    public string InfoItemDescription
    {
        get => _infoItemDescription;
        private set => SetProperty(ref _infoItemDescription, value);
    }

    /// <summary>Opens the inventory and pauses the game with <see cref="PauseReason.Inventory"/>.</summary>
    public ICommand OpenCommand { get; }

    /// <summary>Closes the inventory and resumes the inventory pause reason.</summary>
    public ICommand CloseCommand { get; }

    /// <summary>Toggles the inventory open or closed.</summary>
    public ICommand ToggleCommand { get; }

    /// <summary>Activates an owned item according to the current <see cref="Mode"/>.</summary>
    public ICommand ActivateItemCommand { get; }

    /// <summary>Clears the active tool.</summary>
    public ICommand ClearToolCommand { get; }

    /// <summary>Switches item clicks to selection/combination mode.</summary>
    public ICommand SelectModeCommand { get; }

    /// <summary>Switches item clicks to look mode.</summary>
    public ICommand LookModeCommand { get; }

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

        base.DetachHandlers();
    }

    /// <summary>Opens the inventory and pauses the session.</summary>
    public InteractionOutcome Open()
    {
        var outcome = _interactions.PauseInventory(IsOpen);
        if (outcome.Accepted)
        {
            _reopenAfterDialogue = false;
            Mode = InventoryActionMode.Select;
            SetInfoItem(_host.Toolbar.ActiveToolId);
            IsOpen = true;
        }

        return outcome;
    }

    /// <summary>Closes the inventory and resumes the session.</summary>
    public InteractionOutcome Close()
    {
        var outcome = _interactions.ResumeInventory(IsOpen);
        if (outcome.Accepted)
        {
            _reopenAfterDialogue = false;
            IsOpen = false;
        }

        return outcome;
    }

    /// <summary>Toggles the inventory open state.</summary>
    public InteractionOutcome Toggle() => IsOpen ? Close() : Open();

    /// <summary>Switches item clicks to selection/combination mode.</summary>
    public void SelectMode() => Mode = InventoryActionMode.Select;

    /// <summary>Switches item clicks to look mode.</summary>
    public void LookMode() => Mode = InventoryActionMode.Look;

    /// <summary>Selects an owned item as the active tool and shows its description.</summary>
    public void SelectItem(ItemId itemId)
    {
        if (!_host.Quest.Session.State.Inventory.Contains(itemId))
        {
            return;
        }

        _host.Toolbar.SelectTool(itemId);
        SetInfoItem(itemId);
    }

    /// <summary>Clears the active tool and selection information.</summary>
    public void ClearTool()
    {
        _host.Toolbar.ClearTool();
        SetInfoItem(null);
    }

    /// <summary>
    /// Activates a clicked owned item: looks at it in look mode, combines it with the active tool,
    /// or selects it as the active tool and shows its description.
    /// </summary>
    public InteractionOutcome ActivateItem(ItemId itemId)
    {
        var validation = _interactions.ValidateItemActivation(itemId);
        if (!validation.Accepted)
        {
            return validation;
        }

        if (Mode == InventoryActionMode.Look)
        {
            return LookAtItem(itemId);
        }

        var toolbar = _host.Toolbar;
        if (toolbar.ActiveToolId is { } tool && tool != itemId)
        {
            return CombineItems(tool, itemId);
        }

        SelectItem(itemId);
        return validation;
    }

    /// <summary>Looks at an owned inventory item through the session's look verb.</summary>
    public InteractionOutcome LookAtItem(ItemId itemId)
    {
        if (!_host.Quest.Session.State.Inventory.Contains(itemId))
        {
            var session = _host.Quest.Session;
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "item is not owned");
        }

        SetInfoItem(itemId);
        var wasOpen = IsOpen;
        var outcome = _interactions.ExecuteLook(itemId, wasOpen, SetIsOpen);
        _reopenAfterDialogue = wasOpen && _host.Quest.Session.State.ActiveDialogue is not null;
        return outcome;
    }

    /// <summary>Combines a tool item with another inventory item through the session.</summary>
    public InteractionOutcome CombineItems(ItemId tool, ItemId target)
    {
        var wasOpen = IsOpen;
        var outcome = _interactions.ExecuteCombination(tool, target, wasOpen, SetIsOpen);
        _reopenAfterDialogue = wasOpen && _host.Quest.Session.State.ActiveDialogue is not null;
        SetInfoItem(target);
        return outcome;
    }

    /// <summary>Reprojects inventory items from the active session state.</summary>
    public void RefreshFromSession()
    {
        var session = _host.Quest.Session;
        var inventory = session.State.Inventory;
        var activeTool = _host.Toolbar.ActiveToolId;
        var ids = new List<ItemId>(inventory.Items.Keys);
        ids.Sort((left, right) => string.CompareOrdinal(left.Value, right.Value));
        RemoveStaleViews();
        Items.Clear();
        foreach (var id in ids)
        {
            var count = inventory.Count(id);
            if (count <= 0)
            {
                continue;
            }

            var definition = session.Definition.FindItem(id);
            if (definition is null)
            {
                continue;
            }

            var view = FindView(id);
            var descriptionArguments = ResolveArguments(definition.DescriptionArguments);
            if (view is null)
            {
                view = new InventoryItemViewModel(
                    definition,
                    count,
                    activeTool == id,
                    _localization,
                    descriptionArguments);
                _itemViews.Add(view);
            }
            else
            {
                view.Count = count;
                view.IsActiveTool = activeTool == id;
                view.RefreshLocalization(_localization, descriptionArguments);
            }

            Items.Add(view);
        }

        RefreshInfoItem();
        NotifyPropertyChanged(nameof(HasItems));
        NotifyPropertyChanged(nameof(ActiveToolId));
        NotifyPropertyChanged(nameof(ActiveToolKey));
    }

    internal void SyncToolSelection()
    {
        var activeTool = _host.Toolbar.ActiveToolId;
        foreach (var item in Items)
        {
            item.IsActiveTool = activeTool == item.Id;
        }

        SetInfoItem(activeTool);

        NotifyPropertyChanged(nameof(ActiveToolId));
        NotifyPropertyChanged(nameof(ActiveToolKey));
    }

    internal void ReopenAfterDialogueIfNeeded()
    {
        if (!_reopenAfterDialogue)
        {
            return;
        }

        var session = _host.Quest.Session;
        if (IsOpen || session.Status != QuestStatus.Running)
        {
            _reopenAfterDialogue = false;
            return;
        }

        if (session.IsBusy || session.IsPaused || session.State.ActiveDialogue is not null)
        {
            return;
        }

        var outcome = _host.Execute(current => current.Pause(PauseReason.Inventory));
        if (outcome.Accepted)
        {
            _reopenAfterDialogue = false;
            IsOpen = true;
        }
    }

    internal void ResetForSession()
    {
        _reopenAfterDialogue = false;
        IsOpen = false;
        Mode = InventoryActionMode.Select;
        _itemViews.Clear();
        Items.Clear();
        SetInfoItem(null);
        RefreshFromSession();
    }

    internal void RaiseCommandStates()
    {
        _openCommand.RaiseCanExecuteChanged();
        _closeCommand.RaiseCanExecuteChanged();
        _toggleCommand.RaiseCanExecuteChanged();
        _activateItemCommand.RaiseCanExecuteChanged();
    }

    private void RemoveStaleViews()
    {
        var inventory = _host.Quest.Session.State.Inventory;
        for (var index = _itemViews.Count - 1; index >= 0; index--)
        {
            if (!inventory.Contains(_itemViews[index].Id))
            {
                _itemViews.RemoveAt(index);
            }
        }
    }

    private InventoryItemViewModel? FindView(ItemId id)
    {
        foreach (var view in _itemViews)
        {
            if (view.Id == id)
            {
                return view;
            }
        }

        return null;
    }

    private void RefreshInfoItem()
    {
        if (_infoItemId is null)
        {
            return;
        }

        if (!_host.Quest.Session.State.Inventory.Contains(_infoItemId.Value))
        {
            SetInfoItem(null);
            return;
        }

        ApplyInfoText(_infoItemId.Value);
    }

    private void SetInfoItem(ItemId? itemId)
    {
        if (itemId is not { } id ||
            !_host.Quest.Session.State.Inventory.Contains(id) ||
            _host.Quest.Definition.FindItem(id) is null)
        {
            _infoItemId = null;
            InfoItemName = string.Empty;
            InfoItemDescription = string.Empty;
            return;
        }

        _infoItemId = id;
        ApplyInfoText(id);
    }

    private void ApplyInfoText(ItemId itemId)
    {
        var definition = _host.Quest.Definition.FindItem(itemId);
        if (definition is null)
        {
            return;
        }

        InfoItemName = LocalizationHelper.Resolve(_localization, definition.Name);
        InfoItemDescription = LocalizationHelper.Resolve(
            _localization,
            definition.Description,
            ResolveArguments(definition.DescriptionArguments));
    }

    private int[]? ResolveArguments(IReadOnlyList<VariableReference>? arguments)
    {
        if (arguments is null || arguments.Count == 0)
        {
            return null;
        }

        var state = _host.Quest.Session.State;
        return [.. arguments.Select(state.GetVariable)];
    }

    private void SetIsOpen(bool isOpen) => IsOpen = isOpen;

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshFromSession();
}
