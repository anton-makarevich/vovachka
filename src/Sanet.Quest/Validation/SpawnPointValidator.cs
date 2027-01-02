using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Validates scene spawn points.</summary>
internal static class SpawnPointValidator
{
    internal static void Validate(
        SceneDefinition scene,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        var spawnIds = new HashSet<SpawnId>();
        foreach (var spawn in scene.SpawnPoints)
        {
            var spawnOwner = spawn.Id.Value;
            ValidationHelpers.RequireIdentifier(spawnOwner, "spawn", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(spawnIds, spawn.Id, "spawn", errors, owner);
            WalkabilityValidationHelpers.RequireWalkable(scene, spawn.Position, $"spawn '{spawnOwner}'", errors, owner);

            if (!Enum.IsDefined(spawn.Facing))
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Spawn '{spawnOwner}' has an unknown facing.", owner);
            }

            if (spawn.EntryEdge is not null && !Enum.IsDefined(spawn.EntryEdge.Value))
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Spawn '{spawnOwner}' has an unknown entry edge.", owner);
            }

            QuestConditionValidator.ValidateList(spawn.Conditions, definition, errors, $"{owner}/{spawnOwner}");
        }
    }
}
