namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual surface for the minimal main menu screen.</summary>
public interface IMainMenuVisual
{
    /// <summary>Raised when the new game button is clicked.</summary>
    event Action? NewGameClicked;

    /// <summary>Raised when the continue button is clicked.</summary>
    event Action? ContinueClicked;

    /// <summary>Applies localized main menu labels.</summary>
    void SetLabels(MainMenuLabels labels);

    /// <summary>Applies the root status message and visibility.</summary>
    void SetStatus(string? statusMessage, bool isVisible);
}
