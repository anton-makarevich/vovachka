using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;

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
    public void MapTopLeft_WithFittedViewport_SubtractsScaledHalfWidthAndNinetyPercentHeight()
    {
        var viewport = SceneViewportProjection.Fit(800, 600, 1100, 800);
        var topLeft = HeroSpriteLayout.MapTopLeft(
            new SceneCoordinate(588, 646),
            1100,
            800,
            viewport.Width,
            viewport.Height);

        topLeft.X.ShouldBe(545d * viewport.Scale, 0.0001);
        topLeft.Y.ShouldBe(493d * viewport.Scale, 0.0001);
    }

    [Fact]
    public void MapTopLeft_WithBottomEdgeSpawn_InFittedViewport_KeepsHeroFrameInsideScene()
    {
        var viewport = SceneViewportProjection.Fit(800, 600, 1100, 800);
        var topLeft = HeroSpriteLayout.MapTopLeft(
            new SceneCoordinate(174, 768),
            1100,
            800,
            viewport.Width,
            viewport.Height);

        topLeft.X.ShouldBe(131d * viewport.Scale, 0.0001);
        topLeft.Y.ShouldBe(615d * viewport.Scale, 0.0001);
        (topLeft.Y + (HeroSpriteLayout.FrameHeight * viewport.Scale))
            .ShouldBeLessThanOrEqualTo(viewport.Height + 0.0001);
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
