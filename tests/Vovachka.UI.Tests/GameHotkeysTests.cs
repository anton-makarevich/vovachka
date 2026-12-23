using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.UI.Input;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class GameHotkeysTests
{
    [Fact]
    public void Handle_VerbHotkeys_SelectCorrespondingVerbs()
    {
        var game = TestUiFactory.CreateGame();
        var sut = new GameHotkeys(game);

        sut.Handle(GameHotkey.Use).ShouldBeTrue();
        game.Toolbar.ActiveVerbId.ShouldBe(Verbs.Use);
        sut.Handle(GameHotkey.Look).ShouldBeTrue();
        game.Toolbar.ActiveVerbId.ShouldBe(Verbs.Look);
        sut.Handle(GameHotkey.Walk).ShouldBeTrue();
        game.Toolbar.ActiveVerbId.ShouldBe(Verbs.Walk);
    }

    [Fact]
    public void Handle_InventoryMenuAndSaveHotkeys_ToggleOverlaysAndCancelClosesTopmost()
    {
        var game = TestUiFactory.CreateGame();
        var sut = new GameHotkeys(game);

        sut.Handle(GameHotkey.Inventory).ShouldBeTrue();
        game.Inventory.IsOpen.ShouldBeTrue();
        sut.Handle(GameHotkey.Cancel).ShouldBeTrue();
        game.Inventory.IsOpen.ShouldBeFalse();

        sut.Handle(GameHotkey.Menu).ShouldBeTrue();
        game.IsMenuOpen.ShouldBeTrue();
        sut.Handle(GameHotkey.Cancel).ShouldBeTrue();
        game.IsMenuOpen.ShouldBeFalse();

        sut.Handle(GameHotkey.SaveLoad).ShouldBeTrue();
        game.SaveLoad.IsOpen.ShouldBeTrue();
        sut.Handle(GameHotkey.Cancel).ShouldBeTrue();
        game.SaveLoad.IsOpen.ShouldBeFalse();

        sut.Handle(GameHotkey.Cancel).ShouldBeFalse();
    }

    [Fact]
    public void Handle_MenuWhenSaveLoadOpen_IsIgnoredAndSaveLoadClosesFirst()
    {
        var game = TestUiFactory.CreateGame();
        var sut = new GameHotkeys(game);

        sut.Handle(GameHotkey.SaveLoad).ShouldBeTrue();
        game.SaveLoad.IsOpen.ShouldBeTrue();
        sut.Handle(GameHotkey.Menu).ShouldBeFalse();
        game.IsMenuOpen.ShouldBeFalse();
        game.SaveLoad.IsOpen.ShouldBeTrue();

        sut.Handle(GameHotkey.Cancel).ShouldBeTrue();
        game.SaveLoad.IsOpen.ShouldBeFalse();
        sut.Handle(GameHotkey.Menu).ShouldBeTrue();
        game.IsMenuOpen.ShouldBeTrue();
    }

    [Fact]
    public void Handle_SaveLoadWhenMenuOpen_ClosesMenuAndKeepsOverlaysExclusive()
    {
        var game = TestUiFactory.CreateGame();
        var sut = new GameHotkeys(game);

        sut.Handle(GameHotkey.Menu).ShouldBeTrue();
        game.IsMenuOpen.ShouldBeTrue();
        sut.Handle(GameHotkey.SaveLoad).ShouldBeTrue();

        game.IsMenuOpen.ShouldBeFalse();
        game.SaveLoad.IsOpen.ShouldBeTrue();
    }

    [Fact]
    public void Handle_MessageAndDialogueHotkeys_InvokeBoundCommands()
    {
        var game = TestUiFactory.CreateGame();
        game.Toolbar.SelectVerb(Verbs.Look);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        var sut = new GameHotkeys(game);

        sut.Handle(GameHotkey.SkipMessage).ShouldBeTrue();

        game.MessageLog.HasMessage.ShouldBeFalse();
        sut.Handle(GameHotkey.AdvanceMessage).ShouldBeFalse();
    }

    [Fact]
    public void Handle_ContinueDialogue_AdvancesActiveLine()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        game.Toolbar.SelectVerb(Verbs.Look);
        game.Inventory.InteractWithItem(Items.Letter);
        var sut = new GameHotkeys(game);

        sut.Handle(GameHotkey.ContinueDialogue).ShouldBeTrue();

        game.Dialogue.Options.Count.ShouldBeGreaterThan(0);
    }

    [Fact]
    public void Handle_SaveLoadWhenInventoryOrDialogueOpen_IsIgnored()
    {
        var game = TestUiFactory.CreateGame();
        var sut = new GameHotkeys(game);

        sut.Handle(GameHotkey.Inventory).ShouldBeTrue();
        sut.Handle(GameHotkey.SaveLoad).ShouldBeFalse();
        game.SaveLoad.IsOpen.ShouldBeFalse();
        game.Inventory.Close();

        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        game.Toolbar.SelectVerb(Verbs.Look);
        game.Inventory.InteractWithItem(Items.Letter);
        game.Dialogue.IsActive.ShouldBeTrue();

        sut.Handle(GameHotkey.SaveLoad).ShouldBeFalse();
        game.SaveLoad.IsOpen.ShouldBeFalse();
    }
}
