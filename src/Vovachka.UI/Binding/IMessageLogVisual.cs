namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual surface for the message log overlay.</summary>
public interface IMessageLogVisual
{
    /// <summary>Raised when the advance button is clicked.</summary>
    event Action? AdvanceClicked;

    /// <summary>Raised when the continue button is clicked.</summary>
    event Action? ContinueClicked;

    /// <summary>Raised when the skip button is clicked.</summary>
    event Action? SkipClicked;

    /// <summary>Applies whether the message overlay is visible.</summary>
    void SetVisible(bool visible);

    /// <summary>Applies the current message text and speaker.</summary>
    void SetCurrent(string? text, string? speaker);

    /// <summary>Applies the message history list.</summary>
    void SetHistory(IReadOnlyList<MessageVisualState> history);

    /// <summary>Applies whether advance/continue actions are enabled.</summary>
    void SetCanAdvance(bool canAdvance);

    /// <summary>Applies whether skip is enabled.</summary>
    void SetCanSkip(bool canSkip);

    /// <summary>Applies localized message log labels.</summary>
    void SetLabels(MessageLogLabels labels);
}
