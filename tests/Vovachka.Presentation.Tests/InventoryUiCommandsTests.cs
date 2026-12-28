using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class InventoryUiCommandsTests
{
    private readonly GameViewModel _game = TestGameFactory.CreateCustomGameWithBag();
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
    public void ActivateItemByIdCommand_WithOwnedItemIdInSelectMode_SelectsItemAsToolAndShowsInfo()
    {
        GiveCoin();

        _sut.ActivateItemByIdCommand.Execute(PresentationTestWorld.Coin.Value);

        _game.Toolbar.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        _game.Inventory.ActiveToolId.ShouldBe(PresentationTestWorld.Coin);
        _game.Inventory.InfoItemName.ShouldBe("loc:text.test.coin.name");
    }

    [Fact]
    public void ActivateItemByIdCommand_InLookMode_ForwardsLookInteraction()
    {
        GiveCoin();
        _game.Inventory.LookMode();

        _sut.ActivateItemByIdCommand.Execute(PresentationTestWorld.Coin.Value);

        _game.MessageLog.Entries[0].Text.ShouldBe("loc:text.test.coin.look");
        _game.Toolbar.ActiveToolId.ShouldBeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ActivateItemByIdCommand_WithBlankId_IsDisabledAndDoesNotSelectTool(string? id)
    {
        GiveCoin();

        _sut.ActivateItemByIdCommand.CanExecute(id).ShouldBeFalse();
        _sut.ActivateItemByIdCommand.Execute(id);

        _game.Toolbar.ActiveToolId.ShouldBeNull();
    }

    [Fact]
    public void ActivateItemByIdCommand_WhenInventoryCannotInteract_IsDisabled()
    {
        GiveCoin();
        _sut.ActivateItemByIdCommand.CanExecute(PresentationTestWorld.Coin.Value).ShouldBeTrue();

        _game.Menu.Open();

        _sut.ActivateItemByIdCommand.CanExecute(PresentationTestWorld.Coin.Value).ShouldBeFalse();

        _game.Menu.Close();

        _sut.ActivateItemByIdCommand.CanExecute(PresentationTestWorld.Coin.Value).ShouldBeTrue();
    }

    private void GiveCoin()
    {
        _game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        _game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
    }
}
