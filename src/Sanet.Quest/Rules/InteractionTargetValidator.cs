using Sanet.Quest.Definitions;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;

namespace Sanet.Quest.Rules;

/// <summary>Validates interaction request targets before rule resolution.</summary>
internal static class InteractionTargetValidator
{
    internal static string? Validate(
        QuestSession session,
        InteractionRequest request,
        out HotspotDefinition? hotspot,
        out ActorDefinition? actorDefinition,
        out ActorState? actorState)
    {
        hotspot = null;
        actorDefinition = null;
        actorState = null;
        return request.Target switch
        {
            InteractionTarget.Hotspot hotspotTarget => ValidateHotspot(session, hotspotTarget, out hotspot),
            InteractionTarget.Scene sceneTarget => ValidateScenePoint(session.Definition, session.State, sceneTarget),
            InteractionTarget.Actor actorTarget => ValidateActor(session, actorTarget, out actorDefinition, out actorState),
            InteractionTarget.InventoryItem itemTarget => ValidateInventoryItem(session, itemTarget),
            _ => "unknown target"
        };
    }

    private static string? ValidateHotspot(
        QuestSession session,
        InteractionTarget.Hotspot target,
        out HotspotDefinition? hotspot)
    {
        hotspot = session.Definition.FindHotspot(target.Id);
        if (hotspot is null)
        {
            return "unknown hotspot";
        }

        if (hotspot.Scene != session.State.CurrentScene)
        {
            return "hotspot is not in the current scene";
        }

        if (!session.Actors.IsHotspotVisible(hotspot))
        {
            return "hotspot is hidden";
        }

        return session.Actors.IsHotspotEnabled(hotspot) ? null : "hotspot is disabled";
    }

    private static string? ValidateScenePoint(
        QuestDefinition definition,
        QuestState state,
        InteractionTarget.Scene target)
    {
        var scene = definition.FindScene(state.CurrentScene);
        return scene is not null && scene.Extent.Contains(target.Point) ? null : "scene point is out of bounds";
    }

    private static string? ValidateActor(
        QuestSession session,
        InteractionTarget.Actor target,
        out ActorDefinition? actorDefinition,
        out ActorState? actorState)
    {
        actorDefinition = session.Definition.FindActor(target.Id);
        actorState = null;
        if (actorDefinition is null || !session.State.Actors.TryGetValue(target.Id, out actorState))
        {
            return "unknown actor";
        }

        if (actorState.Scene != session.State.CurrentScene || !actorState.Visible)
        {
            return "actor is not present or visible";
        }

        return null;
    }

    private static string? ValidateInventoryItem(
        QuestSession session,
        InteractionTarget.InventoryItem target)
    {
        if (session.Definition.FindItem(target.Id) is null)
        {
            return "unknown inventory item";
        }

        return session.State.Inventory.Contains(target.Id) ? null : "inventory item is not owned";
    }
}
