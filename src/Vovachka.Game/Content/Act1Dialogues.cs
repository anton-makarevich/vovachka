using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act I letter dialogue.</summary>
internal static class Act1Dialogues
{
    internal static IReadOnlyList<DialogueDefinition> Create() =>
    [
        new DialogueDefinition(
            Dialogues.GrandfatherLetter,
            "page",
            [
                new SayNode(
                    "page",
                    Texts.DocumentGrandfatherLetter,
                    ContinueText: Texts.DocumentGrandfatherLetterClose,
                    CloseOnContinue: true)
            ])
    ];
}
