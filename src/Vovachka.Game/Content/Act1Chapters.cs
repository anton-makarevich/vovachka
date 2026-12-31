using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act I, Act II and Act III chapter definitions.</summary>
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
            NextChapter: Chapters.Act3,
            StartSpawn: Spawns.StreetFromHall,
            AmbienceCue: AudioCues.MusicStreet),
        new ChapterDefinition(
            Chapters.Act3,
            Scenes.Village,
            StartEffects: [new StartSequence(Sequences.Act3Arrival)],
            StartSpawn: Spawns.VillageFromBus,
            AmbienceCue: AudioCues.MusicVillage)
    ];
}
