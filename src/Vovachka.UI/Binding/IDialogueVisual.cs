namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual surface for the dialogue overlay.</summary>
public interface IDialogueVisual
{
    /// <summary>Raised when the continue button is clicked.</summary>
    event Action? ContinueClicked;

    /// <summary>Raised when a dialogue option is clicked.</summary>
    event Action<string>? OptionClicked;

    /// <summary>Applies whether the dialogue overlay is visible.</summary>
    void SetVisible(bool visible);

    /// <summary>Applies the current line and speaker.</summary>
    void SetLine(string? speaker, string? text);

    /// <summary>Applies the available choices.</summary>
    void SetOptions(IReadOnlyList<DialogueOptionVisualState> options);

    /// <summary>Applies whether choices are currently displayed.</summary>
    void SetHasChoices(bool hasChoices);

    /// <summary>Applies whether the continue action is enabled.</summary>
    void SetCanContinue(bool canContinue);

    /// <summary>Applies the localized continue label.</summary>
    void SetContinueLabel(string label);

    /// <summary>Applies whether the continue action closes a read-only message instead of advancing.</summary>
    void SetContinueClose(bool isClose);
}
