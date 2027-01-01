using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;

namespace Sanet.Vovachka.Game;

internal sealed record VovachkaChapterContent(
    ChapterId Chapter,
    IReadOnlyList<SceneDefinition> Scenes,
    IReadOnlyList<QuestRule> Rules,
    IReadOnlyList<SequenceDefinition> Sequences,
    IReadOnlyList<DialogueDefinition> Dialogues,
    IReadOnlyList<ActorDefinition> Actors,
    IReadOnlyList<EndingDefinition> Endings);
