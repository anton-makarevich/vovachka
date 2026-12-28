using System.Collections.Frozen;
using System.Collections.ObjectModel;
using Sanet.Quest.Core;

namespace Sanet.Quest.State;

/// <summary>Mutable item counts held by the hero.</summary>
public sealed class InventoryState
{
    private readonly Dictionary<ItemId, int> _items = [];
    private readonly Dictionary<ItemId, Dictionary<VariableId, int>> _itemVariables = [];

    /// <summary>Raised after an item is removed from the inventory.</summary>
    public event Action<ItemId>? ItemRemoved;

    /// <summary>All item counts currently held.</summary>
    public IReadOnlyDictionary<ItemId, int> Items => _items;

    /// <summary>Returns how many of <paramref name="id"/> are held.</summary>
    public int Count(ItemId id) => _items.GetValueOrDefault(id);

    /// <summary>Returns whether at least one of <paramref name="id"/> is held.</summary>
    public bool Contains(ItemId id) => Count(id) > 0;

    /// <summary>Returns an item-scoped variable value, or zero when the item or variable is absent.</summary>
    public int GetVariable(ItemId id, VariableId variable) =>
        _itemVariables.TryGetValue(id, out var variables)
            ? variables.GetValueOrDefault(variable)
            : 0;

    /// <summary>Returns all item-scoped variables on <paramref name="id"/>.</summary>
    public IReadOnlyDictionary<VariableId, int> GetVariables(ItemId id) =>
        _itemVariables.TryGetValue(id, out var variables)
            ? new ReadOnlyDictionary<VariableId, int>(variables)
            : EmptyVariables;

    /// <summary>Sets an item-scoped variable on an owned item; zero removes the variable.</summary>
    public void SetVariable(ItemId id, VariableId variable, int value)
    {
        if (!_items.ContainsKey(id))
        {
            return;
        }

        if (value == 0)
        {
            if (_itemVariables.TryGetValue(id, out var existing) &&
                existing.Remove(variable) &&
                existing.Count == 0)
            {
                _itemVariables.Remove(id);
            }

            return;
        }

        if (!_itemVariables.TryGetValue(id, out var variables))
        {
            variables = [];
            _itemVariables[id] = variables;
        }

        variables[variable] = value;
    }

    /// <summary>Adds a delta to an item-scoped variable on an owned item.</summary>
    public void AddVariable(ItemId id, VariableId variable, int delta) =>
        SetVariable(id, variable, GetVariable(id, variable) + delta);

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
                _itemVariables.Remove(id);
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
            _itemVariables.Remove(id);
            ItemRemoved?.Invoke(id);
        }
        else
        {
            _items[id] = existing - count;
        }

        return true;
    }

    /// <summary>Removes all items and item-scoped variables.</summary>
    public void Clear()
    {
        var removedIds = _items.Keys.ToList();
        _items.Clear();
        _itemVariables.Clear();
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

        foreach (var entry in _itemVariables)
        {
            clone._itemVariables[entry.Key] = entry.Value.ToDictionary(
                variable => variable.Key,
                variable => variable.Value);
        }

        return clone;
    }

    private static readonly FrozenDictionary<VariableId, int> EmptyVariables = [];
}
