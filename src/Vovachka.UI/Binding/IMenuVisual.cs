namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual surface for the pause menu overlay.</summary>
public interface IMenuVisual
{
    /// <summary>Raised when the resume button is clicked.</summary>
    event Action? ResumeClicked;

    /// <summary>Raised when the save/load menu entry is clicked.</summary>
    event Action? SaveLoadClicked;

    /// <summary>Raised when the settings menu entry is clicked.</summary>
    event Action? SettingsClicked;

    /// <summary>Applies whether the pause menu overlay is visible.</summary>
    void SetVisible(bool visible);

    /// <summary>Applies localized pause menu labels.</summary>
    void SetLabels(MenuLabels labels);
}
