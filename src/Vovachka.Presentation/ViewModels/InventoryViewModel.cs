using System.Collections.ObjectModel;
using System.Windows.Input;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Projects owned inventory, tool selection, and item combination into UI state.</summary>
public sealed class InventoryViewModel : BaseViewModel
{
    private readonly IGameSessionHost _host;
    private readonly ILocalizationService _localization;
    private readonly List<InventoryItemViewModel> _itemViews = [];
    private readonly RelayCommand _openCommand;
    private readonly RelayCommand _closeCommand;
    private readonly RelayCommand _toggleCommand;
    private readonly RelayCommand<ItemId> _interactItemCommand;
    private readonly RelayCommand<ItemCombination> _combineItemsCommand;
    private bool _isAttached;
    private bool _isOpen;

    /// <summary>Creates the inventory view model and projects the current inventory.</summary>
    public InventoryViewModel(IGameSessionHost host, ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(localization);
        _host = host;
        _localization = localization;
        _openCommand = new RelayCommand(() => Open(), () => !IsOpen && _host.CanOpenInventory);
        _closeCommand = new RelayCommand(() => Close(), () => IsOpen);
        _toggleCommand = new RelayCommand(() => Toggle(), () => IsOpen || _host.CanOpenInventory);
        OpenCommand = _openCommand;
        CloseCommand = _closeCommand;
        ToggleCommand = _toggleCommand;
        SelectItemCommand = new RelayCommand<ItemId>(SelectItem);
        ClearToolCommand = new RelayCommand(ClearTool);
        _interactItemCommand = new RelayCommand<ItemId>(id => InteractWithItem(id), _ => _host.CanInteractWithInventory);
        _combineItemsCommand = new RelayCommand<ItemCombination>(
            combination => CombineItems(combination.Tool, combination.Target),
            _ => _host.CanInteractWithInventory);
        InteractItemCommand = _interactItemCommand;
        CombineItemsCommand = _combineItemsCommand;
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

    /// <summary>Opens the inventory and pauses the game with <see cref="PauseReason.Inventory"/>.</summary>
    public ICommand OpenCommand { get; }

    /// <summary>Closes the inventory and resumes the inventory pause reason.</summary>
    public ICommand CloseCommand { get; }

    /// <summary>Toggles the inventory open or closed.</summary>
    public ICommand ToggleCommand { get; }

    /// <summary>Selects an owned item as the active tool.</summary>
    public ICommand SelectItemCommand { get; }

    /// <summary>Clears the active tool.</summary>
    public ICommand ClearToolCommand { get; }

    /// <summary>Interacts with an inventory item using the active verb or tool.</summary>
    public ICommand InteractItemCommand { get; }

    /// <summary>Combines a tool item with another inventory item.</summary>
    public ICommand CombineItemsCommand { get; }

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
        if (IsOpen)
        {
            var current = _host.Quest.Session;
            return InteractionOutcome.Rejected(current.Status, current.InputLocked, "inventory is already open");
        }

        var session = _host.Quest.Session;
        if (session.Status != QuestStatus.Running)
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "game ended");
        }

        if (!_host.CanOpenInventory)
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "input locked");
        }

        var outcome = _host.Execute(current => current.Pause(PauseReason.Inventory));
        if (outcome.Accepted)
        {
            IsOpen = true;
        }

        return outcome;
    }

    /// <summary>Closes the inventory and resumes the session.</summary>
    public InteractionOutcome Close()
    {
        if (!IsOpen)
        {
            var current = _host.Quest.Session;
            return InteractionOutcome.Rejected(current.Status, current.InputLocked, "inventory is not open");
        }

        var outcome = _host.Execute(session => session.Resume(PauseReason.Inventory));
        if (outcome.Accepted)
        {
            IsOpen = false;
        }

        return outcome;
    }

    /// <summary>Toggles the inventory open state.</summary>
    public InteractionOutcome Toggle() => IsOpen ? Close() : Open();

    /// <summary>Selects an owned item as the active tool.</summary>
    public void SelectItem(ItemId itemId)
    {
        if (_host.Quest.Session.State.Inventory.Contains(itemId))
        {
            _host.Toolbar.SelectTool(itemId);
        }
    }

    /// <summary>Clears the active tool.</summary>
    public void ClearTool() => _host.Toolbar.ClearTool();

    /// <summary>Interacts with an inventory item using the active tool or verb.</summary>
    public InteractionOutcome InteractWithItem(ItemId targetItem)
    {
        var toolbar = _host.Toolbar;
        if (toolbar.ActiveToolId is { } tool)
        {
            return tool == targetItem ? RejectSameItem() : CombineItems(tool, targetItem);
        }

        if (toolbar.ActiveVerbId is not { } verb)
        {
            var session = _host.Quest.Session;
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "no active verb or tool");
        }

        var request = new InteractionRequest(
            verb,
            null,
            new InteractionTarget.InventoryItem(targetItem),
            Approach: InteractionApproach.Auto);
        return ExecuteInventoryInteraction(request);
    }

    /// <summary>Combines a tool item with another inventory item through the session.</summary>
    public InteractionOutcome CombineItems(ItemId tool, ItemId target)
    {
        var request = new InteractionRequest(
            null,
            tool,
            new InteractionTarget.InventoryItem(target),
            Approach: InteractionApproach.Auto);
        return ExecuteInventoryInteraction(request);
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
            if (view is null)
            {
                view = new InventoryItemViewModel(definition, count, activeTool == id, _localization);
                _itemViews.Add(view);
            }
            else
            {
                view.Count = count;
                view.IsActiveTool = activeTool == id;
                view.RefreshLocalization(_localization);
            }

            Items.Add(view);
        }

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

        NotifyPropertyChanged(nameof(ActiveToolId));
        NotifyPropertyChanged(nameof(ActiveToolKey));
    }

    internal void ResetForSession()
    {
        IsOpen = false;
        _itemViews.Clear();
        Items.Clear();
        RefreshFromSession();
    }

    internal void RaiseCommandStates()
    {
        _openCommand.RaiseCanExecuteChanged();
        _closeCommand.RaiseCanExecuteChanged();
        _toggleCommand.RaiseCanExecuteChanged();
        _interactItemCommand.RaiseCanExecuteChanged();
        _combineItemsCommand.RaiseCanExecuteChanged();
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

    private InteractionOutcome ExecuteInventoryInteraction(InteractionRequest request)
    {
        var session = _host.Quest.Session;
        if (session.Status == QuestStatus.Ended)
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "game ended");
        }

        if (!_host.CanInteractWithInventory)
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "input locked");
        }

        var wasOpen = IsOpen;
        if (wasOpen)
        {
            var resume = _host.Execute(current => current.Resume(PauseReason.Inventory));
            if (resume.Accepted)
            {
                IsOpen = false;
            }
        }

        try
        {
            return _host.Execute(current => current.Interact(request));
        }
        finally
        {
            ReopenAfterInteraction(wasOpen);
        }
    }

    private void ReopenAfterInteraction(bool wasOpen)
    {
        var session = _host.Quest.Session;
        if (!wasOpen ||
            session.Status != QuestStatus.Running ||
            session.State.ActiveDialogue is not null)
        {
            return;
        }

        var pause = _host.Execute(current => current.Pause(PauseReason.Inventory));
        if (pause.Accepted)
        {
            IsOpen = true;
        }
    }

    private InteractionOutcome RejectSameItem()
    {
        var session = _host.Quest.Session;
        return InteractionOutcome.Rejected(session.Status, session.InputLocked, "tool and target are the same item");
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshFromSession();
}
