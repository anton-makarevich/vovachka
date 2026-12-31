using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class SceneViewModelTests
{
    [Fact]
    public void Constructor_ProjectsSceneBackgroundHeroAndHotspots()
    {
        var game = TestGameFactory.CreateCustomGame();

        var scene = game.Scene;

        scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Hall);
        scene.SceneName.ShouldBe("loc:text.test.scene.hall");
        scene.BackgroundKey.ShouldBe("bg.test.hall");
        scene.HeroPosition.ShouldBe(new ScenePoint(100, 100));
        scene.HeroFacing.ShouldBe(Facing.Down);
        scene.HeroVisible.ShouldBeTrue();
        scene.HeroIsMoving.ShouldBeFalse();
        scene.HeroAnimationKey.ShouldBe("actor.hero.idle");
        scene.HeroFrameKeys.ShouldBe([Assets.HeroIdleFrame]);
        var lever = scene.Hotspots.Single(hotspot => hotspot.Id == PresentationTestWorld.Lever);
        lever.Priority.ShouldBe(5);
        lever.Shape.Contains(new ScenePoint(210, 210)).ShouldBeTrue();
        lever.ApproachPoint.ShouldBe(new ScenePoint(250, 320));
        lever.Name.ShouldBe("loc:text.test.hotspot.lever");
        scene.Hotspots.Single(hotspot => hotspot.Id == PresentationTestWorld.HiddenHotspot)
            .IsVisible.ShouldBeFalse();
        scene.Hotspots.Single(hotspot => hotspot.Id == PresentationTestWorld.DisabledOverlap)
            .IsEnabled.ShouldBeFalse();
        var label = scene.Labels.ShouldHaveSingleItem();
        label.TextKey.ShouldBe(PresentationTestWorld.TextHallLabel);
        label.Text.ShouldBe("loc:text.test.scene.hall.label");
        label.Position.ShouldBe(new SceneCoordinate(40, 20));
        label.Width.ShouldBe(140);
        label.Height.ShouldBe(30);
    }

    [Fact]
    public void FindHotspotAt_OverlappingHotspots_RespectsPriorityAndEnabledState()
    {
        var game = TestGameFactory.CreateCustomGame();

        var overlap = game.Scene.FindHotspotAt(new ScenePoint(210, 210));
        var lever = game.Scene.FindHotspotAt(new ScenePoint(280, 280));
        var underDisabled = game.Scene.FindHotspotAt(new ScenePoint(310, 310));

        overlap.ShouldNotBeNull().Id.ShouldBe(PresentationTestWorld.Overlap);
        lever.ShouldNotBeNull().Id.ShouldBe(PresentationTestWorld.Lever);
        underDisabled.ShouldNotBeNull().Id.ShouldBe(PresentationTestWorld.UnderDisabled);
        game.Scene.HitTestHotspot(new ScenePoint(700, 100)).ShouldBeNull();
    }

    [Fact]
    public void FindHotspotCursorKeyAt_ClickableAndEmptyPoints_ReturnsExpectedCursorKey()
    {
        var game = TestGameFactory.CreateCustomGame();
        var overlap = game.Scene.FindHotspotAt(new ScenePoint(210, 210));

        var cursorKey = game.Scene.FindHotspotCursorKeyAt(210, 210);
        var missing = game.Scene.FindHotspotCursorKeyAt(700, 100);

        overlap.ShouldNotBeNull().CursorKey.ShouldBeNull();
        cursorKey.ShouldBeNull();
        missing.ShouldBeNull();
    }

    [Fact]
    public void FindHotspotCursorKeyAt_WhenVisibleHeroCoversHotspot_SuppressesHotspotCursor()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Session.State.Flags.Add(Flags.CorridorToiletOpen);
        game.Session.State.Flags.Add(Flags.BagAcquired);
        game.Execute(session => session.EnterScene(Scenes.HomeCorridor, Spawns.HomeCorridorFromHall));
        var point = new ScenePoint(280, 417);
        game.Scene.FindHotspotCursorKeyAt(point.X, point.Y).ShouldBe(Assets.PipeCursor);
        game.Toolbar.SelectVerb(Verbs.Look);

        game.Session.State.HeroState.Position = point;
        game.Update(TimeSpan.Zero);

        game.Scene.FindHotspotCursorKeyAt(point.X, point.Y).ShouldBeNull();
    }

    [Fact]
    public void BuildRequest_WithActiveVerbAndTool_ContainsVerbToolTargetPositionAndAutoApproach()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.GiveChest);
        game.Toolbar.SelectTool(PresentationTestWorld.Coin);
        var target = new InteractionTarget.Hotspot(PresentationTestWorld.Lever);
        var position = new ScenePoint(10, 20);

        var toolRequest = game.Scene.BuildRequest(target, position);

        toolRequest.Verb.ShouldBeNull();
        toolRequest.Tool.ShouldBe(PresentationTestWorld.Coin);
        toolRequest.Target.ShouldBe(target);
        toolRequest.Position.ShouldBe(position);
        toolRequest.Approach.ShouldBe(InteractionApproach.Auto);
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);
        var verbRequest = game.Scene.BuildRequest(target, position);
        verbRequest.Verb.ShouldBe(PresentationTestWorld.Look);
        verbRequest.Tool.ShouldBeNull();
    }

    [Fact]
    public void ClickHotspot_WithLookVerb_InteractsThroughSessionAndShowsMessage()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);

        var outcome = game.Scene.ClickHotspot(PresentationTestWorld.Lever);

        outcome.Accepted.ShouldBeTrue();
        game.MessageLog.Entries[0].Text.ShouldBe("loc:text.test.lever.look");
        game.MessageLog.Entries.ShouldHaveSingleItem();
    }

    [Fact]
    public void ClickScenePoint_OnHotspot_UsesHotspotTarget()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);

        var outcome = game.Scene.ClickScenePoint(new ScenePoint(280, 280));

        outcome.Accepted.ShouldBeTrue();
        game.MessageLog.Entries[0].Text.ShouldBe("loc:text.test.lever.look");
    }

    [Fact]
    public void HitTestTarget_WhenHeroCoversHotspots_PrefersHeroActorOverHotspotPriority()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);
        game.Session.State.HeroState.Position = new ScenePoint(250, 262);
        game.Update(TimeSpan.Zero);
        var leverPoint = new ScenePoint(270, 260);
        var overlapPoint = new ScenePoint(230, 230);

        game.Scene.HitTestHotspot(leverPoint).ShouldBe(PresentationTestWorld.Lever);
        game.Scene.HitTestHotspot(overlapPoint).ShouldBe(PresentationTestWorld.Overlap);
        game.Scene.HitTestTarget(leverPoint).ShouldBe(
            new InteractionTarget.Actor(PresentationTestWorld.Hero));
        game.Scene.HitTestTarget(overlapPoint).ShouldBe(
            new InteractionTarget.Actor(PresentationTestWorld.Hero));
    }

    [Fact]
    public void HitTestTarget_WhenHeroIsInAnotherScene_IgnoresHeroAndTargetsHotspot()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);
        var point = new ScenePoint(230, 230);
        game.Session.State.HeroState.Position = point;
        game.Session.State.HeroState.Scene = PresentationTestWorld.Yard;
        game.Update(TimeSpan.Zero);

        game.Scene.HeroVisible.ShouldBeTrue();
        game.Scene.HeroPosition.ShouldBe(point);
        game.Scene.HitTestTarget(point).ShouldBe(
            new InteractionTarget.Hotspot(PresentationTestWorld.Overlap));
    }

    [Fact]
    public void ClickScenePoint_OnHeroOverFloorHotspot_TargetsHeroActorSelfLook()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Toolbar.SelectVerb(Verbs.Look);
        var point = new ScenePoint(588, 600);
        game.Scene.HitTestHotspot(point).ShouldBe(Hotspots.HallFloor);

        var outcome = game.Scene.ClickScenePoint(point);

        outcome.Accepted.ShouldBeTrue();
        game.MessageLog.Entries.First().TextKey.ShouldBe(Texts.SelfLook);
    }

    [Fact]
    public void ClickScenePoint_WithWalkVerbOnHero_WalksToPointInsteadOfWorldDefault()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Walk);
        var point = new ScenePoint(80, 40);
        game.Scene.HitTestTarget(point).ShouldBe(new InteractionTarget.Scene(point));

        var outcome = game.Scene.ClickScenePoint(point);

        outcome.Accepted.ShouldBeTrue();
        game.MessageLog.Entries.ShouldBeEmpty();
        game.Scene.HeroIsMoving.ShouldBeTrue();
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.HeroPosition.ShouldBe(point);
    }

    [Fact]
    public void ClickScenePoint_WithWalkVerbOnHeroOverFloorHotspot_WalksToFloorPoint()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Toolbar.SelectVerb(Verbs.Walk);
        var point = new ScenePoint(588, 560);
        game.Scene.HitTestHotspot(point).ShouldBe(Hotspots.HallFloor);

        var outcome = game.Scene.ClickScenePoint(point);

        outcome.Accepted.ShouldBeTrue();
        game.MessageLog.Entries.ShouldBeEmpty();
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.HeroPosition.ShouldBe(point);
    }

    [Fact]
    public void ClickScenePoint_WhenHeroHidden_InteractsWithHotspotUnderHero()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);
        game.Session.State.HeroState.Position = new ScenePoint(250, 250);
        game.Session.State.HeroState.Visible = false;
        game.Update(TimeSpan.Zero);
        var point = new ScenePoint(270, 260);

        var outcome = game.Scene.ClickScenePoint(point);

        outcome.Accepted.ShouldBeTrue();
        game.Scene.HeroVisible.ShouldBeFalse();
        game.Scene.HitTestTarget(point).ShouldBe(
            new InteractionTarget.Hotspot(PresentationTestWorld.Lever));
        game.MessageLog.Entries.First().TextKey.ShouldBe(PresentationTestWorld.TextLeverLook);
    }

    [Fact]
    public void ClickScenePoint_OnHeroWithHammer_ThreeHitsEndWithSuicide()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Update(TimeSpan.Zero);
        game.Session.State.Inventory.Add(Items.Hammer);
        game.Toolbar.SelectTool(Items.Hammer);
        var point = new ScenePoint(588, 600);

        var first = game.Scene.ClickScenePoint(point);
        var second = game.Scene.ClickScenePoint(point);
        var third = game.Scene.ClickScenePoint(point);

        first.Accepted.ShouldBeTrue();
        second.Accepted.ShouldBeTrue();
        third.Accepted.ShouldBeTrue();
        game.Session.State.Variables[Variables.HammerHits].ShouldBe(3);
        game.IsEnded.ShouldBeTrue();
        game.EndingId.ShouldBe(Endings.Suicide);
        cues.OfType<MusicHostCue>().ShouldContain(cue => cue.Cue == AudioCues.MusicFailure);
    }

    [Fact]
    public void ClickScenePoint_OnEmptyGround_WalksHeroAndUpdatesAnimation()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Walk);

        var outcome = game.Scene.ClickScenePoint(new ScenePoint(700, 100));

        outcome.Accepted.ShouldBeTrue();
        game.Scene.HeroIsMoving.ShouldBeTrue();
        game.Scene.HeroAnimationKey.ShouldBe("actor.hero.walk.right");
        game.Scene.HeroFrameKeys.ShouldBe(
        [
            Assets.HeroWalkRightFrame1,
            Assets.HeroWalkRightFrame2,
            Assets.HeroWalkRightFrame3,
            Assets.HeroWalkRightFrame4,
            Assets.HeroWalkRightFrame5
        ]);
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.HeroPosition.ShouldBe(new ScenePoint(700, 100));
        game.Scene.HeroIsMoving.ShouldBeFalse();
        game.Scene.HeroAnimationKey.ShouldBe("actor.hero.idle");
        game.Scene.HeroFrameKeys.ShouldBe([Assets.HeroIdleFrame]);
    }

    [Fact]
    public void WalkTo_WhenInputLocked_IsRejectedAndCommandDisabled()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.OpenMenu();

        var outcome = game.Scene.WalkTo(new ScenePoint(300, 300));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("input locked");
        game.Scene.HeroPosition.ShouldBe(new ScenePoint(100, 100));
        game.Scene.WalkToCommand.CanExecute(new ScenePoint(300, 300)).ShouldBeFalse();
    }

    [Fact]
    public void ClickHotspot_WhenHeroIsMoving_IsRejected()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.MoveHeroChest);
        var messageCount = game.MessageLog.Entries.Count;

        var outcome = game.Scene.ClickHotspot(PresentationTestWorld.Lever);

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("input locked");
        game.MessageLog.Entries.Count.ShouldBe(messageCount);
    }

    [Fact]
    public void ClickHotspot_WhenGameEnded_IsRejectedAndCommandsDisabled()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.EndingChest);

        var outcome = game.Scene.ClickHotspot(PresentationTestWorld.Lever);

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("game ended");
        game.Scene.ClickHotspotCommand.CanExecute(PresentationTestWorld.Lever).ShouldBeFalse();
    }

    [Fact]
    public void ProcessEvent_SceneChanged_ProjectsTargetSceneSpawnAndBackground()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);

        game.Scene.ClickHotspot(PresentationTestWorld.Door);

        game.Scene.CurrentSceneId.ShouldBe(PresentationTestWorld.Yard);
        game.Scene.SceneName.ShouldBe("loc:text.test.scene.yard");
        game.Scene.BackgroundKey.ShouldBe("bg.test.yard");
        game.Scene.Hotspots.ShouldBeEmpty();
        game.Scene.HeroPosition.ShouldBe(new ScenePoint(100, 100));
        game.Scene.HeroFacing.ShouldBe(Facing.Right);
        game.Scene.HeroAnimationKey.ShouldBe("actor.hero.idle");
        game.Scene.HeroFrameKeys.ShouldBe([Assets.HeroIdleFrame]);
    }

    [Fact]
    public void ClickHotspot_HotspotVisibilityAndEnabledEffects_RefreshHotspotList()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.Hider);
        game.Scene.ClickHotspot(PresentationTestWorld.Disabler);

        game.Scene.Hotspots.Single(hotspot => hotspot.Id == PresentationTestWorld.Hidable)
            .IsVisible.ShouldBeFalse();
        game.Scene.Hotspots.Single(hotspot => hotspot.Id == PresentationTestWorld.Disablable)
            .IsEnabled.ShouldBeFalse();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.RevealChest);
        game.Scene.Hotspots.Single(hotspot => hotspot.Id == PresentationTestWorld.HiddenHotspot)
            .IsVisible.ShouldBeTrue();
        game.Scene.Hotspots.Single(hotspot => hotspot.Id == PresentationTestWorld.DisabledOverlap)
            .IsEnabled.ShouldBeTrue();
    }

    [Fact]
    public void ClickHotspot_ActorEvents_UpdateHeroPositionFacingVisibilityAndAnimation()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.MoveHeroChest);
        game.Scene.HeroIsMoving.ShouldBeTrue();
        game.Scene.HeroAnimationKey.ShouldBe("actor.hero.walk.right");
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.HeroPosition.ShouldBe(new ScenePoint(300, 300));
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.PlaceHeroChest);
        game.Scene.HeroPosition.ShouldBe(new ScenePoint(400, 400));
        game.Scene.HeroFacing.ShouldBe(Facing.Left);
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.HideHeroChest);
        game.Scene.HeroVisible.ShouldBeFalse();
    }

    [Fact]
    public void VisualSprites_ProjectWardrobeOverlayBagAndLetterVisibility()
    {
        var game = TestGameFactory.CreateAct1Game();

        game.Scene.Sprites.ShouldContain(sprite =>
            sprite.AssetKey == Assets.LetterIcon &&
            sprite.Position == new SceneCoordinate(672, 576) &&
            sprite.Width == 64 &&
            sprite.Height == 64);
        game.Scene.Sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.HallWardrobeOpenOverlay);
        game.Scene.Sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.BagIcon);

        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        game.Update(TimeSpan.FromSeconds(5));

        game.Scene.Sprites.ShouldContain(sprite =>
            sprite.AssetKey == Assets.HallWardrobeOpenOverlay &&
            sprite.Position == new SceneCoordinate(384, 208) &&
            sprite.Width == 594 &&
            sprite.Height == 306);
        game.Scene.Sprites.ShouldContain(sprite =>
            sprite.AssetKey == Assets.BagIcon &&
            sprite.Position == new SceneCoordinate(656, 448));

        game.Scene.ClickHotspot(Hotspots.HallWardrobeInterior);

        game.Scene.Sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.BagIcon);
        game.Scene.Sprites.ShouldContain(sprite => sprite.AssetKey == Assets.HallWardrobeOpenOverlay);

        game.Scene.ClickHotspot(Hotspots.HallWardrobeDoor);

        game.Scene.Sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.HallWardrobeOpenOverlay);
    }

    [Fact]
    public void VisualSprites_ProjectBedroomLampOverlayAndHammerVisibility()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.ClickHotspot(Hotspots.HallWardrobeInterior);
        game.Scene.ClickHotspot(Hotspots.HallWardrobeDoor);
        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallExitBedroom);
        game.Update(TimeSpan.FromSeconds(5));

        game.Scene.CurrentSceneId.ShouldBe(Scenes.HomeBedroom);
        game.Scene.Sprites.ShouldContain(sprite =>
            sprite.AssetKey == Assets.HammerIcon &&
            sprite.Position == new SceneCoordinate(320, 496));
        game.Scene.Sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.BedroomLampOverlay);

        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.BedroomLampSwitch);
        game.Update(TimeSpan.FromSeconds(5));
        game.Update(TimeSpan.FromMilliseconds(300));

        game.Scene.Sprites.ShouldContain(sprite =>
            sprite.AssetKey == Assets.BedroomLampOverlay &&
            sprite.Position == new SceneCoordinate(62, 188) &&
            sprite.Width == 84 &&
            sprite.Height == 98);

        game.Scene.ClickHotspot(Hotspots.BedroomHammer);
        game.Update(TimeSpan.FromSeconds(5));

        game.Scene.Sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.HammerIcon);
    }

    [Fact]
    public void VisualSprites_ProjectLivingDoorKeyAndWalletVisibility()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.ClickHotspot(Hotspots.HallWardrobeInterior);
        game.Scene.ClickHotspot(Hotspots.HallWardrobeDoor);
        game.Toolbar.SelectVerb(Verbs.Walk);
        game.Scene.ClickHotspot(Hotspots.HallExitLiving);
        game.Update(TimeSpan.FromSeconds(5));

        game.Scene.CurrentSceneId.ShouldBe(Scenes.HomeLiving);
        game.Scene.Sprites.ShouldContain(sprite =>
            sprite.AssetKey == Assets.WalletIcon &&
            sprite.Position == new SceneCoordinate(400, 592));
        game.Scene.Sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.LivingDoorOverlay);
        game.Scene.Sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.KeyIcon);

        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.LivingDoor);

        game.Scene.Sprites.ShouldContain(sprite =>
            sprite.AssetKey == Assets.LivingDoorOverlay &&
            sprite.Position == new SceneCoordinate(746, 44) &&
            sprite.Width == 316 &&
            sprite.Height == 464);
        game.Scene.Sprites.ShouldContain(sprite =>
            sprite.AssetKey == Assets.KeyIcon &&
            sprite.Position == new SceneCoordinate(970, 444));

        game.Scene.ClickHotspot(Hotspots.LivingKey);
        game.Update(TimeSpan.FromSeconds(5));

        game.Scene.Sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.KeyIcon);

        game.Scene.ClickHotspot(Hotspots.LivingWallet);
        game.Update(TimeSpan.FromSeconds(5));

        game.Scene.Sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.WalletIcon);
    }

    [Fact]
    public void VisualSprites_ProjectRuntimePositionOverrideAndForegroundOrdering()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Session.State.CurrentScene = Scenes.BusStop;
        game.Session.State.Flags.Add(Flags.BusVisible);
        game.Session.State.Scenes[Scenes.BusStop].SpritePositions[Assets.BusStopBus] =
            new ScenePoint(400, 352);
        game.Scene.RefreshFromSession();

        var bus = game.Scene.Sprites.ShouldHaveSingleItem();
        bus.AssetKey.ShouldBe(Assets.BusStopBus);
        bus.Position.ShouldBe(new SceneCoordinate(400, 352));
        bus.Width.ShouldBe(990);
        bus.Height.ShouldBe(462);
        bus.AboveActors.ShouldBeTrue();
    }

    [Fact]
    public void AttachHandlers_WhenLanguageChangedWhileDetached_RefreshesSceneAndHotspotNames()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.scene.hall"] = "Hall-1",
            ["text.test.scene.hall.label"] = "Label-1",
            ["text.test.hotspot.lever"] = "Lever-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGame(localization);
        translations["text.test.scene.hall"] = "Hall-2";
        translations["text.test.scene.hall.label"] = "Label-2";
        translations["text.test.hotspot.lever"] = "Lever-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Scene.SceneName.ShouldBe("Hall-1");
        game.Scene.Hotspots.Single(hotspot => hotspot.Id == PresentationTestWorld.Lever)
            .Name.ShouldBe("Lever-1");
        game.Scene.Labels.ShouldHaveSingleItem().Text.ShouldBe("Label-1");

        game.Scene.AttachHandlers();

        game.Scene.SceneName.ShouldBe("Hall-2");
        game.Scene.Hotspots.Single(hotspot => hotspot.Id == PresentationTestWorld.Lever)
            .Name.ShouldBe("Lever-2");
        game.Scene.Labels.ShouldHaveSingleItem().Text.ShouldBe("Label-2");
        game.Scene.DetachHandlers();
        translations["text.test.scene.hall"] = "Hall-3";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Scene.SceneName.ShouldBe("Hall-2");
    }

    [Fact]
    public void AttachHandlers_WhenCalledTwice_DetachesLanguageSubscriptionOnce()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.scene.hall"] = "Hall-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var game = TestGameFactory.CreateCustomGame(localization);
        game.Scene.AttachHandlers();
        translations["text.test.scene.hall"] = "Hall-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        game.Scene.SceneName.ShouldBe("Hall-2");

        game.Scene.AttachHandlers();
        game.Scene.DetachHandlers();
        translations["text.test.scene.hall"] = "Hall-3";
        TestGameFactory.RaiseLanguageChanged(localization);

        game.Scene.SceneName.ShouldBe("Hall-2");
    }

    [Fact]
    public void VisualSprites_ProjectCorridorToiletOverlayAndStateGatedHotspots()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Execute(session => session.EnterScene(Scenes.HomeCorridor, Spawns.HomeCorridorFromHall));

        game.Scene.Hotspots.Single(hotspot => hotspot.Id == Hotspots.CorridorToilet)
            .IsClickable.ShouldBeTrue();
        game.Scene.Hotspots.Single(hotspot => hotspot.Id == Hotspots.CorridorToiletDoor)
            .IsClickable.ShouldBeFalse();
        game.Scene.Hotspots.Single(hotspot => hotspot.Id == Hotspots.CorridorToiletSeat)
            .IsClickable.ShouldBeFalse();
        game.Scene.Sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.CorridorToiletOpenOverlay);

        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.CorridorToilet);
        game.Update(TimeSpan.FromSeconds(5));

        game.Scene.Sprites.ShouldContain(sprite =>
            sprite.AssetKey == Assets.CorridorToiletOpenOverlay &&
            sprite.Position == new SceneCoordinate(115, 141) &&
            sprite.Width == 254 &&
            sprite.Height == 468);
        game.Scene.Hotspots.Single(hotspot => hotspot.Id == Hotspots.CorridorToilet)
            .IsClickable.ShouldBeFalse();
        game.Scene.Hotspots.Single(hotspot => hotspot.Id == Hotspots.CorridorToiletDoor)
            .IsClickable.ShouldBeTrue();
        game.Scene.Hotspots.Single(hotspot => hotspot.Id == Hotspots.CorridorToiletSeat)
            .IsClickable.ShouldBeTrue();

        game.Scene.ClickHotspot(Hotspots.CorridorToiletDoor);

        game.Scene.Sprites.ShouldNotContain(sprite => sprite.AssetKey == Assets.CorridorToiletOpenOverlay);
        game.Scene.Hotspots.Single(hotspot => hotspot.Id == Hotspots.CorridorToilet)
            .IsClickable.ShouldBeTrue();
    }

    [Fact]
    public void CorridorToiletAction_HoldsHeroFacingAwayUntilWaitEnds()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Execute(session => session.EnterScene(Scenes.HomeCorridor, Spawns.HomeCorridorFromHall));
        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.CorridorToilet);
        game.Update(TimeSpan.FromSeconds(5));

        game.Scene.ClickHotspot(Hotspots.CorridorToiletSeat);
        game.Update(TimeSpan.FromSeconds(4));

        game.Scene.HeroPosition.ShouldBe(new ScenePoint(267, 507));
        game.Scene.HeroFacing.ShouldBe(Facing.Up);
        game.Session.State.HeroState.IsActing.ShouldBeTrue();
        game.Scene.HeroAnimationKey.ShouldBe("actor.hero.idle.up");
        game.Scene.HeroFrameKeys.ShouldBe([Assets.HeroWalkUpFrame3]);

        game.Update(TimeSpan.FromSeconds(2));
        game.Scene.HeroAnimationKey.ShouldBe("actor.hero.walk.down");

        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.HeroPosition.ShouldBe(new ScenePoint(267, 627));
        game.Scene.HeroFacing.ShouldBe(Facing.Down);
        game.Session.State.HeroState.IsActing.ShouldBeFalse();
        game.Scene.HeroAnimationKey.ShouldBe("actor.hero.idle");
        game.Scene.HeroFrameKeys.ShouldBe([Assets.HeroIdleFrame]);
    }

    [Fact]
    public void RefreshFromSession_WhenHeroIsActingAndFacesUp_UsesIdleFacingUpAnimation()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Session.State.HeroState.Facing = Facing.Up;
        game.Session.State.HeroState.IsActing = true;

        game.Scene.RefreshFromSession();

        game.Scene.HeroFacing.ShouldBe(Facing.Up);
        game.Scene.HeroAnimationKey.ShouldBe("actor.hero.idle.up");
        game.Scene.HeroFrameKeys.ShouldBe([Assets.HeroWalkUpFrame3]);
    }

    [Fact]
    public void RefreshFromSession_WhenHeroFacesUpWithoutActing_UsesRegularIdleAnimation()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Session.State.HeroState.Facing = Facing.Up;
        game.Session.State.HeroState.IsActing = false;

        game.Scene.RefreshFromSession();

        game.Scene.HeroFacing.ShouldBe(Facing.Up);
        game.Scene.HeroAnimationKey.ShouldBe("actor.hero.idle");
        game.Scene.HeroFrameKeys.ShouldBe([Assets.HeroIdleFrame]);
    }

    [Fact]
    public void RefreshFromSession_WhenHeroIsActingAndFacesDown_UsesRegularIdleAnimation()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Session.State.HeroState.Facing = Facing.Down;
        game.Session.State.HeroState.IsActing = true;

        game.Scene.RefreshFromSession();

        game.Scene.HeroFacing.ShouldBe(Facing.Down);
        game.Scene.HeroAnimationKey.ShouldBe("actor.hero.idle");
        game.Scene.HeroFrameKeys.ShouldBe([Assets.HeroIdleFrame]);
    }

    [Fact]
    public void ClickScenePoint_OnOpenWardrobeDoor_ClosesWardrobeInsteadOfReportingAlreadyOpen()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        game.Update(TimeSpan.FromSeconds(5));
        game.Session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);

        game.Scene.HitTestHotspot(new ScenePoint(400, 300)).ShouldBe(Hotspots.HallWardrobeDoor);
        var outcome = game.Scene.ClickScenePoint(new ScenePoint(400, 300));

        outcome.Accepted.ShouldBeTrue();
        game.Session.State.Flags.ShouldNotContain(Flags.HallWardrobeOpen);
        game.MessageLog.Entries.ShouldNotContain(entry =>
            entry.TextKey == Texts.HallWardrobeAlreadyOpen);
    }

    [Fact]
    public void ClickScenePoint_WithWalkVerb_WalksOnFloorAndRejectsWallsInRoomsAndStreet()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Toolbar.SelectVerb(Verbs.Walk);
        var start = game.Scene.HeroPosition;

        var wallOutcome = game.Scene.ClickScenePoint(new ScenePoint(100, 100));
        wallOutcome.Accepted.ShouldBeFalse();
        wallOutcome.RejectionReason.ShouldBe("scene point is not walkable");
        game.Scene.HeroPosition.ShouldBe(start);
        game.Scene.HeroIsMoving.ShouldBeFalse();

        var floorOutcome = game.Scene.ClickScenePoint(new ScenePoint(300, 700));
        floorOutcome.Accepted.ShouldBeTrue();
        game.Scene.HeroIsMoving.ShouldBeTrue();
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.HeroPosition.ShouldBe(new ScenePoint(300, 700));

        game.Session.State.Flags.Add(Flags.ToiletDone);
        game.Session.State.Inventory.Add(Items.Key);
        game.Execute(session => session.EnterScene(Scenes.Street, Spawns.StreetFromHall));
        game.Update(TimeSpan.Zero);
        var streetStart = game.Scene.HeroPosition;
        var facadeOutcome = game.Scene.ClickScenePoint(new ScenePoint(200, 300));
        facadeOutcome.Accepted.ShouldBeFalse();
        facadeOutcome.RejectionReason.ShouldBe("scene point is not walkable");
        game.Scene.HeroPosition.ShouldBe(streetStart);

        var sidewalkOutcome = game.Scene.ClickScenePoint(new ScenePoint(200, 650));
        sidewalkOutcome.Accepted.ShouldBeTrue();
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.HeroPosition.ShouldBe(new ScenePoint(200, 650));
    }

    [Fact]
    public void ClickScenePoint_OnBedroomBookAndLivingPortrait_ResolvesMissingLegacyHotspots()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Toolbar.SelectVerb(Verbs.Look);

        game.Execute(session => session.EnterScene(Scenes.HomeBedroom, Spawns.HomeBedroomFromHall));
        game.Scene.HitTestHotspot(new ScenePoint(330, 360)).ShouldBe(Hotspots.BedroomBook);
        game.Scene.ClickScenePoint(new ScenePoint(330, 360));
        game.MessageLog.Entries.First().TextKey.ShouldBe(Texts.BedroomBookLook);

        game.Execute(session => session.EnterScene(Scenes.HomeLiving, Spawns.HomeLivingFromHall));
        game.Scene.HitTestHotspot(new ScenePoint(650, 200)).ShouldBe(Hotspots.LivingPortrait);
        game.Scene.ClickScenePoint(new ScenePoint(650, 200));
        game.MessageLog.Entries.First().TextKey.ShouldBe(Texts.LivingPortraitLook);
    }

    [Fact]
    public void SceneViewModel_ProjectsBindingKeysDimensionsAndHeroAxes()
    {
        var game = TestGameFactory.CreateCustomGame();

        game.Scene.CurrentSceneKey.ShouldBe(PresentationTestWorld.Hall.Value);
        game.Scene.SceneWidth.ShouldBe(800);
        game.Scene.SceneHeight.ShouldBe(600);
        game.Scene.HeroX.ShouldBe(100);
        game.Scene.HeroY.ShouldBe(100);
        game.Scene.HeroFacingKey.ShouldBe("down");

        game.Session.State.HeroState.Facing = Facing.Left;
        game.Scene.RefreshFromSession();
        game.Scene.HeroFacingKey.ShouldBe("left");
        game.Session.State.HeroState.Facing = Facing.Right;
        game.Scene.RefreshFromSession();
        game.Scene.HeroFacingKey.ShouldBe("right");
        game.Session.State.HeroState.Facing = Facing.Up;
        game.Scene.RefreshFromSession();
        game.Scene.HeroFacingKey.ShouldBe("up");
    }

    [Fact]
    public void RefreshFromSession_WhenSceneMissing_ClearsSceneProjection()
    {
        var game = TestGameFactory.CreateCustomGame();
        var missingScene = new SceneId("scene.test.missing");
        game.Session.State.CurrentScene = missingScene;

        game.Scene.RefreshFromSession();

        game.Scene.CurrentSceneId.ShouldBe(missingScene);
        game.Scene.CurrentSceneKey.ShouldBe(missingScene.Value);
        game.Scene.SceneName.ShouldBe(string.Empty);
        game.Scene.BackgroundKey.ShouldBeNull();
        game.Scene.SceneWidth.ShouldBe(0);
        game.Scene.SceneHeight.ShouldBe(0);
        game.Scene.Hotspots.ShouldBeEmpty();
        game.Scene.Sprites.ShouldBeEmpty();
        game.Scene.HeroX.ShouldBe(100);
        game.Scene.HeroY.ShouldBe(100);
    }

    [Fact]
    public void RefreshFromSession_WhenHeroMissing_ClearsHeroProjection()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Session.State.Actors.Remove(PresentationTestWorld.Hero);

        game.Scene.RefreshFromSession();

        game.Scene.HeroVisible.ShouldBeFalse();
        game.Scene.HeroIsMoving.ShouldBeFalse();
        game.Scene.HeroAnimationKey.ShouldBe(string.Empty);
        game.Scene.HeroFrameKeys.ShouldBeEmpty();
    }

    [Fact]
    public void ClickScenePoint_WhenInputLocked_IsRejectedWithoutMoving()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.OpenMenu();

        var outcome = game.Scene.ClickScenePoint(new ScenePoint(300, 300));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("input locked");
        game.Scene.HeroIsMoving.ShouldBeFalse();
    }

    [Fact]
    public void AttachHandlers_WhenSceneMissingAndLanguageChanges_ClearsSceneProjection()
    {
        var localization = TestGameFactory.CreateLocalization();
        var game = TestGameFactory.CreateCustomGame(localization);
        game.Scene.AttachHandlers();
        game.Session.State.CurrentScene = new SceneId("scene.test.missing");

        TestGameFactory.RaiseLanguageChanged(localization);

        game.Scene.SceneName.ShouldBe(string.Empty);
        game.Scene.Hotspots.ShouldBeEmpty();
        game.Scene.Sprites.ShouldBeEmpty();
        game.Scene.DetachHandlers();
    }

    [Fact]
    public void HitTestTarget_WhenHeroActorIsInAnotherScene_FallsThroughToScenePoint()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Session.State.Actors[PresentationTestWorld.Hero].Scene = PresentationTestWorld.Yard;
        game.Scene.RefreshFromSession();
        var point = new ScenePoint(100, 100);

        var target = game.Scene.HitTestTarget(point);

        target.ShouldBe(new InteractionTarget.Scene(point));
    }

    [Fact]
    public void Actors_VisiblePoliceman_IsProjectedAndHitTestedBeforeHotspots()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Execute(session => session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromStreet));
        var policeman = game.Session.State.Actors[Actors.Policeman];
        policeman.Scene = Scenes.ShopExterior;
        policeman.Position = new ScenePoint(400, 698);
        policeman.Visible = true;
        game.Update(TimeSpan.Zero);

        var hidden = game.Session.State.Actors[Actors.Policeman];
        hidden.IsActing = false;
        var actor = game.Scene.Actors.ShouldHaveSingleItem();
        actor.Id.ShouldBe(Actors.Policeman);
        actor.FrameWidth.ShouldBe(140);
        actor.FrameHeight.ShouldBe(348);
        actor.FrameKeys.ShouldBe([Assets.PolicemanFrame1]);
        game.Scene.HitTestTarget(new ScenePoint(400, 500))
            .ShouldBe(new InteractionTarget.Actor(Actors.Policeman));

        game.Toolbar.SelectVerb(Verbs.Look);
        var outcome = game.Scene.ClickScenePoint(new ScenePoint(400, 500));
        outcome.Accepted.ShouldBeTrue();
        game.MessageLog.Entries.First().TextKey.ShouldBe(Texts.PolicemanLook);

        policeman.Visible = false;
        game.Update(TimeSpan.Zero);
        game.Scene.Actors.ShouldBeEmpty();
        game.Scene.HitTestTarget(new ScenePoint(400, 500))
            .ShouldNotBe(new InteractionTarget.Actor(Actors.Policeman));
    }

    [Fact]
    public void Actors_VisibleActorWithoutVisualAppearance_IsOmittedFromProjectionAndHitTesting()
    {
        var definition = PresentationTestWorld.CreateDefinition();
        var unsupported = new ActorDefinition(
            new ActorId("actor.test.unsupported"),
            new TextKey("text.test.actor.unsupported"),
            ActorScope.Scene,
            PresentationTestWorld.Hall,
            DefaultPosition: new ScenePoint(500, 400));
        var quest = new VovachkaQuest(
            definition with { Actors = [.. definition.Actors, unsupported] },
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        var point = new ScenePoint(500, 400);

        game.Scene.Actors.ShouldBeEmpty();
        game.Scene.HitTestTarget(point).ShouldBe(new InteractionTarget.Scene(point));
    }

    [Theory]
    [InlineData(Facing.Left, "actor.policeman.walk.left")]
    [InlineData(Facing.Right, "actor.policeman.walk.right")]
    [InlineData(Facing.Up, "actor.policeman.walk.up")]
    [InlineData(Facing.Down, "actor.policeman.walk.down")]
    public void Actors_MovingPoliceman_ProjectsDirectionFramesGeometryAndMovementState(
        Facing facing,
        string expectedAnimationKey)
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Execute(session => session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromStreet));
        var policeman = game.Session.State.Actors[Actors.Policeman];
        policeman.Scene = Scenes.ShopExterior;
        policeman.Position = new ScenePoint(400, 698);
        policeman.Visible = true;
        policeman.Facing = facing;
        policeman.MovementTarget = new ScenePoint(600, 698);

        game.Scene.RefreshFromSession();

        var actor = game.Scene.Actors.ShouldHaveSingleItem();
        actor.Id.ShouldBe(Actors.Policeman);
        actor.IdValue.ShouldBe(Actors.Policeman.Value);
        actor.Position.ShouldBe(new SceneCoordinate(400, 698));
        actor.AnimationKey.ShouldBe(expectedAnimationKey);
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
    public void Actors_Dog_ProjectsIdleApproachAndRunFrames()
    {
        var game = TestGameFactory.CreateAct1Game();
        game.Execute(session => session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage));
        var dog = game.Session.State.Actors[Actors.Dog];
        dog.Scene = Scenes.BekishYard;
        dog.Position = new ScenePoint(961, 600);
        dog.Facing = Facing.Left;
        dog.Visible = true;
        dog.MovementTarget = null;

        game.Scene.RefreshFromSession();
        var idle = game.Scene.Actors.ShouldHaveSingleItem();
        idle.AnimationKey.ShouldBe("actor.dog.idle");
        idle.FrameKeys.ShouldBe([Assets.DogIdleFrame]);
        idle.FrameWidth.ShouldBe(66);
        idle.FrameHeight.ShouldBe(106);

        dog.Facing = Facing.Left;
        dog.MovementTarget = new ScenePoint(500, 600);
        game.Scene.RefreshFromSession();
        var run = game.Scene.Actors.ShouldHaveSingleItem();
        run.AnimationKey.ShouldBe("actor.dog.run.left");
        run.FrameKeys.ShouldBe(
        [
            Assets.DogRunFrame1,
            Assets.DogRunFrame2,
            Assets.DogRunFrame3
        ]);
        run.FrameWidth.ShouldBe(218);
        run.FrameHeight.ShouldBe(92);

        dog.Facing = Facing.Down;
        dog.MovementTarget = new ScenePoint(961, 700);
        game.Scene.RefreshFromSession();
        var approach = game.Scene.Actors.ShouldHaveSingleItem();
        approach.AnimationKey.ShouldBe("actor.dog.approach.down");
        approach.FrameKeys.ShouldBe(
        [
            Assets.DogApproachFrame1,
            Assets.DogApproachFrame2,
            Assets.DogApproachFrame3
        ]);
        approach.FrameWidth.ShouldBe(66);
        approach.FrameHeight.ShouldBe(106);
    }

    [Fact]
    public void EnteringBekishYardFromVillage_ProjectsVisibleDogForHitTesting()
    {
        var quest = new VovachkaQuest(
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var session = quest.Session;
        session.ContinueDialogue();
        session.State.Chapter = Chapters.Act3;
        session.State.CurrentScene = Scenes.Village;
        session.State.CurrentSpawn = Spawns.VillageFromBekishYard;
        var hero = session.State.HeroState;
        hero.Scene = Scenes.Village;
        hero.Position = new ScenePoint(1067, 667);
        hero.Facing = Facing.Left;
        hero.Visible = true;
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());
        game.Toolbar.SelectVerb(Verbs.Walk);

        game.Scene.ClickHotspot(Hotspots.VillageExitBekish);

        game.Scene.CurrentSceneId.ShouldBe(Scenes.BekishYard);
        var dog = game.Scene.Actors.ShouldHaveSingleItem();
        dog.Id.ShouldBe(Actors.Dog);
        dog.AnimationKey.ShouldBe("actor.dog.idle");
        game.Scene.HitTestTarget(new ScenePoint(961, 600))
            .ShouldBe(new InteractionTarget.Actor(Actors.Dog));
    }

    [Fact]
    public void EnteringBekishYard_ProjectsAnimatedChimneySmokeFrames()
    {
        var quest = new VovachkaQuest(
            new InMemorySaveStore().Store,
            TestGameFactory.FixedNow,
            new ManualTimeProvider(TestGameFactory.FixedNow));
        var session = quest.Session;
        session.ContinueDialogue();
        session.State.Chapter = Chapters.Act3;
        session.State.CurrentScene = Scenes.BekishYard;
        var game = new GameViewModel(quest, TestGameFactory.CreateLocalization());

        var smoke = game.Scene.Sprites.ShouldHaveSingleItem();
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
}
