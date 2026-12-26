using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act I and Act II chapter definitions.</summary>
internal static class Act1Chapters
{
    internal static IReadOnlyList<ChapterDefinition> Create() =>
    [
        new ChapterDefinition(
            Chapters.Act1,
            Scenes.HomeHall,
            NextChapter: Chapters.Act2,
            StartSpawn: Spawns.HomeHallStart,
            StartEffects: [new StartDialogue(Dialogues.GrandfatherLetter)],
            AmbienceCue: AudioCues.MusicHall),
        new ChapterDefinition(
            Chapters.Act2,
            Scenes.Street,
            StartSpawn: Spawns.StreetFromHall,
            AmbienceCue: AudioCues.MusicStreet)
    ];
}
