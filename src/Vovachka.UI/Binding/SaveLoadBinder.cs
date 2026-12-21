using System.ComponentModel;
using System.Globalization;
using System.Windows.Input;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Binds save/load state and actions to an <see cref="ISaveLoadVisual"/>.</summary>
public sealed class SaveLoadBinder : IDisposable
{
    private readonly SaveLoadViewModel _viewModel;
    private readonly ISaveLoadVisual _visual;
    private readonly BindingScope _scope = new();
    private readonly BindingScope _slotScope = new();
    private bool _isAttached;

    /// <summary>Creates a save/load binder for the supplied view model and visual target.</summary>
    public SaveLoadBinder(SaveLoadViewModel viewModel, ISaveLoadVisual visual)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        ArgumentNullException.ThrowIfNull(visual);
        _viewModel = viewModel;
        _visual = visual;
    }

    /// <summary>Whether this binder is attached to the view model and visual target.</summary>
    public bool IsAttached => _isAttached;

    /// <summary>Subscribes to view-model and visual input events and applies the current state.</summary>
    public void Attach()
    {
        if (_isAttached)
        {
            return;
        }

        _isAttached = true;
        _scope.AddPropertyChanged(_viewModel, OnPropertyChanged);
        _visual.SaveClicked += Save;
        _visual.LoadClicked += Load;
        _visual.DeleteClicked += RequestDelete;
        _visual.RefreshClicked += Refresh;
        _visual.ConfirmDeleteClicked += ConfirmDelete;
        _visual.CancelDeleteClicked += CancelDelete;
        _visual.NewSlotClicked += SaveNewSlot;
        _visual.CloseClicked += Close;
        ApplyAll();
    }

    /// <summary>Unsubscribes all view-model and visual input events.</summary>
    public void Detach()
    {
        if (!_isAttached)
        {
            return;
        }

        _isAttached = false;
        _visual.SaveClicked -= Save;
        _visual.LoadClicked -= Load;
        _visual.DeleteClicked -= RequestDelete;
        _visual.RefreshClicked -= Refresh;
        _visual.ConfirmDeleteClicked -= ConfirmDelete;
        _visual.CancelDeleteClicked -= CancelDelete;
        _visual.NewSlotClicked -= SaveNewSlot;
        _visual.CloseClicked -= Close;
        _scope.Clear();
        _slotScope.Clear();
    }

    /// <summary>Saves to the supplied slot.</summary>
    public void Save(string slotId) => Execute(_viewModel.SaveCommand, slotId);

    /// <summary>Loads the supplied slot.</summary>
    public void Load(string slotId) => Execute(_viewModel.LoadCommand, slotId);

    /// <summary>Saves to the next unused slot identifier.</summary>
    public void SaveNewSlot() => Save(FindNextSlotId());

    /// <summary>Requests delete confirmation for the supplied slot.</summary>
    public void RequestDelete(string slotId) => _viewModel.RequestDeleteCommand.Execute(slotId);

    /// <summary>Confirms deletion of the pending slot.</summary>
    public void ConfirmDelete() => Execute(_viewModel.ConfirmDeleteCommand, null);

    /// <summary>Cancels pending delete confirmation.</summary>
    public void CancelDelete() => _viewModel.CancelDeleteCommand.Execute(null);

    /// <summary>Refreshes the save slot list.</summary>
    public void Refresh() => Execute(_viewModel.RefreshCommand, null);

    /// <summary>Cancels the pending save/load operation.</summary>
    public void CancelOperation() => _viewModel.CancelCommand.Execute(null);

    /// <summary>Closes the save/load overlay.</summary>
    public void Close() => _viewModel.CloseCommand.Execute(null);

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        GC.SuppressFinalize(this);
    }

    private static void Execute(ICommand? command, object? parameter) => command?.Execute(parameter);

    private string FindNextSlotId()
    {
        for (var index = 1; ; index++)
        {
            var candidate = string.Create(CultureInfo.InvariantCulture, $"slot-{index}");
            var exists = false;
            foreach (var slot in _viewModel.Slots)
            {
                if (string.Equals(slot.SlotId, candidate, StringComparison.Ordinal))
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                return candidate;
            }
        }
    }

    private void ApplyAll()
    {
        _visual.SetVisible(_viewModel.IsOpen);
        _visual.SetEmptyState(_viewModel.IsEmpty, _viewModel.EmptyMessage);
        _visual.SetStatus(_viewModel.StatusMessage);
        _visual.SetError(_viewModel.ErrorMessage);
        _visual.SetDeleteConfirmation(_viewModel.IsDeleteConfirmationOpen, _viewModel.ConfirmationMessage);
        _visual.SetBusy(_viewModel.IsBusy);
        _visual.SetLabels(new SaveLoadLabels(
            _viewModel.Title,
            _viewModel.SaveLabel,
            _viewModel.LoadLabel,
            _viewModel.DeleteLabel,
            _viewModel.RefreshLabel,
            _viewModel.ConfirmDeleteLabel,
            _viewModel.CancelDeleteLabel,
            _viewModel.CloseLabel));
        ApplySlots();
    }

    private void ApplySlots()
    {
        _slotScope.Clear();
        var slots = new List<SaveSlotVisualState>(_viewModel.Slots.Count);
        foreach (var slot in _viewModel.Slots)
        {
            _slotScope.AddPropertyChanged(slot, OnSlotChanged);
            slots.Add(new SaveSlotVisualState(
                slot.SlotId,
                slot.Title,
                slot.ChapterName,
                slot.SceneName,
                slot.SavedAtDisplay));
        }

        _visual.SetSlots(slots);
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) => ApplyAll();

    private void OnSlotChanged(object? sender, PropertyChangedEventArgs e) => ApplySlots();
}
