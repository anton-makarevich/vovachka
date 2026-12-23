using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Tests;

public class HeroSpriteLayoutTests
{
    [Fact]
    public void Frame_UsesLogicalHeroDimensionsAndFootAnchor()
    {
        HeroSpriteLayout.FrameWidth.ShouldBe(86);
        HeroSpriteLayout.FrameHeight.ShouldBe(170);
        HeroSpriteLayout.FootAnchorRatio.ShouldBe(0.9);
    }

    [Fact]
    public void MapTopLeft_WithBaseShellViewport_SubtractsHalfWidthAndNinetyPercentHeight()
    {
        var viewport = SceneViewportProjection.Fit(
            UiStyles.SceneViewportWidth,
            UiStyles.SceneViewportHeight,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);
        var topLeft = HeroSpriteLayout.MapTopLeft(
            new SceneCoordinate(588, 646),
            1100,
            800,
            viewport.Width,
            viewport.Height);

        viewport.ShouldBe(new SceneViewportLayout(0, 0, 1100, 800, 1));
        topLeft.ShouldBe(new SceneCoordinate(545, 493));
    }

    [Fact]
    public void MapTopLeft_WithBottomEdgeSpawn_KeepsHeroFrameInsideScene()
    {
        var viewport = SceneViewportProjection.Fit(
            UiStyles.SceneViewportWidth,
            UiStyles.SceneViewportHeight,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);
        var topLeft = HeroSpriteLayout.MapTopLeft(
            new SceneCoordinate(174, 768),
            1100,
            800,
            viewport.Width,
            viewport.Height);

        topLeft.ShouldBe(new SceneCoordinate(131, 615));
        (topLeft.Y + HeroSpriteLayout.FrameHeight).ShouldBeLessThanOrEqualTo(800);
    }

    [Fact]
    public void MapTopLeft_WithScaledViewport_ScalesAnchorAndHeroFrame()
    {
        var topLeft = HeroSpriteLayout.MapTopLeft(
            new SceneCoordinate(588, 646),
            1100,
            800,
            2200,
            1600);

        topLeft.ShouldBe(new SceneCoordinate(1090, 986));
    }
}
