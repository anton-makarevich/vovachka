using System.ComponentModel;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Binds message log state and actions to an <see cref="IMessageLogVisual"/>.</summary>
public sealed class MessageLogBinder : IDisposable
{
    private readonly MessageLogViewModel _viewModel;
    private readonly IMessageLogVisual _visual;
    private readonly BindingScope _scope = new();
    private readonly BindingScope _historyScope = new();
    private bool _isAttached;

    /// <summary>Creates a message log binder for the supplied view model and visual target.</summary>
    public MessageLogBinder(MessageLogViewModel viewModel, IMessageLogVisual visual)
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
        _scope.AddCollectionChanged(_viewModel.History, OnHistoryChanged);
        _visual.AdvanceClicked += Advance;
        _visual.ContinueClicked += Continue;
        _visual.SkipClicked += Skip;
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
        _visual.AdvanceClicked -= Advance;
        _visual.ContinueClicked -= Continue;
        _visual.SkipClicked -= Skip;
        _scope.Clear();
        _historyScope.Clear();
    }

    /// <summary>Advances to the next message.</summary>
    public void Advance() => _viewModel.AdvanceCommand.Execute(null);

    /// <summary>Continues past the current message.</summary>
    public void Continue() => _viewModel.ContinueCommand.Execute(null);

    /// <summary>Skips the current message and queued messages.</summary>
    public void Skip() => _viewModel.SkipCommand.Execute(null);

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        GC.SuppressFinalize(this);
    }

    private void ApplyAll()
    {
        _visual.SetVisible(_viewModel.HasMessage);
        _visual.SetCurrent(_viewModel.CurrentText, _viewModel.CurrentSpeaker);
        _visual.SetCanAdvance(_viewModel.AdvanceCommand.CanExecute(null));
        _visual.SetCanSkip(_viewModel.SkipCommand.CanExecute(null));
        _visual.SetLabels(new MessageLogLabels(
            _viewModel.AdvanceLabel,
            _viewModel.ContinueLabel,
            _viewModel.SkipLabel));
        ApplyHistory();
    }

    private void ApplyHistory()
    {
        _historyScope.Clear();
        var history = new List<MessageVisualState>(_viewModel.History.Count);
        foreach (var entry in _viewModel.History)
        {
            _historyScope.AddPropertyChanged(entry, OnHistoryEntryChanged);
            history.Add(new MessageVisualState(entry.Text, entry.Speaker));
        }

        _visual.SetHistory(history);
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) => ApplyAll();

    private void OnHistoryChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) =>
        ApplyHistory();

    private void OnHistoryEntryChanged(object? sender, PropertyChangedEventArgs e) => ApplyHistory();
}
