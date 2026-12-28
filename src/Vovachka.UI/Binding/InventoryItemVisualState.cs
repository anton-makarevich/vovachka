namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual state of one inventory grid item.</summary>
public sealed record InventoryItemVisualState(
    string Id,
    string Name,
    string? IconKey,
    int Count,
    bool IsActiveTool);
