namespace Sanet.Vovachka.UI.Binding;

internal sealed class NullSettingsVisual : ISettingsVisual
{
    public event Action? CloseClicked
    {
        add { }
        remove { }
    }

    public event Action<string>? LanguageSelected
    {
        add { }
        remove { }
    }

    public void SetVisible(bool visible)
    {
    }

    public void SetLanguages(IReadOnlyList<SettingsLanguageVisualState> languages)
    {
    }

    public void SetLabels(SettingsLabels labels)
    {
    }
}
