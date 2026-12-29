namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual surface for the Game Over overlay.</summary>
public interface IGameOverVisual
{
    /// <summary>Raised when the load action is clicked.</summary>
    event Action? LoadClicked;

    /// <summary>Raised when the main menu action is clicked.</summary>
    event Action? MainMenuClicked;

    /// <summary>Raised when the exit action is clicked.</summary>
    event Action? ExitClicked;

    /// <summary>Applies whether the Game Over overlay is visible.</summary>
    void SetVisible(bool visible);

    /// <summary>Applies localized Game Over title, reason, and action labels.</summary>
    void SetLabels(GameOverLabels labels);
}
