using System.Collections.ObjectModel;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;
using Sanet.Quest.Runtime;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Transient, non-blocking side-rail event feed projection.</summary>
public sealed class MessageLogViewModel : BaseViewModel
{
    /// <summary>Total lifetime of a feed entry before it is removed and disposed.</summary>
    public const double EntryLifetimeSeconds = 6d;

    /// <summary>Duration of the fade-and-slide exit at the end of an entry's lifetime.</summary>
    public const double FadeDurationSeconds = 1d;

    /// <summary>Extra downward slide distance in design units while an entry exits.</summary>
    public const float ExitSlideDistance = 140f;

    /// <summary>Maximum number of entries retained in the feed at once.</summary>
    public const int MaxVisibleEntries = 5;

    private readonly ILocalizationService _localization;
    private bool _isAttached;
    private long _nextId;
    private bool _hasEntries;

    /// <summary>Creates an event feed using the supplied localization service.</summary>
    public MessageLogViewModel(ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(localization);
        _localization = localization;
    }

    /// <summary>Currently visible entries ordered newest first.</summary>
    public ObservableCollection<MessageLogEntry> Entries { get; } = [];

    /// <summary>Whether the feed currently has at least one visible entry.</summary>
    public bool HasEntries
    {
        get => _hasEntries;
        private set => SetProperty(ref _hasEntries, value);
    }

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

    /// <summary>Consumes a session event, adding message events to the top of the feed.</summary>
    public void ProcessEvent(QuestEvent questEvent)
    {
        ArgumentNullException.ThrowIfNull(questEvent);
        if (questEvent is ShowMessageEvent message)
        {
            AddMessage(message.Text, message.Speaker, message.Arguments);
        }
    }

    /// <summary>Advances entry lifetimes by <paramref name="delta"/>, removing expired entries.</summary>
    public void Update(TimeSpan delta)
    {
        if (delta < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(delta), delta, "Feed update delta cannot be negative.");
        }

        var seconds = delta.TotalSeconds;
        for (var index = Entries.Count - 1; index >= 0; index--)
        {
            var entry = Entries[index];
            entry.Advance(seconds);
            if (!entry.IsExpired)
            {
                continue;
            }

            Entries.RemoveAt(index);
            entry.Dispose();
        }

        UpdateNewestFlags();
        UpdateHasEntries();
    }

    /// <summary>Clears all visible entries and disposes them.</summary>
    public void Clear()
    {
        foreach (var entry in Entries)
        {
            entry.Dispose();
        }

        Entries.Clear();
        UpdateHasEntries();
    }

    private void AddMessage(
        TextKey textKey,
        TextKey? speakerKey,
        IReadOnlyList<int>? arguments = null)
    {
        var entry = new MessageLogEntry(++_nextId, textKey, speakerKey, _localization, arguments);
        Entries.Insert(0, entry);
        while (Entries.Count > MaxVisibleEntries)
        {
            var oldest = Entries[^1];
            Entries.RemoveAt(Entries.Count - 1);
            oldest.Dispose();
        }

        UpdateNewestFlags();
        UpdateHasEntries();
    }

    private void UpdateNewestFlags()
    {
        for (var index = 0; index < Entries.Count; index++)
        {
            Entries[index].SetNewest(index == 0);
        }
    }

    private void UpdateHasEntries() => HasEntries = Entries.Count > 0;

    private void RefreshLocalization()
    {
        foreach (var entry in Entries)
        {
            entry.RefreshLocalization(_localization);
        }
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshLocalization();
}
