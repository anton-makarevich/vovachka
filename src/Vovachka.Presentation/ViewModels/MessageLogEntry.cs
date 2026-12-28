using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>One transient message shown in the side-rail event feed.</summary>
public sealed class MessageLogEntry : BindableBase, IDisposable
{
    private string _text;
    private string? _speaker;
    private double _ageSeconds;
    private float _opacity = 1f;
    private float _verticalOffset;
    private bool _isNewest;
    private bool _isDisposed;
    private readonly IReadOnlyList<int>? _arguments;

    internal MessageLogEntry(
        long id,
        TextKey textKey,
        TextKey? speakerKey,
        ILocalizationService localization,
        IReadOnlyList<int>? arguments = null)
    {
        ArgumentNullException.ThrowIfNull(localization);
        Id = id;
        TextKey = textKey;
        SpeakerKey = speakerKey;
        _arguments = arguments;
        _text = LocalizationHelper.Resolve(localization, textKey, arguments);
        _speaker = LocalizationHelper.ResolveNullable(localization, speakerKey);
    }

    /// <summary>Stable identifier used by visual binders to reconcile feed rows.</summary>
    public long Id { get; }

    /// <summary>Localization key for the message text.</summary>
    public TextKey TextKey { get; }

    /// <summary>Optional localization key for the speaker.</summary>
    public TextKey? SpeakerKey { get; }

    /// <summary>Resolved message text.</summary>
    public string Text
    {
        get => _text;
        private set => SetProperty(ref _text, value);
    }

    /// <summary>Resolved speaker name, when present.</summary>
    public string? Speaker
    {
        get => _speaker;
        private set => SetProperty(ref _speaker, value);
    }

    /// <summary>Time elapsed since the message arrived.</summary>
    public double AgeSeconds
    {
        get => _ageSeconds;
        private set => SetProperty(ref _ageSeconds, value);
    }

    /// <summary>Current projection opacity, fading to zero as the entry expires.</summary>
    public float Opacity
    {
        get => _opacity;
        private set => SetProperty(ref _opacity, value);
    }

    /// <summary>Additional downward slide offset applied while the entry exits.</summary>
    public float VerticalOffset
    {
        get => _verticalOffset;
        private set => SetProperty(ref _verticalOffset, value);
    }

    /// <summary>Whether this entry is the newest visible message and should be highlighted.</summary>
    public bool IsNewest
    {
        get => _isNewest;
        private set => SetProperty(ref _isNewest, value);
    }

    /// <summary>Whether this entry has reached the end of its lifetime.</summary>
    public bool IsExpired => AgeSeconds >= MessageLogViewModel.EntryLifetimeSeconds;

    /// <summary>Whether this entry has been disposed after leaving the feed.</summary>
    public bool IsDisposed => _isDisposed;

    /// <summary>Releases this entry once it is no longer visible in the feed.</summary>
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        GC.SuppressFinalize(this);
    }

    internal void SetNewest(bool isNewest) => IsNewest = isNewest;

    internal void Advance(double deltaSeconds)
    {
        if (_isDisposed)
        {
            return;
        }

        AgeSeconds += deltaSeconds;
        var fadeStart = MessageLogViewModel.EntryLifetimeSeconds - MessageLogViewModel.FadeDurationSeconds;
        if (AgeSeconds <= fadeStart)
        {
            Opacity = 1f;
            VerticalOffset = 0f;
            return;
        }

        var progress = Math.Clamp(
            (AgeSeconds - fadeStart) / MessageLogViewModel.FadeDurationSeconds,
            0d,
            1d);
        Opacity = (float)(1d - progress);
        VerticalOffset = (float)(progress * MessageLogViewModel.ExitSlideDistance);
    }

    internal void RefreshLocalization(ILocalizationService localization)
    {
        if (_isDisposed)
        {
            return;
        }

        Text = LocalizationHelper.Resolve(localization, TextKey, _arguments);
        Speaker = LocalizationHelper.ResolveNullable(localization, SpeakerKey);
    }
}
