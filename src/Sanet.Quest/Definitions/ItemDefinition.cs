namespace Sanet.Quest;

/// <summary>Describes an inventory item.</summary>
public sealed record ItemDefinition(
    ItemId Id,
    TextKey Name,
    TextKey Description,
    string? IconKey = null,
    bool Stackable = false,
    TextKey? LookText = null,
    TextKey? UseText = null,
    IReadOnlyList<string>? Tags = null);
