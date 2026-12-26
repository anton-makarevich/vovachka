using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class InventoryUiCommandsTests
{
    private readonly GameViewModel _game = TestGameFactory.CreateCustomGame();
    private readonly InventoryUiCommands _sut;

    public InventoryUiCommandsTests()
    {
        _sut = new InventoryUiCommands(_game.Inventory);
    }

    [Fact]
    public void Constructor_WithNullInventory_ThrowsArgumentNullException()
    {
        Should.Throw<ArgumentNullException>(() => new InventoryUiCommands(null!));
    }

    [Fact]
    public void SelectItemByIdCommand_WithOwnedItemId_SelectsItemAsActiveTool()
    {
        GiveCoin();

        _sut.SelectItemByIdCommand.Execute(PresentationTestWorld.Coin.Value);

        _game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        _game.Inventory.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SelectItemByIdCommand_WithBlankId_IsDisabledAndDoesNotSelectTool(string? id)
    {
        GiveCoin();

        _sut.SelectItemByIdCommand.CanExecute(id).ShouldBeFalse();
        _sut.SelectItemByIdCommand.Execute(id);

        _game.Toolbar.ActiveToolId.ShouldBeNull();
    }

    [Fact]
    public void InteractItemByIdCommand_WithOwnedItemId_ForwardsInteractionToInventory()
    {
        GiveCoin();
        _game.Toolbar.SelectVerb(PresentationTestWorld.Look);

        _sut.InteractItemByIdCommand.Execute(PresentationTestWorld.Coin.Value);

        _game.MessageLog.Entries[0].Text.ShouldBe("loc:text.test.coin.look");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void InteractItemByIdCommand_WithBlankId_IsDisabled(string? id)
    {
        GiveCoin();

        _sut.InteractItemByIdCommand.CanExecute(id).ShouldBeFalse();
    }

    [Fact]
    public void InteractItemByIdCommand_WhenInventoryCannotInteract_IsDisabled()
    {
        GiveCoin();
        _sut.InteractItemByIdCommand.CanExecute(PresentationTestWorld.Coin.Value).ShouldBeTrue();

        _game.Menu.Open();

        _sut.InteractItemByIdCommand.CanExecute(PresentationTestWorld.Coin.Value).ShouldBeFalse();

        _game.Menu.Close();

        _sut.InteractItemByIdCommand.CanExecute(PresentationTestWorld.Coin.Value).ShouldBeTrue();
    }

    private void GiveCoin()
    {
        _game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        _game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
    }
}
