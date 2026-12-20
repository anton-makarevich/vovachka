namespace Sanet.Quest;

/// <summary>Validates save snapshot version and world compatibility.</summary>
internal static class SaveGameValidator
{
    internal static SaveGameValidationError? Validate(QuestDefinition definition, SaveGame save)
    {
        if (save.FormatVersion != SaveGame.CurrentFormatVersion)
        {
            return new SaveGameValidationError(
                SaveGameErrorCode.UnsupportedFormatVersion,
                $"Unsupported save format version {save.FormatVersion}.");
        }

        if (!string.Equals(save.WorldId, definition.WorldId, StringComparison.Ordinal))
        {
            return new SaveGameValidationError(
                SaveGameErrorCode.WorldMismatch,
                $"Save world '{save.WorldId}' does not match world '{definition.WorldId}'.");
        }

        if (save.WorldVersion != definition.FormatVersion)
        {
            return new SaveGameValidationError(
                SaveGameErrorCode.UnsupportedWorldVersion,
                $"Unsupported world version {save.WorldVersion}; expected {definition.FormatVersion}.");
        }

        if (save.Hero is null)
        {
            return new SaveGameValidationError(
                SaveGameErrorCode.InvalidSnapshot,
                "Save snapshot does not contain hero state.");
        }

        if (definition.FindScene(save.Scene) is null)
        {
            return new SaveGameValidationError(
                SaveGameErrorCode.InvalidSnapshot,
                $"Save snapshot references unknown scene '{save.Scene}'.");
        }

        return null;
    }
}
