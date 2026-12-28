using Sanet.Quest.Runtime;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal static class DialogueEventProjector
{
    internal static void Process(DialogueViewModel dialogue, QuestEvent questEvent)
    {
        switch (questEvent)
        {
            case StartDialogueEvent start:
                dialogue.HandleStartDialogue(start.Dialogue);
                break;
            case ShowMessageEvent message when dialogue.IsActive:
                dialogue.HandleShowLine(
                    message.Text,
                    message.Speaker,
                    message.ContinueText,
                    message.Arguments,
                    message.CloseOnContinue);
                break;
            case ShowChoicesEvent choices when dialogue.IsActive:
                dialogue.HandleShowChoices(choices.Options);
                break;
            case DialogueEndedEvent ended when dialogue.IsActive && ended.Dialogue == dialogue.DialogueId:
                dialogue.HandleEndDialogue();
                break;
            case EndGameEvent when dialogue.IsActive:
                dialogue.HandleEndDialogue();
                break;
        }
    }
}
