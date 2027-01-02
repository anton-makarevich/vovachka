using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Validates snapshot collections and referenced identifiers.</summary>
internal static class SaveSnapshotValueValidator
{
    private const double DistanceTolerance = 0.001;

    internal static SaveGameValidationError? ValidateFlags(IReadOnlyList<FlagId>? flags, string owner)
    {
        if (flags is null)
        {
            return Invalid($"{owner} flags collection is missing.");
        }

        foreach (var flag in flags)
        {
            if (string.IsNullOrWhiteSpace(flag.Value))
            {
                return Invalid($"{owner} contains an empty flag id.");
            }
        }

        return null;
    }

    internal static SaveGameValidationError? ValidateVariables(
        IReadOnlyDictionary<VariableId, int>? variables,
        string owner)
    {
        if (variables is null)
        {
            return Invalid($"{owner} variables collection is missing.");
        }

        foreach (var variable in variables)
        {
            if (string.IsNullOrWhiteSpace(variable.Key.Value))
            {
                return Invalid($"{owner} contains an empty variable id.");
            }
        }

        return null;
    }

    internal static SaveGameValidationError? ValidateInventory(
        IReadOnlyList<SaveInventoryItem>? inventory,
        QuestDefinition definition,
        string owner)
    {
        if (inventory is null)
        {
            return Invalid($"{owner} inventory collection is missing.");
        }

        var seenItems = new HashSet<ItemId>();
        foreach (var item in inventory)
        {
            if (item is null)
            {
                return Invalid($"{owner} inventory contains a null item.");
            }

            if (!seenItems.Add(item.Id))
            {
                return Invalid($"{owner} inventory contains duplicate item '{item.Id}'.");
            }

            if (definition.FindItem(item.Id) is null)
            {
                return Invalid($"{owner} inventory references unknown item '{item.Id}'.");
            }

            if (item.Count < 0)
            {
                return Invalid($"{owner} inventory contains a negative count for item '{item.Id}'.");
            }

            var variablesError = ValidateItemVariables(item, owner);
            if (variablesError is not null)
            {
                return variablesError;
            }
        }

        return null;
    }

    private static SaveGameValidationError? ValidateItemVariables(SaveInventoryItem item, string owner)
    {
        if (item.Variables is null)
        {
            return null;
        }

        foreach (var variable in item.Variables)
        {
            if (string.IsNullOrWhiteSpace(variable.Key.Value))
            {
                return Invalid($"{owner} inventory contains an empty variable id for item '{item.Id}'.");
            }
        }

        return null;
    }

    internal static SaveGameValidationError? ValidateQuickItem(
        ItemId? quickItemId,
        IReadOnlyList<SaveInventoryItem>? inventory,
        QuestDefinition definition,
        string owner)
    {
        if (quickItemId is null)
        {
            return null;
        }

        if (definition.FindItem(quickItemId.Value) is null)
        {
            return Invalid($"{owner} quick item references unknown item '{quickItemId}'.");
        }

        if (inventory is null ||
            !inventory.Any(item => item is not null && item.Id == quickItemId.Value && item.Count > 0))
        {
            return Invalid($"{owner} quick item '{quickItemId}' is not owned in inventory.");
        }

        return null;
    }

    internal static SaveGameValidationError? ValidateJournal(IReadOnlyList<TextKey>? journal, string owner)
    {
        if (journal is null)
        {
            return Invalid($"{owner} journal collection is missing.");
        }

        foreach (var entry in journal)
        {
            if (string.IsNullOrWhiteSpace(entry.Value))
            {
                return Invalid($"{owner} journal contains an empty text key.");
            }
        }

        return null;
    }

    internal static SaveGameValidationError? ValidateSceneList(
        IReadOnlyList<SceneId>? scenes,
        QuestDefinition definition,
        string owner)
    {
        if (scenes is null)
        {
            return Invalid($"{owner} visited scenes collection is missing.");
        }

        foreach (var scene in scenes)
        {
            if (definition.FindScene(scene) is null)
            {
                return Invalid($"{owner} references unknown visited scene '{scene}'.");
            }
        }

        return null;
    }

    internal static SaveGameValidationError? ValidateHotspotList(
        IReadOnlyList<HotspotId>? hotspots,
        QuestDefinition definition,
        string owner)
    {
        if (hotspots is null)
        {
            return Invalid($"{owner} visited hotspots collection is missing.");
        }

        foreach (var hotspot in hotspots)
        {
            if (definition.FindHotspot(hotspot) is null)
            {
                return Invalid($"{owner} references unknown visited hotspot '{hotspot}'.");
            }
        }

        return null;
    }

    internal static SaveGameValidationError? ValidateActors(
        IReadOnlyDictionary<ActorId, SaveActor>? actors,
        QuestDefinition definition,
        string owner)
    {
        if (actors is null)
        {
            return Invalid($"{owner} actors collection is missing.");
        }

        foreach (var entry in actors)
        {
            var error = ValidateActor(entry.Key, entry.Value, definition, owner);
            if (error is not null)
            {
                return error;
            }
        }

        return null;
    }

    internal static SaveGameValidationError? ValidateSceneRuntime(
        IReadOnlyDictionary<SceneId, SaveSceneRuntime>? scenes,
        QuestDefinition definition,
        string owner)
    {
        if (scenes is null)
        {
            return Invalid($"{owner} scene runtime collection is missing.");
        }

        foreach (var entry in scenes)
        {
            var error = ValidateSceneRuntime(entry.Key, entry.Value, definition, owner);
            if (error is not null)
            {
                return error;
            }
        }

        return null;
    }

    internal static SaveGameValidationError? ValidateActiveSequences(
        IReadOnlyList<SaveActiveSequence>? sequences,
        QuestDefinition definition,
        string owner)
    {
        if (sequences is null)
        {
            return Invalid($"{owner} active sequences collection is missing.");
        }

        foreach (var sequence in sequences)
        {
            var error = ValidateSequence(sequence, definition, owner);
            if (error is not null)
            {
                return error;
            }
        }

        return null;
    }

    internal static SaveGameValidationError? ValidateActor(
        ActorId actorId,
        SaveActor? actor,
        QuestDefinition definition,
        string owner)
    {
        if (definition.FindActor(actorId) is null)
        {
            return Invalid($"{owner} references unknown actor '{actorId}'.");
        }

        if (actor is null)
        {
            return Invalid($"{owner} contains a null actor state for '{actorId}'.");
        }

        if (actor.Actor != actorId)
        {
            return Invalid($"{owner} actor state id '{actor.Actor}' does not match key '{actorId}'.");
        }

        if (definition.FindScene(actor.Scene) is null)
        {
            return Invalid($"{owner} actor '{actorId}' references unknown scene '{actor.Scene}'.");
        }

        return ValidateActorState(actor, actorId, definition, owner);
    }

    internal static SaveGameValidationError? ValidateActorState(
        SaveActor actor,
        ActorId actorId,
        QuestDefinition definition,
        string owner)
    {
        if (!IsFinite(actor.Position))
        {
            return Invalid($"{owner} actor '{actorId}' has a non-finite position.");
        }

        if (actor.MovementTarget is not null && !IsFinite(actor.MovementTarget.Value))
        {
            return Invalid($"{owner} actor '{actorId}' has a non-finite movement target.");
        }

        var entryError = ValidateEntry(actor.Entry, $"{owner} actor '{actorId}' entry");
        if (entryError is not null)
        {
            return entryError;
        }

        var transitionError = ValidateTransitions(actor, actorId, definition, owner);
        if (transitionError is not null)
        {
            return transitionError;
        }

        return ValidatePursuit(
            actor.PursuitState,
            actorId,
            actor.Scene,
            actor.Position,
            definition,
            owner);
    }

    private static SaveGameValidationError? ValidateTransitions(
        SaveActor actor,
        ActorId actorId,
        QuestDefinition definition,
        string owner)
    {
        if (actor.SceneTransitions is null)
        {
            return Invalid($"{owner} actor '{actorId}' has a missing transition collection.");
        }

        SceneTransition? previous = null;
        foreach (var transition in actor.SceneTransitions)
        {
            var error = ValidateTransition(transition, actorId, definition, owner);
            if (error is not null)
            {
                return error;
            }

            if (previous is { } prior && prior.ToScene != transition.FromScene)
            {
                return Invalid($"{owner} actor '{actorId}' has a discontinuous transition history.");
            }

            previous = transition;
        }

        if (previous is not { } latest)
        {
            return actor.LastSceneTransition is null && actor.Entry is null
                ? null
                : Invalid($"{owner} actor '{actorId}' has transition or entry state without a transition record.");
        }

        if (actor.LastSceneTransition is not { } last ||
            last != latest ||
            actor.Entry is not { } entry ||
            entry != latest.Entry)
        {
            return Invalid($"{owner} actor '{actorId}' transition metadata does not match its transition history.");
        }

        return latest.ToScene != actor.Scene
            ? Invalid($"{owner} actor '{actorId}' transition history does not end in its current scene.")
            : null;
    }

    private static SaveGameValidationError? ValidateTransition(
        SceneTransition transition,
        ActorId actorId,
        QuestDefinition definition,
        string owner)
    {
        if (definition.FindScene(transition.FromScene) is null ||
            definition.FindScene(transition.ToScene) is null)
        {
            return Invalid($"{owner} actor '{actorId}' has a transition with an unknown scene.");
        }

        if (!IsFinite(transition.ExitPoint))
        {
            return Invalid($"{owner} actor '{actorId}' has a transition with a non-finite exit point.");
        }

        return ValidateEntry(transition.Entry, $"{owner} actor '{actorId}' transition entry");
    }

    private static SaveGameValidationError? ValidatePursuit(
        PursuitState? pursuit,
        ActorId actorId,
        SceneId actorScene,
        ScenePoint actorPosition,
        QuestDefinition definition,
        string owner)
    {
        if (pursuit is null)
        {
            return null;
        }

        var ownerError = ValidatePursuitOwner(pursuit, actorId, definition, owner, out var step);
        if (ownerError is not null)
        {
            return ownerError;
        }

        if (definition.FindActor(pursuit.Target) is null)
        {
            return Invalid($"{owner} actor '{actorId}' pursuit references unknown target actor '{pursuit.Target}'.");
        }

        return step!.Target != pursuit.Target
            ? Invalid($"{owner} actor '{actorId}' pursuit target does not match its owner step target.")
            : ValidatePursuitGeometry(pursuit, actorId, actorScene, actorPosition, definition, owner);
    }

    private static SaveGameValidationError? ValidatePursuitOwner(
        PursuitState pursuit,
        ActorId actorId,
        QuestDefinition definition,
        string owner,
        out PursueActorStep? step)
    {
        step = null;
        var sequence = definition.FindSequence(pursuit.OwnerSequence);
        if (sequence is null)
        {
            return Invalid($"{owner} actor '{actorId}' pursuit references unknown sequence '{pursuit.OwnerSequence}'.");
        }

        if (pursuit.Target == actorId)
        {
            return Invalid($"{owner} actor '{actorId}' pursuit cannot target itself.");
        }

        if (pursuit.OwnerStepIndex < 0 || pursuit.OwnerStepIndex >= sequence.Steps.Count)
        {
            return Invalid($"{owner} actor '{actorId}' pursuit has invalid step index {pursuit.OwnerStepIndex}.");
        }

        if (sequence.Steps[pursuit.OwnerStepIndex] is not PursueActorStep ownerStep ||
            ownerStep.Actor != actorId)
        {
            return Invalid($"{owner} actor '{actorId}' pursuit owner step is not a pursue step for that actor.");
        }

        step = ownerStep;
        return null;
    }

    private static SaveGameValidationError? ValidatePursuitGeometry(
        PursuitState pursuit,
        ActorId actorId,
        SceneId actorScene,
        ScenePoint actorPosition,
        QuestDefinition definition,
        string owner)
    {
        if (definition.FindScene(pursuit.TargetScene) is null ||
            definition.FindScene(pursuit.FromScene) is null)
        {
            return Invalid($"{owner} actor '{actorId}' pursuit references an unknown scene.");
        }

        if (pursuit.FromScene != actorScene)
        {
            return Invalid($"{owner} actor '{actorId}' pursuit originates in scene '{pursuit.FromScene}' but actor is in '{actorScene}'.");
        }

        if (pursuit.TargetScene == pursuit.FromScene)
        {
            return Invalid($"{owner} actor '{actorId}' pursuit target scene must differ from its origin scene.");
        }

        var entryError = ValidateEntry(
            pursuit.TargetEntry,
            $"{owner} actor '{actorId}' pursuit target entry");
        if (entryError is not null)
        {
            return entryError;
        }

        if (!IsFinite(pursuit.ExitPoint))
        {
            return Invalid($"{owner} actor '{actorId}' pursuit has a non-finite exit point.");
        }

        if (!double.IsFinite(pursuit.RemainingDistance) || pursuit.RemainingDistance < 0)
        {
            return Invalid($"{owner} actor '{actorId}' pursuit has an invalid remaining distance.");
        }

        return Math.Abs(pursuit.RemainingDistance - actorPosition.DistanceTo(pursuit.ExitPoint)) > DistanceTolerance
            ? Invalid($"{owner} actor '{actorId}' pursuit remaining distance does not match its position and exit point.")
            : null;
    }

    private static SaveGameValidationError? ValidateEntry(SceneEntry? entry, string owner)
    {
        if (entry is not { } value)
        {
            return null;
        }

        if (!Enum.IsDefined(value.Edge))
        {
            return Invalid($"{owner} has an unknown scene edge.");
        }

        return !IsFinite(value.Point)
            ? Invalid($"{owner} has a non-finite point.")
            : null;
    }

    private static bool IsFinite(ScenePoint point) =>
        double.IsFinite(point.X) && double.IsFinite(point.Y);

    private static SaveGameValidationError? ValidateSceneRuntime(
        SceneId sceneId,
        SaveSceneRuntime? scene,
        QuestDefinition definition,
        string owner)
    {
        if (definition.FindScene(sceneId) is null)
        {
            return Invalid($"{owner} references unknown scene runtime '{sceneId}'.");
        }

        if (scene is null)
        {
            return Invalid($"{owner} contains a null scene runtime for '{sceneId}'.");
        }

        if (scene.VisitCount < 0)
        {
            return Invalid($"{owner} scene runtime '{sceneId}' has a negative visit count.");
        }

        var hotspotError = ValidateHotspotRuntime(sceneId, scene.Hotspots, definition, owner);
        if (hotspotError is not null)
        {
            return hotspotError;
        }

        var propertyError = ValidateSceneProperties(sceneId, scene.Properties, owner);
        return propertyError ?? ValidateSceneSpritePositions(
            sceneId,
            scene.SpritePositions,
            definition,
            owner);
    }

    private static SaveGameValidationError? ValidateSceneSpritePositions(
        SceneId sceneId,
        IReadOnlyDictionary<string, ScenePoint>? positions,
        QuestDefinition definition,
        string owner)
    {
        if (positions is null)
        {
            return null;
        }

        foreach (var entry in positions)
        {
            if (string.IsNullOrWhiteSpace(entry.Key) ||
                !double.IsFinite(entry.Value.X) ||
                !double.IsFinite(entry.Value.Y))
            {
                return Invalid($"{owner} scene runtime '{sceneId}' has an invalid sprite position entry.");
            }

            if (!definition.HasSceneSprite(entry.Key))
            {
                return Invalid($"{owner} scene runtime '{sceneId}' references unknown sprite '{entry.Key}'.");
            }
        }

        return null;
    }

    private static SaveGameValidationError? ValidateHotspotRuntime(
        SceneId sceneId,
        IReadOnlyDictionary<HotspotId, SaveHotspotRuntime>? hotspots,
        QuestDefinition definition,
        string owner)
    {
        if (hotspots is null)
        {
            return null;
        }

        foreach (var entry in hotspots)
        {
            var hotspot = definition.FindHotspot(entry.Key);
            if (hotspot is null || hotspot.Scene != sceneId)
            {
                return Invalid($"{owner} scene runtime '{sceneId}' references unknown hotspot '{entry.Key}'.");
            }

            if (entry.Value is null)
            {
                return Invalid($"{owner} scene runtime '{sceneId}' has a null hotspot state for '{entry.Key}'.");
            }
        }

        return null;
    }

    private static SaveGameValidationError? ValidateSceneProperties(
        SceneId sceneId,
        IReadOnlyDictionary<string, string>? properties,
        string owner)
    {
        if (properties is null)
        {
            return null;
        }

        foreach (var entry in properties)
        {
            if (string.IsNullOrWhiteSpace(entry.Key) || entry.Value is null)
            {
                return Invalid($"{owner} scene runtime '{sceneId}' has an invalid property entry.");
            }
        }

        return null;
    }

    private static SaveGameValidationError? ValidateSequence(
        SaveActiveSequence? sequence,
        QuestDefinition definition,
        string owner)
    {
        if (sequence is null)
        {
            return Invalid($"{owner} active sequences collection contains a null entry.");
        }

        var sequenceDefinition = definition.FindSequence(sequence.Id);
        if (sequenceDefinition is null)
        {
            return Invalid($"{owner} references unknown active sequence '{sequence.Id}'.");
        }

        if (sequence.Scope != sequenceDefinition.Scope)
        {
            return Invalid($"{owner} active sequence '{sequence.Id}' has scope '{sequence.Scope}' but definition requires '{sequenceDefinition.Scope}'.");
        }

        if (sequence.OriginScene is not null && definition.FindScene(sequence.OriginScene.Value) is null)
        {
            return Invalid($"{owner} active sequence '{sequence.Id}' references unknown origin scene '{sequence.OriginScene.Value}'.");
        }

        if (sequence.StepIndex < 0 || sequence.StepIndex > sequenceDefinition.Steps.Count)
        {
            return Invalid($"{owner} active sequence '{sequence.Id}' has invalid step index {sequence.StepIndex}.");
        }

        return sequence.StepElapsed < TimeSpan.Zero
            ? Invalid($"{owner} active sequence '{sequence.Id}' has negative elapsed time.")
            : null;
    }

    private static SaveGameValidationError Invalid(string message) =>
        new(SaveGameErrorCode.InvalidSnapshot, message);
}
