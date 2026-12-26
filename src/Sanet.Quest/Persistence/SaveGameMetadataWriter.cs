using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Creates the identity and navigation fields of a snapshot.</summary>
internal static class SaveGameMetadataWriter
{
    internal static SaveGame Create(QuestState state, DateTimeOffset savedAtUtc) => new()
    {
        FormatVersion = SaveGame.CurrentFormatVersion,
        WorldId = state.WorldId,
        WorldVersion = state.WorldVersion,
        SavedAtUtc = savedAtUtc,
        Chapter = state.Chapter,
        Scene = state.CurrentScene,
        Spawn = state.CurrentSpawn,
        Hero = SaveActorMapper.ToSave(state.Hero, state.HeroState),
        Score = state.Score,
        Ending = state.Ending
    };
}
