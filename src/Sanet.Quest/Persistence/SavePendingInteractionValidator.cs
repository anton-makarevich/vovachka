using Sanet.Quest.Definitions;

namespace Sanet.Quest.Persistence;

/// <summary>Validates a pending walk-then-act interaction in a save snapshot.</summary>
internal static class SavePendingInteractionValidator
{
    internal static SaveGameValidationError? Validate(
        SavePendingInteraction? pending,
        QuestDefinition definition)
    {
        if (pending is null)
        {
            return null;
        }

        if (pending.RuleId is null && pending.ConnectionId is null)
        {
            return Invalid("Save snapshot pending interaction has no rule or connection reference.");
        }

        if (pending.RuleId is not null && pending.ConnectionId is not null)
        {
            return Invalid("Save snapshot pending interaction references both a rule and a connection.");
        }

        if (pending.RuleId is not null && definition.FindRule(pending.RuleId.Value) is null)
        {
            return Invalid($"Save snapshot pending interaction references unknown rule '{pending.RuleId.Value}'.");
        }

        if (pending.ConnectionId is not null && definition.FindConnection(pending.ConnectionId.Value) is null)
        {
            return Invalid($"Save snapshot pending interaction references unknown connection '{pending.ConnectionId.Value}'.");
        }

        return null;
    }

    private static SaveGameValidationError Invalid(string message) =>
        new(SaveGameErrorCode.InvalidSnapshot, message);
}
