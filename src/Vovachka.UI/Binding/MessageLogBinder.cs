using System.Collections.Specialized;
using System.ComponentModel;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Binds side-rail event feed state to an <see cref="IMessageLogVisual"/>.</summary>
public sealed class MessageLogBinder : IDisposable
{
    private readonly MessageLogViewModel _viewModel;
    private readonly IMessageLogVisual _visual;
    private readonly BindingScope _scope = new();
    private readonly BindingScope _entryScope = new();
    private bool _isAttached;

    /// <summary>Creates a message feed binder for the supplied view model and visual target.</summary>
    public MessageLogBinder(MessageLogViewModel viewModel, IMessageLogVisual visual)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        ArgumentNullException.ThrowIfNull(visual);
        _viewModel = viewModel;
        _visual = visual;
    }

    /// <summary>Whether this binder is attached to the view model and visual target.</summary>
    public bool IsAttached => _isAttached;

    /// <summary>Subscribes to view-model changes and applies the current feed state.</summary>
    public void Attach()
    {
        if (_isAttached)
        {
            return;
        }

        _isAttached = true;
        _scope.AddPropertyChanged(_viewModel, OnViewModelPropertyChanged);
        _scope.AddCollectionChanged(_viewModel.Entries, OnEntriesChanged);
        ApplyAll();
    }

    /// <summary>Unsubscribes all view-model subscriptions.</summary>
    public void Detach()
    {
        if (!_isAttached)
        {
            return;
        }

        _isAttached = false;
        _scope.Clear();
        _entryScope.Clear();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        GC.SuppressFinalize(this);
    }

    private void ApplyAll()
    {
        _visual.SetVisible(_viewModel.HasEntries);
        ApplyEntries();
    }

    private void ApplyEntries()
    {
        _entryScope.Clear();
        var entries = new List<MessageVisualState>(_viewModel.Entries.Count);
        foreach (var entry in _viewModel.Entries)
        {
            _entryScope.AddPropertyChanged(entry, OnEntryPropertyChanged);
            entries.Add(new MessageVisualState(
                entry.Id,
                entry.Text,
                entry.Speaker,
                entry.IsNewest,
                entry.VerticalOffset,
                entry.Opacity,
                entry.AgeSeconds));
        }

        _visual.SetEntries(entries);
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e) => ApplyAll();

    private void OnEntriesChanged(object? sender, NotifyCollectionChangedEventArgs e) => ApplyAll();

    private void OnEntryPropertyChanged(object? sender, PropertyChangedEventArgs e) => ApplyEntries();
}
