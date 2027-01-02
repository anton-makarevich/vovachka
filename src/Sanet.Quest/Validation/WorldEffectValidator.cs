using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Validation;

/// <summary>Validates world and actor effects.</summary>
internal static class WorldEffectValidator
{
    internal static bool Validate(
        IQuestEffect effect,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        switch (effect)
        {
            case ShowHotspot hotspot:
                EffectValidationHelpers.RequireHotspot(hotspot.Hotspot, definition, errors, owner);
                return true;
            case HideHotspot hotspot:
                EffectValidationHelpers.RequireHotspot(hotspot.Hotspot, definition, errors, owner);
                return true;
            case EnableHotspot hotspot:
                EffectValidationHelpers.RequireHotspot(hotspot.Hotspot, definition, errors, owner);
                return true;
            case DisableHotspot hotspot:
                EffectValidationHelpers.RequireHotspot(hotspot.Hotspot, definition, errors, owner);
                return true;
            case SetActorVisible actor:
                EffectValidationHelpers.RequireActor(actor.Actor, definition, errors, owner);
                return true;
            case SetActorActing actor:
                EffectValidationHelpers.RequireActor(actor.Actor, definition, errors, owner);
                return true;
            case MoveActor actor:
                ValidateMoveActor(actor, definition, errors, owner);
                return true;
            case PlaceActor place:
                ValidatePlaceActor(place, definition, errors, owner);
                return true;
            default:
                return false;
        }
    }

    private static void ValidatePlaceActor(
        PlaceActor place,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireActor(place.Actor, definition, errors, owner);
        if (place.EntryEdge is not null && !Enum.IsDefined(place.EntryEdge.Value))
        {
            EffectValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: unknown entry edge.", owner);
        }

        var scene = definition.FindScene(place.Scene);
        if (scene is null)
        {
            EffectValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown scene '{place.Scene}'.", owner);
            return;
        }

        WalkabilityValidationHelpers.RequireWalkable(scene, place.Point, "PlaceActor point", errors, owner);
    }

    private static void ValidateMoveActor(
        MoveActor move,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireActor(move.Actor, definition, errors, owner);
        var actorDefinition = definition.FindActor(move.Actor);
        if (actorDefinition is null)
        {
            return;
        }

        WalkabilityValidationHelpers.RequireActorTargetWalkable(
            definition,
            actorDefinition,
            move.Target,
            errors,
            owner);
    }
}
