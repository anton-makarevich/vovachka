namespace Sanet.Vovachka.Game.Persistence;

/// <summary>Outcome of attempting to load a save slot into the quest facade.</summary>
public enum QuestLoadResult
{
    /// <summary>The save existed, validated, and replaced the active session.</summary>
    Loaded,

    /// <summary>No save slot with the requested identifier exists.</summary>
    Missing,

    /// <summary>The save exists but failed snapshot validation or restore.</summary>
    Failed,

    /// <summary>
    /// The load completed after the facade session had already been replaced by a newer
    /// operation, so it was discarded.
    /// </summary>
    Superseded
}
