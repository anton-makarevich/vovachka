using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>One resolved message shown by the message log.</summary>
public sealed class MessageLogEntry : BindableBase
{
    private string _text;
    private string? _speaker;

    /// <summary>Creates a message entry resolved through the localization service.</summary>
    public MessageLogEntry(TextKey textKey, TextKey? speakerKey, ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(localization);
        TextKey = textKey;
        SpeakerKey = speakerKey;
        _text = LocalizationHelper.Resolve(localization, textKey);
        _speaker = LocalizationHelper.ResolveNullable(localization, speakerKey);
    }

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

    internal void RefreshLocalization(ILocalizationService localization)
    {
        Text = LocalizationHelper.Resolve(localization, TextKey);
        Speaker = LocalizationHelper.ResolveNullable(localization, SpeakerKey);
    }
}
