using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>One selectable option in an active dialogue choice node.</summary>
public sealed class DialogueOptionViewModel : BindableBase
{
    private string _text;

    /// <summary>Creates a dialogue option resolved through the localization service.</summary>
    public DialogueOptionViewModel(string id, TextKey textKey, ILocalizationService localization)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(localization);
        Id = id;
        TextKey = textKey;
        _text = LocalizationHelper.Resolve(localization, textKey);
    }

    /// <summary>Stable option identifier passed to the session.</summary>
    public string Id { get; }

    /// <summary>Localization key for the option text.</summary>
    public TextKey TextKey { get; }

    /// <summary>Resolved option text.</summary>
    public string Text
    {
        get => _text;
        private set => SetProperty(ref _text, value);
    }

    internal void RefreshLocalization(ILocalizationService localization) =>
        Text = LocalizationHelper.Resolve(localization, TextKey);
}
