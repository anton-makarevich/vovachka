namespace Sanet.Quest;

/// <summary>Target of an interaction request.</summary>
public abstract record InteractionTarget
{
    /// <summary>Targets a hotspot in the current scene.</summary>
    public sealed record Hotspot(HotspotId Id) : InteractionTarget;

    /// <summary>Targets a position in the current scene.</summary>
    public sealed record Scene(ScenePoint Point) : InteractionTarget;

    /// <summary>Targets an actor in the current scene.</summary>
    public sealed record Actor(ActorId Id) : InteractionTarget;

    /// <summary>Targets an inventory item.</summary>
    public sealed record InventoryItem(ItemId Id) : InteractionTarget;
}
