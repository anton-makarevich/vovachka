using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Vovachka.Game.Content;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Rules;

namespace Sanet.Vovachka.Game;

internal sealed record VovachkaWorldContent(
    QuestDefinition Definition,
    IReadOnlyList<QuestRule> GlobalRules,
    IReadOnlyList<VovachkaChapterContent> ChapterContents)
{
    internal static VovachkaWorldContent Create()
    {
        var chapterContents = CreateChapterContents();
        var definition = new QuestDefinition
        {
            WorldId = VovachkaWorld.WorldId,
            FormatVersion = VovachkaWorld.WorldVersion,
            Chapters = Act1Chapters.Create(),
            Scenes = [.. chapterContents.SelectMany(chapter => chapter.Scenes)],
            Verbs = Act1Catalog.CreateVerbs(),
            Items = [.. Act1Catalog.CreateItems(), .. Act2Catalog.CreateItems(), .. Act3Catalog.CreateItems()],
            Actors = [.. chapterContents.SelectMany(chapter => chapter.Actors)],
            Rules = Act1Rules.Create(),
            Dialogues = [.. chapterContents.SelectMany(chapter => chapter.Dialogues)],
            Sequences = [.. chapterContents.SelectMany(chapter => chapter.Sequences)],
            Endings = [.. chapterContents.SelectMany(chapter => chapter.Endings)]
        };
        IReadOnlyList<QuestRule> globalRules =
        [
            .. Act1Rules.CreateGlobal(),
            .. Act2Rules.CreateGlobal(),
            .. Act3Rules.CreateGlobal()
        ];
        return new(definition, globalRules, chapterContents);
    }

    private static IReadOnlyList<VovachkaChapterContent> CreateChapterContents() =>
    [
        new(
            Chapters.Act1,
            Act1Scenes.Create(),
            Act1Rules.CreateAct1(),
            Act1Sequences.Create(),
            Act1Dialogues.Create(),
            Act1Catalog.CreateActors(),
            Act1Catalog.CreateEndings()),
        new(
            Chapters.Act2,
            Act2Scenes.Create(),
            Act2Rules.CreateAct2(),
            Act2Sequences.Create(),
            Act2Dialogues.Create(),
            Act2Catalog.CreateActors(),
            Act2Catalog.CreateEndings()),
        new(
            Chapters.Act3,
            Act3Scenes.Create(),
            Act3Rules.CreateAct3(),
            Act3Sequences.Create(),
            [],
            Act3Catalog.CreateActors(),
            Act3Catalog.CreateEndings())
    ];
}
