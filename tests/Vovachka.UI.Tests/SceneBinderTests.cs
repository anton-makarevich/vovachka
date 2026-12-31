using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class SceneBinderTests
{
    private static readonly SceneViewportLayout Viewport = SceneViewportProjection.Fit(
        UiStyles.SceneViewportWidth,
        UiStyles.SceneViewportHeight,
        UiStyles.SceneWidth,
        UiStyles.SceneHeight);

    [Fact]
    public void Attach_ProjectsSceneBackgroundHotspotsHeroAndCursor()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        IReadOnlyList<HotspotVisualState>? hotspots = null;
        IReadOnlyList<SceneSpriteVisualState>? sprites = null;
        HeroVisualState? hero = null;
        visual.When(target => target.SetHotspots(Arg.Any<IReadOnlyList<HotspotVisualState>>()))
            .Do(call => hotspots = call.Arg<IReadOnlyList<HotspotVisualState>>());
        visual.When(target => target.SetSceneSprites(Arg.Any<IReadOnlyList<SceneSpriteVisualState>>()))
            .Do(call => sprites = call.Arg<IReadOnlyList<SceneSpriteVisualState>>());
        visual.When(target => target.SetHero(Arg.Any<HeroVisualState>()))
            .Do(call => hero = call.Arg<HeroVisualState>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);

        sut.Attach();

        visual.Received(1).SetSceneHeader(
            Scenes.HomeHall.Value,
            "loc:scene.home.hall.name",
            Assets.HallwayBackground);
        visual.Received(1).SetSceneExtent(1100, 800);
        visual.Received(1).SetSceneLabels(Arg.Is<IReadOnlyList<SceneLabelVisualState>>(labels =>
            labels.Count == 0));
        hotspots.ShouldNotBeNull();
        hotspots.ShouldContain(item => item.Id == Hotspots.HallWardrobe.Value);
        sprites.ShouldNotBeNull();
        sprites.ShouldContain(sprite =>
            sprite.AssetKey == Assets.LetterIcon &&
            sprite.Position == new SceneCoordinate(672, 576) &&
            sprite.Width == 64 &&
            sprite.Height == 64);
        sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.HallWardrobeOpenOverlay);
        hero.ShouldNotBeNull();
        hero.Position.ShouldBe(new SceneCoordinate(588, 646));
        hero.FacingKey.ShouldBe("up");
        hero.AnimationKey.ShouldBe("actor.hero.idle");
        hero.FrameKeys.ShouldBe([Assets.HeroIdleFrame]);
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
        IReadOnlyList<SceneSpriteVisualState>? sprites = null;
        visual.When(target => target.SetHotspots(Arg.Any<IReadOnlyList<HotspotVisualState>>()))
            .Do(call => hotspots = call.Arg<IReadOnlyList<HotspotVisualState>>());
        visual.When(target => target.SetSceneSprites(Arg.Any<IReadOnlyList<SceneSpriteVisualState>>()))
            .Do(call => sprites = call.Arg<IReadOnlyList<SceneSpriteVisualState>>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();

        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        game.Update(TimeSpan.FromSeconds(5));

        visual.Received().SetCursorFeedback(Arg.Is<CursorFeedback>(feedback =>
            feedback.CursorKey == Assets.UseCursor &&
            feedback.ActiveVerbName == "loc:verb.use"));
        hotspots.ShouldNotBeNull();
        hotspots.ShouldContain(item =>
            item.Id == Hotspots.HallWardrobeInterior.Value &&
            item.IsClickable);
        sprites.ShouldNotBeNull();
        sprites.ShouldContain(sprite =>
            sprite.AssetKey == Assets.HallWardrobeOpenOverlay &&
            sprite.Position == new SceneCoordinate(384, 208) &&
            sprite.Width == 594 &&
            sprite.Height == 306);
        sprites.ShouldContain(sprite =>
            sprite.AssetKey == Assets.BagIcon &&
            sprite.Position == new SceneCoordinate(656, 448));

        game.Scene.ClickHotspot(Hotspots.HallWardrobeDoor);

        sprites.ShouldNotBeNull();
        sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.HallWardrobeOpenOverlay);
        sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.BagIcon);
    }

    [Fact]
    public void Attach_ProjectsOriginalVerbAndItemCursorKeys()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();

        game.Toolbar.SelectVerb(Verbs.Look);

        visual.Received().SetCursorFeedback(Arg.Is<CursorFeedback>(feedback =>
            feedback.CursorKey == Assets.LookCursor &&
            feedback.ActiveVerbName == "loc:verb.look" &&
            !feedback.HasActiveTool));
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

        sut.WalkTo(new SceneCoordinate(1000, 640));

        hero.ShouldNotBeNull();
        hero.IsMoving.ShouldBeTrue();
        hero.AnimationKey.ShouldBe("actor.hero.walk.right");
        hero.FrameKeys.ShouldBe(
        [
            Assets.HeroWalkRightFrame1,
            Assets.HeroWalkRightFrame2,
            Assets.HeroWalkRightFrame3,
            Assets.HeroWalkRightFrame4,
            Assets.HeroWalkRightFrame5
        ]);
        game.Update(TimeSpan.FromSeconds(5));
        hero.Position.ShouldBe(new SceneCoordinate(1000, 640));
        hero.IsMoving.ShouldBeFalse();
        hero.AnimationKey.ShouldBe("actor.hero.idle");
        hero.FrameKeys.ShouldBe([Assets.HeroIdleFrame]);
    }

    [Fact]
    public void Attach_WithVisibleActor_ProjectsActorVisualState()
    {
        var game = TestUiFactory.CreateGame();
        var policeman = game.Session.State.Actors[Actors.Policeman];
        policeman.Scene = Scenes.HomeHall;
        policeman.Position = new ScenePoint(600, 698);
        policeman.Facing = Facing.Right;
        policeman.Visible = true;
        policeman.MovementTarget = new ScenePoint(800, 698);
        game.Scene.RefreshFromSession();
        var visual = Substitute.For<ISceneVisual>();
        IReadOnlyList<SceneActorVisualState>? actors = null;
        visual.When(target => target.SetActors(Arg.Any<IReadOnlyList<SceneActorVisualState>>()))
            .Do(call => actors = call.Arg<IReadOnlyList<SceneActorVisualState>>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);

        sut.Attach();

        var actor = actors.ShouldNotBeNull().ShouldHaveSingleItem();
        actor.ActorKey.ShouldBe(Actors.Policeman.Value);
        actor.Position.ShouldBe(new SceneCoordinate(600, 698));
        actor.AnimationKey.ShouldBe("actor.policeman.walk.right");
        actor.FrameKeys.ShouldBe(
        [
            Assets.PolicemanFrame1,
            Assets.PolicemanFrame2,
            Assets.PolicemanFrame3,
            Assets.PolicemanFrame4,
            Assets.PolicemanFrame5
        ]);
        actor.FrameWidth.ShouldBe(140);
        actor.FrameHeight.ShouldBe(348);
        actor.FootAnchorRatio.ShouldBe(0.95);
        actor.IsMoving.ShouldBeTrue();
    }

    [Fact]
    public void Attach_WithAnimatedSprite_ProjectsFrameKeysAndDuration()
    {
        var game = TestUiFactory.CreateGame();
        game.Session.State.Chapter = Chapters.Act3;
        game.Session.State.CurrentScene = Scenes.BekishYard;
        game.Scene.RefreshFromSession();
        var visual = Substitute.For<ISceneVisual>();
        IReadOnlyList<SceneSpriteVisualState>? sprites = null;
        visual.When(target => target.SetSceneSprites(Arg.Any<IReadOnlyList<SceneSpriteVisualState>>()))
            .Do(call => sprites = call.Arg<IReadOnlyList<SceneSpriteVisualState>>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);

        sut.Attach();

        var smoke = sprites.ShouldNotBeNull().ShouldHaveSingleItem();
        smoke.AssetKey.ShouldBe(Assets.BekishYardSmoke1);
        smoke.FrameKeys.ShouldBe(
        [
            null,
            Assets.BekishYardSmoke1,
            Assets.BekishYardSmoke2,
            Assets.BekishYardSmoke3
        ]);
        smoke.FrameDuration.ShouldBe(TimeSpan.FromMilliseconds(250));
    }

    [Fact]
    public void ProgrammaticHotspotClick_WithUseVerb_InvokesHotspotCommand()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Use);

        sut.ClickHotspot(Hotspots.HallWardrobe.Value);
        game.Update(TimeSpan.FromSeconds(5));

        game.Session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);
    }

    [Fact]
    public void VisualSceneClick_OnWardrobeTopRail_OpensWardrobeOverDoor()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Use);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(600, 209));
        game.Update(TimeSpan.FromSeconds(5));

        game.Session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);
    }

    [Fact]
    public void VisualSceneClick_OnWardrobeCenter_HitTestsCutoutAndOpensWardrobe()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Use);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(600, 300));
        game.Update(TimeSpan.FromSeconds(5));

        game.Session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);
    }

    [Fact]
    public void VisualSceneClick_OnVisibleHeroOverFloorHotspot_TargetsHeroSelfLook()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Look);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(588, 600));

        game.MessageLog.Entries.First().TextKey.ShouldBe(Texts.SelfLook);
    }

    [Fact]
    public void HitTest_WardrobeCenterAndDoorSides_SeparateCutoutAndDoorHotspots()
    {
        var game = TestUiFactory.CreateGame();

        game.Scene.HitTestHotspot(new ScenePoint(600, 209)).ShouldBe(Hotspots.HallWardrobe);
        game.Scene.HitTestHotspot(new ScenePoint(600, 300)).ShouldBe(Hotspots.HallWardrobe);
        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.HitTestHotspot(new ScenePoint(400, 300)).ShouldBe(Hotspots.HallWardrobeDoor);
        game.Scene.HitTestHotspot(new ScenePoint(900, 300)).ShouldBe(Hotspots.HallWardrobeDoor);
        game.Scene.HitTestHotspot(new ScenePoint(600, 300)).ShouldBeNull();
        game.Scene.HitTestHotspot(new ScenePoint(700, 600)).ShouldBe(Hotspots.HallLetter);
    }

    [Fact]
    public void VisualSceneClick_OnOpenWardrobeDoorSides_ClosesWardrobe()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Use);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(600, 300));
        game.Update(TimeSpan.FromSeconds(5));
        game.Session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(400, 300));
        game.Session.State.Flags.ShouldNotContain(Flags.HallWardrobeOpen);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(600, 300));
        game.Update(TimeSpan.FromSeconds(5));
        game.Session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(900, 300));
        game.Session.State.Flags.ShouldNotContain(Flags.HallWardrobeOpen);
    }

    [Fact]
    public void VisualSceneClicks_OnWardrobeCutoutAndDoorSide_HitTestAndUpdateSprites()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        IReadOnlyList<SceneSpriteVisualState>? sprites = null;
        visual.When(target => target.SetSceneSprites(Arg.Any<IReadOnlyList<SceneSpriteVisualState>>()))
            .Do(call => sprites = call.Arg<IReadOnlyList<SceneSpriteVisualState>>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Use);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(600, 300));
        game.Update(TimeSpan.FromSeconds(5));

        game.Session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);
        sprites.ShouldNotBeNull();
        sprites.ShouldContain(sprite => sprite.AssetKey == Assets.HallWardrobeOpenOverlay);
        sprites.ShouldContain(sprite => sprite.AssetKey == Assets.BagIcon);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(688, 480));

        game.Session.State.Flags.ShouldContain(Flags.BagAcquired);
        sprites.ShouldNotBeNull();
        sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.BagIcon);
        sprites.ShouldContain(sprite => sprite.AssetKey == Assets.HallWardrobeOpenOverlay);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(400, 300));

        game.Session.State.Flags.ShouldNotContain(Flags.HallWardrobeOpen);
        sprites.ShouldNotBeNull();
        sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.HallWardrobeOpenOverlay);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(700, 600));
        game.Update(TimeSpan.FromSeconds(5));

        game.Session.State.Inventory.Contains(Items.Letter).ShouldBeTrue();
        sprites.ShouldNotBeNull();
        sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.LetterIcon);
    }

    [Fact]
    public void VisualSceneClick_OnLetterAfterWardrobeWorkflow_UsesHitTestingForOtherHotspots()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Use);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(600, 300));
        game.Update(TimeSpan.FromSeconds(5));
        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(688, 480));
        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(900, 300));
        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(700, 600));
        game.Update(TimeSpan.FromSeconds(5));

        game.Session.State.Inventory.Contains(Items.Letter).ShouldBeTrue();
    }

    [Fact]
    public void VisualSceneClick_FittedViewportRightEdge_HitsStreetExit()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Look);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(1000, 300));

        game.MessageLog.Entries[0].Text.ShouldBe("loc:hall.exit.street.look");
    }

    [Fact]
    public void VisualSceneClick_FittedViewportBottomEdge_HitsLivingExit()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Look);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(150, 780));

        game.MessageLog.Entries[0].Text.ShouldBe("loc:hall.exit.living.look");
    }

    [Fact]
    public void HitTest_OpenLivingDoorOverlap_SelectsDoorCloseOverExit()
    {
        var game = EnterLivingWithDoor(openDoor: true);

        game.Scene.HitTestHotspot(new ScenePoint(856, 280)).ShouldBe(Hotspots.LivingDoorClose);
        game.Scene.HitTestHotspot(new ScenePoint(1000, 480)).ShouldBe(Hotspots.LivingKey);
    }

    [Fact]
    public void HitTest_ClosedLivingDoorOverlap_SelectsExitHall()
    {
        var game = EnterLivingWithDoor(openDoor: false);

        game.Scene.HitTestHotspot(new ScenePoint(856, 280)).ShouldBe(Hotspots.LivingExitHall);
        game.Scene.HitTestHotspot(new ScenePoint(1000, 280)).ShouldBe(Hotspots.LivingDoor);
    }

    [Fact]
    public void VisualSceneClick_OnOpenLivingDoorOverlap_ClosesDoorInsteadOfExiting()
    {
        var game = EnterLivingWithDoor(openDoor: true);
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        game.Toolbar.SelectVerb(Verbs.Use);

        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(856, 280));

        game.Session.State.Flags.ShouldNotContain(Flags.LivingDoorOpen);
        game.Scene.CurrentSceneId.ShouldBe(Scenes.HomeLiving);
    }

    [Fact]
    public void WalkToViewport_MapsToSceneSpaceAndIssuesWalkCommand()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<ISceneVisual>();
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();

        sut.WalkTo(new SceneCoordinate(1000, 640));
        game.Update(TimeSpan.FromSeconds(5));

        game.Scene.HeroPosition.ShouldBe(new ScenePoint(1000, 640));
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
        visual.SceneClicked += Raise.Event<Action<ScenePointer>>(
            FitPointer(600, 300));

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

    [Fact]
    public void CursorFeedback_WhenHoveringToiletSeat_UsesPipeCursorAndOverlaysUseDefaultArrow()
    {
        var game = TestUiFactory.CreateGame();
        game.Session.State.Flags.Add(Flags.CorridorToiletOpen);
        game.Session.State.Flags.Add(Flags.BagAcquired);
        game.Execute(session => session.EnterScene(Scenes.HomeCorridor, Spawns.HomeCorridorFromHall));
        var visual = Substitute.For<ISceneVisual>();
        CursorFeedback? feedback = null;
        visual.When(target => target.SetCursorFeedback(Arg.Any<CursorFeedback>()))
            .Do(call => feedback = call.Arg<CursorFeedback>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);

        sut.Attach();
        var viewport = SceneViewportProjection.Fit(
            UiStyles.SceneViewportWidth,
            UiStyles.SceneViewportHeight,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);
        visual.ScenePointerMoved += Raise.Event<Action<ScenePointer>>(
            new ScenePointer(280, 417, viewport.Width, viewport.Height));

        feedback.ShouldNotBeNull();
        feedback.CursorKey.ShouldBe(Assets.PipeCursor);

        visual.ScenePointerMoved += Raise.Event<Action<ScenePointer>>(
            new ScenePointer(700, 700, viewport.Width, viewport.Height));
        feedback.CursorKey.ShouldBe(Assets.WalkCursor);

        visual.ScenePointerMoved += Raise.Event<Action<ScenePointer>>(
            new ScenePointer(280, 417, viewport.Width, viewport.Height));
        feedback.CursorKey.ShouldBe(Assets.PipeCursor);

        game.Inventory.OpenCommand.Execute(null);
        feedback.CursorKey.ShouldBe(Assets.UseCursor);
        game.Inventory.LookModeCommand.Execute(null);
        feedback.CursorKey.ShouldBe(Assets.LookCursor);
        game.Inventory.CloseCommand.Execute(null);
        feedback.CursorKey.ShouldBe(Assets.PipeCursor);

        game.OpenMenuCommand.Execute(null);
        feedback.CursorKey.ShouldBeNull();
        game.CloseMenuCommand.Execute(null);
        feedback.CursorKey.ShouldBe(Assets.PipeCursor);

        game.SaveLoad.Open();
        feedback.CursorKey.ShouldBeNull();
        game.SaveLoad.Close();
        feedback.CursorKey.ShouldBe(Assets.PipeCursor);

        visual.ScenePointerMoved += Raise.Event<Action<ScenePointer>>(
            new ScenePointer(viewport.Width + 20, 417, viewport.Width, viewport.Height));
        feedback.CursorKey.ShouldBeNull();
    }

    [Fact]
    public void CursorFeedback_WhenHeroCoversHotspot_UsesToolbarCursorInsteadOfHotspotCursor()
    {
        var game = TestUiFactory.CreateGame();
        game.Session.State.Flags.Add(Flags.CorridorToiletOpen);
        game.Session.State.Flags.Add(Flags.BagAcquired);
        game.Execute(session => session.EnterScene(Scenes.HomeCorridor, Spawns.HomeCorridorFromHall));
        game.Session.State.HeroState.Position = new ScenePoint(280, 417);
        game.Update(TimeSpan.Zero);
        game.Toolbar.SelectVerb(Verbs.Look);
        var visual = Substitute.For<ISceneVisual>();
        CursorFeedback? feedback = null;
        visual.When(target => target.SetCursorFeedback(Arg.Any<CursorFeedback>()))
            .Do(call => feedback = call.Arg<CursorFeedback>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);

        sut.Attach();
        var viewport = SceneViewportProjection.Fit(
            UiStyles.SceneViewportWidth,
            UiStyles.SceneViewportHeight,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);
        visual.ScenePointerMoved += Raise.Event<Action<ScenePointer>>(
            new ScenePointer(280, 417, viewport.Width, viewport.Height));

        game.Scene.HitTestHotspot(new ScenePoint(280, 417)).ShouldBe(Hotspots.CorridorToiletSeat);
        feedback.ShouldNotBeNull();
        feedback.CursorKey.ShouldBe(Assets.LookCursor);
    }

    [Fact]
    public void CursorFeedback_WhenHeroMovesUnderStationaryPointer_RefreshesCursor()
    {
        var game = TestUiFactory.CreateGame();
        game.Session.State.Flags.Add(Flags.CorridorToiletOpen);
        game.Session.State.Flags.Add(Flags.BagAcquired);
        game.Execute(session => session.EnterScene(Scenes.HomeCorridor, Spawns.HomeCorridorFromHall));
        game.Toolbar.SelectVerb(Verbs.Look);
        var visual = Substitute.For<ISceneVisual>();
        CursorFeedback? feedback = null;
        visual.When(target => target.SetCursorFeedback(Arg.Any<CursorFeedback>()))
            .Do(call => feedback = call.Arg<CursorFeedback>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);

        sut.Attach();
        var viewport = SceneViewportProjection.Fit(
            UiStyles.SceneViewportWidth,
            UiStyles.SceneViewportHeight,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);
        visual.ScenePointerMoved += Raise.Event<Action<ScenePointer>>(
            new ScenePointer(280, 417, viewport.Width, viewport.Height));
        feedback.ShouldNotBeNull();
        feedback.CursorKey.ShouldBe(Assets.PipeCursor);

        game.Session.State.HeroState.Position = new ScenePoint(280, 417);
        game.Update(TimeSpan.Zero);
        feedback.CursorKey.ShouldBe(Assets.LookCursor);

        game.Session.State.HeroState.Position = new ScenePoint(876, 758);
        game.Update(TimeSpan.Zero);
        feedback.CursorKey.ShouldBe(Assets.PipeCursor);
    }

    [Fact]
    public void CursorFeedback_WhenHeroCoversHotspotWithWalkVerb_UsesHotspotCursor()
    {
        var game = TestUiFactory.CreateGame();
        game.Session.State.Flags.Add(Flags.CorridorToiletOpen);
        game.Session.State.Flags.Add(Flags.BagAcquired);
        game.Execute(session => session.EnterScene(Scenes.HomeCorridor, Spawns.HomeCorridorFromHall));
        game.Session.State.HeroState.Position = new ScenePoint(280, 417);
        game.Update(TimeSpan.Zero);
        game.Toolbar.SelectVerb(Verbs.Walk);
        var visual = Substitute.For<ISceneVisual>();
        CursorFeedback? feedback = null;
        visual.When(target => target.SetCursorFeedback(Arg.Any<CursorFeedback>()))
            .Do(call => feedback = call.Arg<CursorFeedback>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);

        sut.Attach();
        var viewport = SceneViewportProjection.Fit(
            UiStyles.SceneViewportWidth,
            UiStyles.SceneViewportHeight,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);
        visual.ScenePointerMoved += Raise.Event<Action<ScenePointer>>(
            new ScenePointer(280, 417, viewport.Width, viewport.Height));

        feedback.ShouldNotBeNull();
        feedback.CursorKey.ShouldBe(Assets.PipeCursor);
    }

    [Fact]
    public void CursorFeedback_WhenCorridorToiletSequenceLocksInput_UsesDefaultArrow()
    {
        var game = TestUiFactory.CreateGame();
        game.Execute(session => session.EnterScene(Scenes.HomeCorridor, Spawns.HomeCorridorFromHall));
        game.Toolbar.SelectVerb(Verbs.Use);
        var visual = Substitute.For<ISceneVisual>();
        CursorFeedback? feedback = null;
        visual.When(target => target.SetCursorFeedback(Arg.Any<CursorFeedback>()))
            .Do(call => feedback = call.Arg<CursorFeedback>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);
        sut.Attach();
        var viewport = SceneViewportProjection.Fit(
            UiStyles.SceneViewportWidth,
            UiStyles.SceneViewportHeight,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);

        game.Scene.ClickHotspot(Hotspots.CorridorToilet);
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.ClickHotspot(Hotspots.CorridorToiletSeat);
        game.Update(TimeSpan.FromSeconds(4));
        game.CanAcceptGameplayInput.ShouldBeFalse();

        visual.ScenePointerMoved += Raise.Event<Action<ScenePointer>>(
            new ScenePointer(280, 417, viewport.Width, viewport.Height));

        feedback.ShouldNotBeNull();
        feedback.CursorKey.ShouldBeNull();
    }

    [Fact]
    public void HitTest_WalletAndHammerOverlapForegroundObjects_SelectPickups()
    {
        var game = TestUiFactory.CreateGame();
        game.Execute(session => session.EnterScene(Scenes.HomeBedroom, Spawns.HomeBedroomFromHall));
        game.Scene.HitTestHotspot(new ScenePoint(350, 500)).ShouldBe(Hotspots.BedroomHammer);

        game.Execute(session => session.EnterScene(Scenes.HomeLiving, Spawns.HomeLivingFromHall));
        game.Scene.HitTestHotspot(new ScenePoint(420, 640)).ShouldBe(Hotspots.LivingWallet);
    }

    [Fact]
    public void Attach_WhenSceneDefinesLabels_ProjectsSceneLabelsToVisual()
    {
        var world = VovachkaWorld.Create();
        var label = new SceneLabelDefinition(
            new TextKey("text.scene.home.hall.label"),
            new ScenePoint(120, 240),
            180,
            40);
        var definition = world with
        {
            Scenes = world.Scenes
                .Select(scene => scene.Id == Scenes.HomeHall
                    ? scene with { Labels = [label] }
                    : scene)
                .ToList()
        };
        var quest = new VovachkaQuest(
            definition,
            new InMemorySaveStore().Store,
            TestUiFactory.FixedNow,
            new ManualTimeProvider(TestUiFactory.FixedNow));
        var game = new GameViewModel(quest, TestUiFactory.CreateLocalization());
        game.AttachHandlers();
        TestUiFactory.DismissIntroDialogue(game);
        game.DetachHandlers();
        var visual = Substitute.For<ISceneVisual>();
        IReadOnlyList<SceneLabelVisualState>? labels = null;
        visual.When(target => target.SetSceneLabels(Arg.Any<IReadOnlyList<SceneLabelVisualState>>()))
            .Do(call => labels = call.Arg<IReadOnlyList<SceneLabelVisualState>>());
        using var sut = new SceneBinder(game, new SceneUiCommands(game.Scene), visual);

        sut.Attach();

        labels.ShouldNotBeNull().ShouldHaveSingleItem().ShouldBe(
            new SceneLabelVisualState(
                "loc:text.scene.home.hall.label",
                new SceneCoordinate(120, 240),
                180,
                40));
    }

    private static ScenePointer FitPointer(double sceneX, double sceneY) =>
        new(sceneX * Viewport.Scale, sceneY * Viewport.Scale, Viewport.Width, Viewport.Height);

    private static GameViewModel EnterLivingWithDoor(bool openDoor)
    {
        var game = TestUiFactory.CreateGame();
        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.ClickHotspot(Hotspots.HallWardrobeInterior);
        game.Scene.ClickHotspot(Hotspots.HallWardrobeDoor);
        game.Toolbar.SelectVerb(Verbs.Walk);
        game.Scene.ClickHotspot(Hotspots.HallExitLiving);
        game.Update(TimeSpan.FromSeconds(5));
        if (openDoor)
        {
            game.Toolbar.SelectVerb(Verbs.Use);
            game.Scene.ClickHotspot(Hotspots.LivingDoor);
        }

        return game;
    }
}
