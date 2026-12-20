namespace Sanet.Vovachka.UI.Binding;

/// <summary>Current cursor asset key and active verb/tool feedback.</summary>
public sealed record CursorFeedback(
    string? CursorKey,
    string? ActiveVerbName,
    string? ActiveToolName,
    bool HasActiveTool);
