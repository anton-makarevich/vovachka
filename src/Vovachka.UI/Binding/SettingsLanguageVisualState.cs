namespace Sanet.Vovachka.UI.Binding;

/// <summary>Presentation of one selectable language in the settings overlay.</summary>
public sealed record SettingsLanguageVisualState(string Code, string DisplayName, bool IsSelected);
