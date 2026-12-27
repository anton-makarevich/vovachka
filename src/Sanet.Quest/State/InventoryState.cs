using Sanet.Quest.Core;

namespace Sanet.Quest.State;

/// <summary>Mutable item counts held by the hero.</summary>
public sealed class InventoryState
{
    private readonly Dictionary<ItemId, int> _items = [];

    /// <summary>Raised after an item is removed from the inventory.</summary>
    public event Action<ItemId>? ItemRemoved;

    /// <summary>All item counts currently held.</summary>
    public IReadOnlyDictionary<ItemId, int> Items => _items;

    /// <summary>Returns how many of <paramref name="id"/> are held.</summary>
    public int Count(ItemId id) => _items.GetValueOrDefault(id);

    /// <summary>Returns whether at least one of <paramref name="id"/> is held.</summary>
    public bool Contains(ItemId id) => Count(id) > 0;

    /// <summary>Adds <paramref name="count"/> of <paramref name="id"/>.</summary>
    public void Add(ItemId id, int count = 1)
    {
        if (count < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Item count must be positive.");
        }

        _items[id] = Count(id) + count;
    }

    /// <summary>Sets an exact count; zero removes the item.</summary>
    public void SetCount(ItemId id, int count)
    {
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Item count cannot be negative.");
        }

        if (count == 0)
        {
            if (_items.Remove(id))
            {
                ItemRemoved?.Invoke(id);
            }

            return;
        }

        _items[id] = count;
    }

    /// <summary>Removes <paramref name="count"/> of <paramref name="id"/> if enough are held.</summary>
    public bool Remove(ItemId id, int count = 1)
    {
        if (count < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Item count must be positive.");
        }

        var existing = Count(id);
        if (existing < count)
        {
            return false;
        }

        if (existing == count)
        {
            _items.Remove(id);
            ItemRemoved?.Invoke(id);
        }
        else
        {
            _items[id] = existing - count;
        }

        return true;
    }

    /// <summary>Removes all items.</summary>
    public void Clear()
    {
        var removedIds = _items.Keys.ToList();
        _items.Clear();
        foreach (var id in removedIds)
        {
            ItemRemoved?.Invoke(id);
        }
    }

    /// <summary>Creates an independent copy of this inventory.</summary>
    public InventoryState Clone()
    {
        var clone = new InventoryState();
        foreach (var entry in _items)
        {
            clone._items[entry.Key] = entry.Value;
        }

        return clone;
    }
}
