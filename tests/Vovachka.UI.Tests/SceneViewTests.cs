using Gum.Forms;
using Gum.Forms.Controls;
using Gum.Wireframe;
using RenderingLibrary;
using RenderingLibrary.Graphics;
using Sanet.Quest.Core;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumGlobalStateCollection.Name)]
public class SceneViewTests : IDisposable
{
    private readonly ICursor _cursor = Substitute.For<ICursor>();
    private readonly SceneView _sut = new();

    public SceneViewTests()
    {
        FrameworkElement.MainCursor = _cursor;
    }

    public void Dispose()
    {
        FrameworkElement.MainCursor = null!;
    }

    [Fact]
    public void Constructor_ClipsSceneViewportAndContentToViewportBounds()
    {
        var root = _sut.Root.ShouldBeOfType<Panel>();

        root.Visual.ClipsChildren.ShouldBeTrue();
        root.Visual.Children[0].ClipsChildren.ShouldBeTrue();
    }

    [Fact]
    public void SetSceneLabels_LaysOutLocalizedLabelsInSceneSpace()
    {
        _sut.SetSceneLabels([
            new SceneLabelVisualState("Bread", new SceneCoordinate(100, 50), 200, 40)
        ]);
        _sut.SetSceneExtent(2200, 1600);

        var label = HeadlessGumForms.Descendants(_sut.Root).OfType<Label>()
            .Single(label => label.Text == "Bread");
        label.X.ShouldBe(50f);
        label.Y.ShouldBe(25f);
        label.Width.ShouldBe(100f);
        label.Height.ShouldBe(20f);
        HeadlessGumForms.GetAppliedTextColor(label).ShouldBe(
            ((int)UiPalette.SceneLabelText.R, (int)UiPalette.SceneLabelText.G, (int)UiPalette.SceneLabelText.B));
    }

    [Fact]
    public void SetSceneLabels_WhenTextComponentSupportsAlignment_AppliesCenteredTextAndPaletteColor()
    {
        var templates = FrameworkElement.DefaultFormsTemplates;
        var originalTemplate = templates[typeof(Label)];
        templates[typeof(Label)] = new VisualTemplate((_, _) =>
        {
            var root = HeadlessGumForms.CreateGue();
            var textElement = new HeadlessTextStyleElement(
                HeadlessGumForms.CreateTextRenderable(),
                "TextInstance");
            root.AddChild(textElement);
            root.AddExposedVariable("Text", "TextInstance.Text");
            return root;
        });

        try
        {
            _sut.SetSceneLabels([
                new SceneLabelVisualState("Bread", new SceneCoordinate(100, 50), 200, 40)
            ]);

            var label = HeadlessGumForms.Descendants(_sut.Root).OfType<Label>()
                .Single(label => label.Text == "Bread");
            var textComponent = label.TextComponent.ShouldNotBeNull();
            HeadlessGumForms.GetAppliedTextColor(label).ShouldBe(
                ((int)UiPalette.SceneLabelText.R, (int)UiPalette.SceneLabelText.G, (int)UiPalette.SceneLabelText.B));
            textComponent.TryGetProperty("HorizontalAlignment", out var horizontal).ShouldBeTrue();
            horizontal.ShouldBe(HorizontalAlignment.Center);
            textComponent.TryGetProperty("VerticalAlignment", out var vertical).ShouldBeTrue();
            vertical.ShouldBe(VerticalAlignment.Center);
        }
        finally
        {
            templates[typeof(Label)] = originalTemplate;
        }
    }

    [Fact]
    public void SetSceneLabels_WhenTextComponentHasNoAlignmentProperties_StillAppliesPaletteColor()
    {
        var templates = FrameworkElement.DefaultFormsTemplates;
        var originalTemplate = templates[typeof(Label)];
        templates[typeof(Label)] = new VisualTemplate((_, _) =>
        {
            var root = HeadlessGumForms.CreateGue();
            root.AddChild(HeadlessGumForms.CreateGue(name: "TextInstance"));
            root.AddExposedVariable("Text", "TextInstance.Text");
            return root;
        });

        try
        {
            _sut.SetSceneLabels([
                new SceneLabelVisualState("Bread", new SceneCoordinate(100, 50), 200, 40)
            ]);

            var label = HeadlessGumForms.Descendants(_sut.Root).OfType<Label>().First();
            label.X.ShouldBe(100f);
            label.Y.ShouldBe(50f);
            label.Width.ShouldBe(200f);
            label.Height.ShouldBe(40f);
            HeadlessGumForms.GetAppliedTextColor(label).ShouldBe(
                ((int)UiPalette.SceneLabelText.R, (int)UiPalette.SceneLabelText.G, (int)UiPalette.SceneLabelText.B));
            var textComponent = label.TextComponent.ShouldNotBeNull();
            textComponent.TryGetProperty("HorizontalAlignment", out _).ShouldBeFalse();
            textComponent.TryGetProperty("VerticalAlignment", out _).ShouldBeFalse();
        }
        finally
        {
            templates[typeof(Label)] = originalTemplate;
        }
    }

    [Fact]
    public void UpdatePointerHover_WhenCursorMoves_RaisesScenePointerMovedWithViewportSize()
    {
        _cursor.XRespectingGumZoomAndBounds().Returns(280f);
        _cursor.YRespectingGumZoomAndBounds().Returns(417f);
        ScenePointer? pointer = null;
        _sut.ScenePointerMoved += value => pointer = value;

        _sut.UpdatePointerHover();

        pointer.ShouldBe(new ScenePointer(280, 417, UiStyles.SceneViewportWidth, UiStyles.SceneViewportHeight));
    }

    [Fact]
    public void UpdatePointerHover_WhenCursorPositionUnchanged_RaisesScenePointerMovedOnlyOnce()
    {
        _cursor.XRespectingGumZoomAndBounds().Returns(280f);
        _cursor.YRespectingGumZoomAndBounds().Returns(417f);
        var pointers = new List<ScenePointer>();
        _sut.ScenePointerMoved += pointers.Add;

        _sut.UpdatePointerHover();
        _sut.UpdatePointerHover();

        pointers.ShouldBe([new ScenePointer(280, 417, UiStyles.SceneViewportWidth, UiStyles.SceneViewportHeight)]);
    }

    [Fact]
    public void UpdatePointerHover_WhenCursorMovesToNewPosition_RaisesScenePointerMovedWithUpdatedCoordinates()
    {
        _cursor.XRespectingGumZoomAndBounds().Returns(280f, 320f);
        _cursor.YRespectingGumZoomAndBounds().Returns(417f, 450f);
        var pointers = new List<ScenePointer>();
        _sut.ScenePointerMoved += pointers.Add;

        _sut.UpdatePointerHover();
        _sut.UpdatePointerHover();

        pointers.ShouldBe([
            new ScenePointer(280, 417, UiStyles.SceneViewportWidth, UiStyles.SceneViewportHeight),
            new ScenePointer(320, 450, UiStyles.SceneViewportWidth, UiStyles.SceneViewportHeight)
        ]);
    }

    [Fact]
    public void UpdatePointerHover_WhenNoMainCursor_DoesNotRaiseScenePointerMoved()
    {
        FrameworkElement.MainCursor = null!;
        var raised = false;
        _sut.ScenePointerMoved += _ => raised = true;

        _sut.UpdatePointerHover();

        raised.ShouldBeFalse();
    }

    [Fact]
    public void UpdatePointerHover_AfterSceneExtentChange_RaisesScenePointerMovedInViewportCoordinates()
    {
        _sut.SetSceneExtent(2200, 1600);
        _cursor.XRespectingGumZoomAndBounds().Returns(120f);
        _cursor.YRespectingGumZoomAndBounds().Returns(90f);
        ScenePointer? pointer = null;
        _sut.ScenePointerMoved += value => pointer = value;

        _sut.UpdatePointerHover();

        _sut.SceneScale.ShouldBe(0.5);
        pointer.ShouldBe(new ScenePointer(120, 90, UiStyles.SceneViewportWidth, UiStyles.SceneViewportHeight));
    }

    [Theory]
    [InlineData(0, 1600)]
    [InlineData(2200, 0)]
    [InlineData(-2200, 1600)]
    public void SetSceneExtent_WithNonPositiveDimension_KeepsPreviousProjection(
        double width,
        double height)
    {
        _sut.SetSceneExtent(2200, 1600);

        _sut.SetSceneExtent(width, height);

        _sut.SceneScale.ShouldBe(0.5);
    }

    [Fact]
    public void SetSceneSprites_WhenSpriteMoves_ReusesImageAndUpdatesLayout()
    {
        _sut.SetSceneExtent(2200, 1600);
        _sut.SetSceneSprites([
            new SceneSpriteVisualState(
                "sprite.test.bus",
                new SceneCoordinate(0, 10),
                100,
                50)
        ]);
        var image = HeadlessGumForms.Descendants(_sut.Root)
            .OfType<Image>()
            .Single(candidate => HeadlessGumForms.GetAppliedSource(candidate) == "sprite.test.bus");

        _sut.SetSceneSprites([
            new SceneSpriteVisualState(
                "sprite.test.bus",
                new SceneCoordinate(40, 10),
                100,
                50)
        ]);

        var updated = HeadlessGumForms.Descendants(_sut.Root)
            .OfType<Image>()
            .Single(candidate => HeadlessGumForms.GetAppliedSource(candidate) == "sprite.test.bus");
        updated.ShouldBeSameAs(image);
        ((double)updated.X).ShouldBe(20, 0.001);
        ((double)updated.Y).ShouldBe(5, 0.001);
        HeadlessGumForms.GetAppliedSource(updated).ShouldBe("sprite.test.bus");
    }

    [Fact]
    public void Advance_WhenSpriteHasAnimationFrames_CyclesVisibleAndHiddenFrames()
    {
        _sut.SetSceneSprites([
            new SceneSpriteVisualState(
                "sprite.smoke.1",
                new SceneCoordinate(10, 20),
                88,
                76,
                FrameKeys: [null, "sprite.smoke.1", "sprite.smoke.2", "sprite.smoke.3"],
                FrameDuration: TimeSpan.FromMilliseconds(250))
        ]);
        var image = SpriteImages().ShouldHaveSingleItem();
        image.IsVisible.ShouldBeFalse();

        _sut.Advance(TimeSpan.FromMilliseconds(250));
        image.IsVisible.ShouldBeTrue();
        HeadlessGumForms.GetAppliedSource(image).ShouldBe("sprite.smoke.1");

        _sut.Advance(TimeSpan.FromMilliseconds(250));
        HeadlessGumForms.GetAppliedSource(image).ShouldBe("sprite.smoke.2");

        _sut.Advance(TimeSpan.FromMilliseconds(250));
        HeadlessGumForms.GetAppliedSource(image).ShouldBe("sprite.smoke.3");

        _sut.Advance(TimeSpan.FromMilliseconds(250));
        image.IsVisible.ShouldBeFalse();

        _sut.Advance(TimeSpan.FromMilliseconds(500));
        image.IsVisible.ShouldBeTrue();
        HeadlessGumForms.GetAppliedSource(image).ShouldBe("sprite.smoke.2");
    }

    [Fact]
    public void Advance_WhenSpriteFrameElapsedBelowDuration_KeepsCurrentFrame()
    {
        _sut.SetSceneSprites([
            new SceneSpriteVisualState(
                "sprite.smoke.1",
                new SceneCoordinate(10, 20),
                88,
                76,
                FrameKeys: ["sprite.smoke.1", "sprite.smoke.2"],
                FrameDuration: TimeSpan.FromMilliseconds(250))
        ]);
        var image = SpriteImages().ShouldHaveSingleItem();

        _sut.Advance(TimeSpan.FromMilliseconds(100));

        HeadlessGumForms.GetAppliedSource(image).ShouldBe("sprite.smoke.1");
        _sut.Advance(TimeSpan.FromMilliseconds(150));

        HeadlessGumForms.GetAppliedSource(image).ShouldBe("sprite.smoke.2");
    }

    [Fact]
    public void SetSceneSprites_WhenFrameKeysAdded_RebuildsSpriteImage()
    {
        _sut.SetSceneSprites([
            new SceneSpriteVisualState("sprite.test", new SceneCoordinate(0, 0), 10, 10)
        ]);
        var original = SpriteImages().ShouldHaveSingleItem();

        _sut.SetSceneSprites([
            new SceneSpriteVisualState(
                "sprite.test",
                new SceneCoordinate(0, 0),
                10,
                10,
                FrameKeys: ["sprite.frame.1", "sprite.frame.2"],
                FrameDuration: TimeSpan.FromMilliseconds(250))
        ]);

        var updated = SpriteImages().ShouldHaveSingleItem();
        updated.ShouldNotBeSameAs(original);
        HeadlessGumForms.GetAppliedSource(updated).ShouldBe("sprite.frame.1");
    }

    [Fact]
    public void SetSceneSprites_WhenFrameKeyCountChanges_RebuildsSpriteImage()
    {
        _sut.SetSceneSprites([
            new SceneSpriteVisualState(
                "sprite.test",
                new SceneCoordinate(0, 0),
                10,
                10,
                FrameKeys: ["sprite.frame.1", "sprite.frame.2"],
                FrameDuration: TimeSpan.FromMilliseconds(250))
        ]);
        var original = SpriteImages().ShouldHaveSingleItem();

        _sut.SetSceneSprites([
            new SceneSpriteVisualState(
                "sprite.test",
                new SceneCoordinate(0, 0),
                10,
                10,
                FrameKeys: ["sprite.frame.1"],
                FrameDuration: TimeSpan.FromMilliseconds(250))
        ]);

        var updated = SpriteImages().ShouldHaveSingleItem();
        updated.ShouldNotBeSameAs(original);
        HeadlessGumForms.GetAppliedSource(updated).ShouldBe("sprite.frame.1");
    }

    [Fact]
    public void SetSceneSprites_WhenFrameKeyContentsChange_RebuildsSpriteImage()
    {
        _sut.SetSceneSprites([
            new SceneSpriteVisualState(
                "sprite.test",
                new SceneCoordinate(0, 0),
                10,
                10,
                FrameKeys: ["sprite.frame.1", "sprite.frame.2"],
                FrameDuration: TimeSpan.FromMilliseconds(250))
        ]);
        var original = SpriteImages().ShouldHaveSingleItem();

        _sut.SetSceneSprites([
            new SceneSpriteVisualState(
                "sprite.test",
                new SceneCoordinate(0, 0),
                10,
                10,
                FrameKeys: ["sprite.frame.1", "sprite.frame.3"],
                FrameDuration: TimeSpan.FromMilliseconds(250))
        ]);

        var updated = SpriteImages().ShouldHaveSingleItem();
        updated.ShouldNotBeSameAs(original);
        HeadlessGumForms.GetAppliedSource(updated).ShouldBe("sprite.frame.1");
    }

    [Fact]
    public void SetSceneSprites_WhenFrameKeysHaveEqualContents_ReusesSpriteImage()
    {
        _sut.SetSceneSprites([
            new SceneSpriteVisualState(
                "sprite.test",
                new SceneCoordinate(0, 0),
                10,
                10,
                FrameKeys: ["sprite.frame.1", "sprite.frame.2"],
                FrameDuration: TimeSpan.FromMilliseconds(250))
        ]);
        var original = SpriteImages().ShouldHaveSingleItem();

        _sut.SetSceneSprites([
            new SceneSpriteVisualState(
                "sprite.test",
                new SceneCoordinate(0, 0),
                10,
                10,
                FrameKeys: ["sprite.frame.1", "sprite.frame.2"],
                FrameDuration: TimeSpan.FromMilliseconds(250))
        ]);

        var updated = SpriteImages().ShouldHaveSingleItem();
        updated.ShouldBeSameAs(original);
        HeadlessGumForms.GetAppliedSource(updated).ShouldBe("sprite.frame.1");
    }

    [Fact]
    public void SetHotspots_WithEmptyShapePoints_PlacesRegionAtOrigin()
    {
        var root = _sut.Root.ShouldBeOfType<Panel>();
        var sceneCanvas = root.Visual.Children[0];

        _sut.SetHotspots([
            new HotspotVisualState(
                "hotspot.empty",
                null,
                true,
                true,
                true,
                1,
                [])
        ]);

        var hotspotLayer = sceneCanvas.Children.OfType<InteractiveGue>()
            .Single(child => child.IsInputBlocked);
        var region = hotspotLayer.Children.ShouldHaveSingleItem();

        region.X.ShouldBe(0f);
        region.Y.ShouldBe(0f);
        region.Width.ShouldBe(1f);
        region.Height.ShouldBe(1f);
    }

    [Fact]
    public void SetActors_WithMovingActor_LaysOutAndAnimatesFrames()
    {
        var frames = new[] { "actor.policeman.walk.1", "actor.policeman.walk.2" };
        _sut.SetActors([
            new SceneActorVisualState(
                "actor.policeman",
                new SceneCoordinate(400, 600),
                "actor.policeman.walk.right",
                frames,
                140,
                348,
                0.9,
                true)
        ]);

        var image = ActorImages().ShouldHaveSingleItem();
        image.IsVisible.ShouldBeTrue();
        ((double)image.X).ShouldBe(330, 0.001);
        ((double)image.Y).ShouldBe(286.8, 0.01);
        image.Width.ShouldBe(140f);
        image.Height.ShouldBe(348f);
        HeadlessGumForms.GetAppliedSource(image).ShouldBe(frames[0]);

        _sut.Advance(TimeSpan.Zero);
        HeadlessGumForms.GetAppliedSource(image).ShouldBe(frames[0]);

        _sut.Advance(TimeSpan.FromSeconds(0.1));
        HeadlessGumForms.GetAppliedSource(image).ShouldBe(frames[0]);

        _sut.Advance(TimeSpan.FromSeconds(0.05));
        HeadlessGumForms.GetAppliedSource(image).ShouldBe(frames[1]);

        _sut.SetActors([
            new SceneActorVisualState(
                "actor.policeman",
                new SceneCoordinate(400, 600),
                "actor.policeman.walk.left",
                frames,
                140,
                348,
                0.9,
                true)
        ]);
        HeadlessGumForms.GetAppliedSource(image).ShouldBe(frames[0]);

        _sut.SetSceneExtent(2200, 1600);
        image.Width.ShouldBe(70f);
        image.Height.ShouldBe(174f);
        ((double)image.X).ShouldBe(165, 0.001);
        ((double)image.Y).ShouldBe(143.4, 0.01);
    }

    [Fact]
    public void SetActors_WhenActorCountShrinks_RemovesExtraImages()
    {
        _sut.SetActors([
            new SceneActorVisualState(
                "actor.first",
                new SceneCoordinate(100, 100),
                "anim.first",
                ["frame.first"],
                20,
                20,
                1,
                false),
            new SceneActorVisualState(
                "actor.second",
                new SceneCoordinate(200, 200),
                "anim.second",
                ["frame.second"],
                20,
                20,
                1,
                false)
        ]);

        _sut.SetActors([
            new SceneActorVisualState(
                "actor.first",
                new SceneCoordinate(100, 100),
                "anim.first",
                ["frame.first"],
                20,
                20,
                1,
                false)
        ]);

        var image = ActorImages().ShouldHaveSingleItem();
        image.IsVisible.ShouldBeTrue();
        HeadlessGumForms.GetAppliedSource(image).ShouldBe("frame.first");
    }

    [Fact]
    public void SetActors_WithNoFrames_HidesActorImage()
    {
        _sut.SetActors([
            new SceneActorVisualState(
                "actor.empty",
                new SceneCoordinate(100, 100),
                "anim.empty",
                [],
                20,
                20,
                1,
                false)
        ]);

        var image = ActorImages().ShouldHaveSingleItem();

        image.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void SetSceneExtent_WhenActorHasNoFrames_KeepsActorImageHidden()
    {
        _sut.SetActors([
            new SceneActorVisualState(
                "actor.empty",
                new SceneCoordinate(100, 100),
                "anim.empty",
                [],
                20,
                20,
                1,
                false)
        ]);

        _sut.SetSceneExtent(2200, 1600);

        var image = ActorImages().ShouldHaveSingleItem();
        image.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void Advance_WhenActorIsStationaryOrHasSingleFrame_DoesNotAdvanceFrames()
    {
        var stationaryFrames = new[] { "stationary.1", "stationary.2" };
        _sut.SetActors([
            new SceneActorVisualState(
                "actor.stationary",
                new SceneCoordinate(100, 100),
                "anim.stationary",
                stationaryFrames,
                20,
                20,
                1,
                false),
            new SceneActorVisualState(
                "actor.single",
                new SceneCoordinate(200, 100),
                "anim.single",
                ["single.1"],
                20,
                20,
                1,
                true)
        ]);
        var images = ActorImages();

        _sut.Advance(TimeSpan.FromSeconds(1));

        HeadlessGumForms.GetAppliedSource(images[0]).ShouldBe(stationaryFrames[0]);
        HeadlessGumForms.GetAppliedSource(images[1]).ShouldBe("single.1");
    }

    [Fact]
    public void SetActors_WhenActorFeetAreLowerThanHero_RendersActorAboveHero()
    {
        _sut.SetHero(new HeroVisualState(
            new SceneCoordinate(300, 600),
            "down",
            "hero.idle",
            ["hero.frame"],
            true,
            false));
        _sut.SetActors([
            new SceneActorVisualState(
                "actor.policeman",
                new SceneCoordinate(300, 700),
                "actor.policeman.walk",
                ["actor.frame"],
                140,
                348,
                0.9,
                false)
        ]);

        var images = CharacterImages();
        var heroIndex = images.IndexOf(images.Single(image => image.Name == "Hero"));
        var actorIndex = images.IndexOf(images.Single(image => image.Name != "Hero"));

        actorIndex.ShouldBeGreaterThan(heroIndex);
    }

    [Fact]
    public void SetCharacters_WhenBothMovePastEachOther_ReordersZOnEachUpdate()
    {
        _sut.SetHero(new HeroVisualState(
            new SceneCoordinate(300, 600),
            "down",
            "hero.idle",
            ["hero.frame"],
            true,
            false));
        _sut.SetActors([PolicemanAt(700)]);

        var images = CharacterImages();
        var hero = images.Single(image => image.Name == "Hero");
        var actor = images.Single(image => image.Name != "Hero");
        images.IndexOf(actor).ShouldBeGreaterThan(images.IndexOf(hero));

        _sut.SetHero(new HeroVisualState(
            new SceneCoordinate(300, 800),
            "down",
            "hero.idle",
            ["hero.frame"],
            true,
            false));
        images = CharacterImages();
        images.IndexOf(hero).ShouldBeGreaterThan(images.IndexOf(actor));

        _sut.SetActors([PolicemanAt(900)]);
        images = CharacterImages();
        images.IndexOf(actor).ShouldBeGreaterThan(images.IndexOf(hero));
    }

    [Fact]
    public void SceneBinder_WhenHeroAndActorMovePastEachOther_ReordersCharactersDynamically()
    {
        var game = TestUiFactory.CreateGame();
        var hero = game.Session.State.Actors[Actors.Hero];
        var policeman = game.Session.State.Actors[Actors.Policeman];
        policeman.Scene = Scenes.HomeHall;
        policeman.Visible = true;
        policeman.Position = new ScenePoint(600, 700);
        hero.Position = new ScenePoint(600, 600);
        game.Scene.RefreshFromSession();
        using var binder = new SceneBinder(game, new SceneUiCommands(game.Scene), _sut);
        binder.Attach();

        var images = CharacterImages();
        var heroImage = images.Single(image => image.Name == "Hero");
        var actorImage = images.Single(image => image.Name != "Hero");
        images.IndexOf(actorImage).ShouldBeGreaterThan(images.IndexOf(heroImage));

        hero.Position = new ScenePoint(600, 800);
        game.Update(TimeSpan.Zero);
        images = CharacterImages();
        images.IndexOf(heroImage).ShouldBeGreaterThan(images.IndexOf(actorImage));

        policeman.Position = new ScenePoint(600, 900);
        game.Update(TimeSpan.Zero);
        images = CharacterImages();
        images.IndexOf(actorImage).ShouldBeGreaterThan(images.IndexOf(heroImage));
    }

    private static SceneActorVisualState PolicemanAt(double feetY) =>
        new(
            "actor.policeman",
            new SceneCoordinate(300, feetY),
            "actor.policeman.walk",
            ["actor.frame"],
            140,
            348,
            0.9,
            false);

    [Fact]
    public void SetActors_WhenTallerActorBottomEdgeIsLowerThanHero_RendersActorAboveHero()
    {
        _sut.SetHero(new HeroVisualState(
            new SceneCoordinate(300, 698),
            "down",
            "hero.idle",
            ["hero.frame"],
            true,
            false));
        _sut.SetActors([
            new SceneActorVisualState(
                "actor.policeman",
                new SceneCoordinate(300, 690),
                "actor.policeman.walk",
                ["actor.frame"],
                140,
                348,
                0.9,
                false)
        ]);

        var images = CharacterImages();
        var heroIndex = images.IndexOf(images.Single(image => image.Name == "Hero"));
        var actorIndex = images.IndexOf(images.Single(image => image.Name != "Hero"));

        actorIndex.ShouldBeGreaterThan(heroIndex);
    }

    [Fact]
    public void SetHero_WhenHeroFeetAreLowerThanActor_RendersHeroAboveActor()
    {
        _sut.SetActors([
            new SceneActorVisualState(
                "actor.policeman",
                new SceneCoordinate(300, 600),
                "actor.policeman.walk",
                ["actor.frame"],
                140,
                348,
                0.9,
                false)
        ]);
        _sut.SetHero(new HeroVisualState(
            new SceneCoordinate(300, 700),
            "down",
            "hero.idle",
            ["hero.frame"],
            true,
            false));

        var images = CharacterImages();
        var heroIndex = images.IndexOf(images.Single(image => image.Name == "Hero"));
        var actorIndex = images.IndexOf(images.Single(image => image.Name != "Hero"));

        heroIndex.ShouldBeGreaterThan(actorIndex);
    }

    private List<Image> SpriteImages()
    {
        var root = _sut.Root.ShouldBeOfType<Panel>();
        var sceneCanvas = root.Visual.Children[0];
        var spriteLayer = sceneCanvas.Children.OfType<InteractiveGue>().ElementAt(1);
        return spriteLayer.Children
            .OfType<InteractiveGue>()
            .Select(child => child.FormsControlAsObject)
            .OfType<Image>()
            .ToList();
    }

    private List<Image> ActorImages() =>
        ActorLayer().Children
            .OfType<InteractiveGue>()
            .Select(child => child.FormsControlAsObject)
            .OfType<Image>()
            .Where(image => image.Name != "Hero")
            .ToList();

    private List<Image> CharacterImages() =>
        ActorLayer().Children
            .OfType<InteractiveGue>()
            .Select(child => child.FormsControlAsObject)
            .OfType<Image>()
            .ToList();

    private InteractiveGue ActorLayer()
    {
        var root = _sut.Root.ShouldBeOfType<Panel>();
        var sceneCanvas = root.Visual.Children[0];
        return sceneCanvas.Children.OfType<InteractiveGue>().ElementAt(2);
    }

    private sealed class HeadlessTextStyleElement : GraphicalUiElement
    {
        public HeadlessTextStyleElement(IRenderable renderable, string name)
            : base(renderable, null)
        {
            Name = name;
            AddToManagers(ISystemManagers.Default, null);
            HorizontalAlignment = HorizontalAlignment.Left;
            VerticalAlignment = VerticalAlignment.Top;
        }

        public HorizontalAlignment HorizontalAlignment { get; set; }

        public VerticalAlignment VerticalAlignment { get; set; }
    }
}
