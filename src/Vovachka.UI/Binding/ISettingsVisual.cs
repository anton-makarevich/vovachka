namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual surface for the shared settings overlay.</summary>
public interface ISettingsVisual
{
    /// <summary>Raised when the settings close action is clicked.</summary>
    event Action? CloseClicked;

    /// <summary>Raised when a language option is selected.</summary>
    event Action<string>? LanguageSelected;

    /// <summary>Applies whether the settings overlay is visible.</summary>
    void SetVisible(bool visible);

    /// <summary>Applies the available language options and selection state.</summary>
    void SetLanguages(IReadOnlyList<SettingsLanguageVisualState> languages);

    /// <summary>Applies localized settings labels.</summary>
    void SetLabels(SettingsLabels labels);
}
