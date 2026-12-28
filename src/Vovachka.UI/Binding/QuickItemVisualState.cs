namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual state of the quick-item shortcut tile.</summary>
public sealed record QuickItemVisualState(
    string? Id,
    string Name,
    string? IconKey,
    bool IsAvailable,
    bool IsSelected,
    string ToolTip);
