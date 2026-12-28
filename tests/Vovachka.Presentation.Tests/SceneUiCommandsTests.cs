using Sanet.Quest.Core;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class SceneUiCommandsTests
{
    private readonly GameViewModel _game = TestGameFactory.CreateCustomGameWithBag();
    private readonly SceneUiCommands _sut;

    public SceneUiCommandsTests()
    {
        _sut = new SceneUiCommands(_game.Scene);
    }

    [Fact]
    public void Constructor_WithNullScene_ThrowsArgumentNullException()
    {
        Should.Throw<ArgumentNullException>(() => new SceneUiCommands(null!));
    }

    [Fact]
    public void ClickSceneCoordinateCommand_OnHotspot_ForwardsScenePointToSceneViewModel()
    {
        _game.Toolbar.SelectVerb(PresentationTestWorld.Look);

        _sut.ClickSceneCoordinateCommand.Execute(new SceneCoordinate(280, 280));

        _game.MessageLog.Entries[0].Text.ShouldBe("loc:text.test.lever.look");
    }

    [Fact]
    public void ClickSceneCoordinateCommand_CanExecute_DelegatesToSceneViewModel()
    {
        _sut.ClickSceneCoordinateCommand.CanExecute(new SceneCoordinate(700, 100)).ShouldBeTrue();

        _game.Inventory.Open();

        _sut.ClickSceneCoordinateCommand.CanExecute(new SceneCoordinate(700, 100)).ShouldBeFalse();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ClickHotspotByIdCommand_WithBlankId_IsDisabled(string? id)
    {
        _sut.ClickHotspotByIdCommand.CanExecute(id).ShouldBeFalse();
    }

    [Fact]
    public void ClickHotspotByIdCommand_WithHotspotId_ForwardsToSceneViewModel()
    {
        _game.Toolbar.SelectVerb(PresentationTestWorld.Look);

        _sut.ClickHotspotByIdCommand.Execute(PresentationTestWorld.Lever.Value);

        _game.MessageLog.Entries[0].Text.ShouldBe("loc:text.test.lever.look");
    }

    [Fact]
    public void ClickHotspotByIdCommand_CanExecute_DelegatesToSceneViewModel()
    {
        _sut.ClickHotspotByIdCommand.CanExecute(PresentationTestWorld.Lever.Value).ShouldBeTrue();

        _game.Inventory.Open();

        _sut.ClickHotspotByIdCommand.CanExecute(PresentationTestWorld.Lever.Value).ShouldBeFalse();
    }

    [Fact]
    public void WalkToCoordinateCommand_OnEmptyGround_ForwardsScenePointToSceneViewModel()
    {
        _game.Toolbar.SelectVerb(PresentationTestWorld.Walk);

        _sut.WalkToCoordinateCommand.Execute(new SceneCoordinate(700, 100));

        _game.Session.State.HeroState.MovementTarget.ShouldBe(new ScenePoint(700, 100));
    }

    [Fact]
    public void WalkToCoordinateCommand_CanExecute_DelegatesToSceneViewModel()
    {
        _sut.WalkToCoordinateCommand.CanExecute(new SceneCoordinate(700, 100)).ShouldBeTrue();

        _game.Inventory.Open();

        _sut.WalkToCoordinateCommand.CanExecute(new SceneCoordinate(700, 100)).ShouldBeFalse();
    }
}
