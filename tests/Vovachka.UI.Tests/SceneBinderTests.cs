using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class SceneBinderTests
{
    [Fact]
    public void Attach_ProjectsSceneBackgroundHotspotsHeroAndCursor()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        IReadOnlyList<HotspotVisualState>? hotspots = null;
        HeroVisualState? hero = null;
        visual.When(target => target.SetHotspots(Arg.Any<IReadOnlyList<HotspotVisualState>>()))
            .Do(call => hotspots = call.Arg<IReadOnlyList<HotspotVisualState>>());
        visual.When(target => target.SetHero(Arg.Any<HeroVisualState>()))
            .Do(call => hero = call.Arg<HeroVisualState>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);

        sut.Attach();

        visual.Received(1).SetSceneHeader(
            Scenes.HomeHall.Value,
            "loc:scene.home.hall.name",
            Assets.HallwayBackground);
        visual.Received(1).SetSceneExtent(800, 600);
        hotspots.ShouldNotBeNull();
        hotspots.ShouldContain(item => item.Id == Hotspots.HallWardrobe.Value);
        hero.ShouldNotBeNull();
        hero.Position.ShouldBe(new SceneCoordinate(400, 300));
        hero.FacingKey.ShouldBe("up");
        hero.AnimationKey.ShouldBe("actor.hero.idle.up");
        hero.IsVisible.ShouldBeTrue();
        visual.Received(1).SetCursorFeedback(Arg.Is<CursorFeedback>(feedback =>
            feedback.CursorKey == Assets.WalkCursor &&
            feedback.ActiveVerbName == "loc:verb.walk" &&
            !feedback.HasActiveTool));
        visual.Received(1).SetInputEnabled(true);
    }

    [Fact]
    public void VmChanges_WhenVerbAndHotspotStateChange_UpdateVisuals()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        IReadOnlyList<HotspotVisualState>? hotspots = null;
        visual.When(target => target.SetHotspots(Arg.Any<IReadOnlyList<HotspotVisualState>>()))
            .Do(call => hotspots = call.Arg<IReadOnlyList<HotspotVisualState>>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();

        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);

        visual.Received().SetCursorFeedback(Arg.Is<CursorFeedback>(feedback =>
            feedback.CursorKey == Assets.UseCursor &&
            feedback.ActiveVerbName == "loc:verb.use"));
        hotspots.ShouldNotBeNull();
        hotspots.ShouldContain(item =>
            item.Id == Hotspots.HallWardrobeInterior.Value &&
            item.IsClickable);
    }

    [Fact]
    public void HeroMovement_UpdatesHeroVisualState()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        HeroVisualState? hero = null;
        visual.When(target => target.SetHero(Arg.Any<HeroVisualState>()))
            .Do(call => hero = call.Arg<HeroVisualState>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();

        sut.WalkTo(new SceneCoordinate(600, 320));

        hero.ShouldNotBeNull();
        hero.IsMoving.ShouldBeTrue();
        hero.AnimationKey.ShouldBe("actor.hero.walk.right");
        game.Update(TimeSpan.FromSeconds(5));
        hero.Position.ShouldBe(new SceneCoordinate(600, 320));
        hero.IsMoving.ShouldBeFalse();
        hero.AnimationKey.ShouldBe("actor.hero.idle.right");
    }

    [Fact]
    public void VisualHotspotClick_WithUseVerb_InvokesHotspotCommand()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Use);

        visual.HotspotClicked += Raise.Event<Action<string>>(Hotspots.HallWardrobe.Value);

        game.Session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);
    }

    [Fact]
    public void VisualSceneClick_MapsViewportCoordinatesAndInvokesSceneHitTestCommand()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Use);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            new ScenePointer(120, 220, 800, 600));

        game.Session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);
    }

    [Fact]
    public void WalkToViewport_MapsToSceneSpaceAndIssuesWalkCommand()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();

        sut.WalkTo(new SceneCoordinate(600, 320));
        game.Update(TimeSpan.FromSeconds(5));

        game.Scene.HeroPosition.ShouldBe(new ScenePoint(600, 320));
    }

    [Fact]
    public void Detach_StopsViewUpdatesAndVisualInput()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        sut.Detach();
        visual.ClearReceivedCalls();

        game.Toolbar.SelectVerb(Verbs.Use);
        visual.HotspotClicked += Raise.Event<Action<string>>(Hotspots.HallWardrobe.Value);

        visual.DidNotReceive().SetCursorFeedback(Arg.Any<CursorFeedback>());
        game.Session.State.Flags.ShouldNotContain(Flags.HallWardrobeOpen);
    }

    [Fact]
    public void SaveLoadOpen_DisablesSceneInputUntilClosed()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        visual.ClearReceivedCalls();

        game.SaveLoad.Open();
        visual.Received().SetInputEnabled(false);

        game.SaveLoad.Close();
        visual.Received().SetInputEnabled(true);
    }
}
