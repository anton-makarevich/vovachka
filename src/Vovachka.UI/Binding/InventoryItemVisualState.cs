namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual state of one inventory item row.</summary>
public sealed record InventoryItemVisualState(
    string Id,
    string Name,
    string Description,
    string? IconKey,
    int Count,
    bool IsActiveTool,
    bool Stackable);
