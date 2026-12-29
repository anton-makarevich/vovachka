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
        TestUiFactory.TakeHallBag(game);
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
    public void Handle_WhileGameOverOpen_LocksHotkeysAndAllowsCancelingSaveLoad()
    {
        var game = TestUiFactory.CreateGame();
        game.Toolbar.SelectVerb(Verbs.Use);
        TestUiFactory.EndWithSuicide(game);
        var sut = new GameHotkeys(game);

        sut.Handle(GameHotkey.Walk).ShouldBeFalse();
        sut.Handle(GameHotkey.SaveLoad).ShouldBeFalse();
        sut.Handle(GameHotkey.Cancel).ShouldBeFalse();
        game.Toolbar.ActiveVerbId.ShouldBe(Verbs.Use);
        game.SaveLoad.IsOpen.ShouldBeFalse();

        game.GameOver.LoadCommand.Execute(null);
        game.SaveLoad.IsOpen.ShouldBeTrue();
        sut.Handle(GameHotkey.Walk).ShouldBeFalse();
        sut.Handle(GameHotkey.Use).ShouldBeFalse();
        sut.Handle(GameHotkey.Look).ShouldBeFalse();
        sut.Handle(GameHotkey.Inventory).ShouldBeFalse();
        sut.Handle(GameHotkey.Menu).ShouldBeFalse();
        sut.Handle(GameHotkey.SaveLoad).ShouldBeFalse();
        game.Toolbar.ActiveVerbId.ShouldBe(Verbs.Use);
        game.SaveLoad.IsOpen.ShouldBeTrue();
        sut.Handle(GameHotkey.Cancel).ShouldBeTrue();
        game.SaveLoad.IsOpen.ShouldBeFalse();
        game.GameOver.IsOpen.ShouldBeTrue();
        sut.Handle(GameHotkey.Cancel).ShouldBeFalse();
    }

    [Fact]
    public void Handle_InventoryHotkey_WhenBagNotAcquired_IsIgnored()
    {
        var game = TestUiFactory.CreateGame();
        var sut = new GameHotkeys(game);

        var handled = sut.Handle(GameHotkey.Inventory);

        handled.ShouldBeFalse();
        game.Inventory.IsOpen.ShouldBeFalse();
    }

    [Fact]
    public void Handle_WhileSettingsOpen_CancelClosesSettingsFirstAndOtherHotkeysAreIgnored()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallBag(game);
        var sut = new GameHotkeys(game);
        sut.Handle(GameHotkey.Menu).ShouldBeTrue();
        game.OpenSettingsCommand.Execute(null);
        game.Settings.IsOpen.ShouldBeTrue();
        var activeVerb = game.Toolbar.ActiveVerbId;

        sut.Handle(GameHotkey.Walk).ShouldBeFalse();
        sut.Handle(GameHotkey.Use).ShouldBeFalse();
        sut.Handle(GameHotkey.Look).ShouldBeFalse();
        sut.Handle(GameHotkey.QuickItem).ShouldBeFalse();
        sut.Handle(GameHotkey.Inventory).ShouldBeFalse();
        sut.Handle(GameHotkey.Menu).ShouldBeFalse();
        sut.Handle(GameHotkey.SaveLoad).ShouldBeFalse();
        sut.Handle(GameHotkey.ContinueDialogue).ShouldBeFalse();
        game.Toolbar.ActiveVerbId.ShouldBe(activeVerb);
        game.Inventory.IsOpen.ShouldBeFalse();
        game.SaveLoad.IsOpen.ShouldBeFalse();
        game.IsMenuOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();

        sut.Handle(GameHotkey.Cancel).ShouldBeTrue();
        game.Settings.IsOpen.ShouldBeFalse();
        game.IsMenuOpen.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeTrue();

        sut.Handle(GameHotkey.Cancel).ShouldBeTrue();
        game.IsMenuOpen.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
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
    public void Handle_QuickItemHotkey_RecallsStoredItemAndIsIgnoredWhenUnavailable()
    {
        var game = TestUiFactory.CreateGame();
        var sut = new GameHotkeys(game);

        sut.Handle(GameHotkey.QuickItem).ShouldBeFalse();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        game.Toolbar.SelectTool(Items.Letter);
        game.Toolbar.SelectVerb(Verbs.Look);
        sut.Handle(GameHotkey.QuickItem).ShouldBeTrue();

        game.Toolbar.ActiveToolId.ShouldBe(Items.Letter);
        game.Toolbar.ActiveVerbId.ShouldBeNull();
        game.Toolbar.QuickItemId.ShouldBe(Items.Letter);
    }

    [Fact]
    public void Handle_UnknownHotkey_ReturnsFalseWithoutChangingState()
    {
        var game = TestUiFactory.CreateGame();
        var sut = new GameHotkeys(game);

        var handled = sut.Handle((GameHotkey)(-1));

        handled.ShouldBeFalse();
        game.Inventory.IsOpen.ShouldBeFalse();
        game.IsMenuOpen.ShouldBeFalse();
        game.SaveLoad.IsOpen.ShouldBeFalse();
    }

    [Fact]
    public void Handle_ContinueDialogue_WhenNoDialogueActive_ReturnsFalse()
    {
        var game = TestUiFactory.CreateGame();
        var sut = new GameHotkeys(game);

        sut.Handle(GameHotkey.ContinueDialogue).ShouldBeFalse();
        game.Dialogue.IsActive.ShouldBeFalse();
    }

    [Fact]
    public void Handle_ContinueDialogue_ClosesActiveLetter()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        game.Toolbar.SelectVerb(Verbs.Look);
        game.Inventory.LookAtItem(Items.Letter);
        var sut = new GameHotkeys(game);

        sut.Handle(GameHotkey.ContinueDialogue).ShouldBeTrue();

        game.Dialogue.IsActive.ShouldBeFalse();
        game.Dialogue.Options.ShouldBeEmpty();
    }

    [Fact]
    public void Handle_SaveLoadWhenInventoryOrDialogueOpen_IsIgnored()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        var sut = new GameHotkeys(game);

        sut.Handle(GameHotkey.Inventory).ShouldBeTrue();
        sut.Handle(GameHotkey.SaveLoad).ShouldBeFalse();
        game.SaveLoad.IsOpen.ShouldBeFalse();
        game.Inventory.Close();

        game.Toolbar.SelectVerb(Verbs.Look);
        game.Inventory.LookAtItem(Items.Letter);
        game.Dialogue.IsActive.ShouldBeTrue();

        sut.Handle(GameHotkey.SaveLoad).ShouldBeFalse();
        game.SaveLoad.IsOpen.ShouldBeFalse();
    }
}
