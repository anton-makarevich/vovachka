using Sanet.Quest.Core;

namespace Sanet.Quest.Rules;

/// <summary>Target of an interaction request.</summary>
/// <remarks>
/// Intentionally uses public nested records as a closed discriminated union for interaction
/// target variants. This is an explicit exception to the one-public-type-per-file convention:
/// the nested variants are part of this single union and are referenced through
/// <see cref="InteractionTarget"/>.
/// </remarks>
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
