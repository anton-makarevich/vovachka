using Sanet.Quest.Core;

namespace Sanet.Quest.Rules;

/// <summary>Describes which interactions a rule applies to.</summary>
public sealed record RuleMatch(
    SceneId? Scene = null,
    HotspotId? Hotspot = null,
    ActorId? Actor = null,
    ItemId? InventoryItem = null,
    VerbId? Verb = null,
    ItemId? Tool = null,
    bool IncludeDescendants = false)
{
    /// <summary>Creates a rule match for a hotspot, verb and optional tool.</summary>
    public static RuleMatch ForHotspot(HotspotId hotspot, VerbId? verb = null, ItemId? tool = null) =>
        new(Hotspot: hotspot, Verb: verb, Tool: tool);

    /// <summary>Creates a rule match for an actor, verb and optional tool.</summary>
    public static RuleMatch ForActor(ActorId actor, VerbId? verb = null, ItemId? tool = null) =>
        new(Actor: actor, Verb: verb, Tool: tool);

    /// <summary>Creates a rule match for an inventory item and verb or tool.</summary>
    public static RuleMatch ForInventoryItem(ItemId item, VerbId? verb = null, ItemId? tool = null) =>
        new(InventoryItem: item, Verb: verb, Tool: tool);

    /// <summary>Creates a scene-scoped rule match with optional verb and tool.</summary>
    public static RuleMatch ForScene(SceneId scene, VerbId? verb = null, ItemId? tool = null) =>
        new(Scene: scene, Verb: verb, Tool: tool);

    /// <summary>Creates a world-default rule match.</summary>
    public static RuleMatch WorldDefault() => new();
}
