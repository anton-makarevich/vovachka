using Sanet.Quest.Core;

namespace Sanet.Quest.State;

/// <summary>Ordered text-key entries recorded in the quest journal.</summary>
public sealed class JournalState
{
    private readonly List<TextKey> _entries = [];

    /// <summary>Journal entries in insertion order.</summary>
    public IReadOnlyList<TextKey> Entries => _entries;

    /// <summary>Number of entries.</summary>
    public int Count => _entries.Count;

    /// <summary>Returns whether <paramref name="entry"/> is recorded.</summary>
    public bool Contains(TextKey entry) => _entries.Contains(entry);

    /// <summary>Adds an entry once, preserving order.</summary>
    public void Add(TextKey entry)
    {
        if (!_entries.Contains(entry))
        {
            _entries.Add(entry);
        }
    }

    /// <summary>Removes all entries.</summary>
    public void Clear() => _entries.Clear();

    /// <summary>Creates an independent copy of this journal.</summary>
    public JournalState Clone()
    {
        var clone = new JournalState();
        clone._entries.AddRange(_entries);
        return clone;
    }
}
