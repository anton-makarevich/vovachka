using System.Collections.Specialized;
using System.ComponentModel;

namespace Sanet.Vovachka.UI.Binding;

internal sealed class BindingScope : IDisposable
{
    private readonly List<Action> _cleanups = [];

    public void AddPropertyChanged(INotifyPropertyChanged source, PropertyChangedEventHandler handler)
    {
        source.PropertyChanged += handler;
        _cleanups.Add(() => source.PropertyChanged -= handler);
    }

    public void AddCollectionChanged(INotifyCollectionChanged source, NotifyCollectionChangedEventHandler handler)
    {
        source.CollectionChanged += handler;
        _cleanups.Add(() => source.CollectionChanged -= handler);
    }

    public void Clear()
    {
        for (var index = _cleanups.Count - 1; index >= 0; index--)
        {
            _cleanups[index]();
        }

        _cleanups.Clear();
    }

    public void Dispose()
    {
        Clear();
        GC.SuppressFinalize(this);
    }
}
