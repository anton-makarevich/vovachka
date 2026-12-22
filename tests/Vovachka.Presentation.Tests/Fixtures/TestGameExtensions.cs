using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests.Fixtures;

internal static class TestGameExtensions
{
    internal static void StartLetterDialogue(this GameViewModel game)
    {
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.DialogueChest);
    }
}
