using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;

namespace Sanet.Vovachka.UI.Tests;

public class HeroSpriteLayoutTests
{
    [Fact]
    public void Frame_UsesRecoveredHeroArtworkDimensionsAndFootAnchor()
    {
        HeroSpriteLayout.FrameWidth.ShouldBe(43);
        HeroSpriteLayout.FrameHeight.ShouldBe(85);
        HeroSpriteLayout.FootAnchorRatio.ShouldBe(0.9);
    }

    [Fact]
    public void MapTopLeft_WithFootAnchor_SubtractsHalfWidthAndNinetyPercentHeight()
    {
        var topLeft = HeroSpriteLayout.MapTopLeft(
            new SceneCoordinate(294, 323),
            550,
            400,
            550,
            400);

        topLeft.ShouldBe(new SceneCoordinate(272.5, 246.5));
    }

    [Fact]
    public void MapTopLeft_WithBottomEdgeSpawn_KeepsHeroFrameInsideScene()
    {
        var topLeft = HeroSpriteLayout.MapTopLeft(
            new SceneCoordinate(87, 384),
            550,
            400,
            550,
            400);

        topLeft.ShouldBe(new SceneCoordinate(65.5, 307.5));
        (topLeft.Y + HeroSpriteLayout.FrameHeight).ShouldBeLessThanOrEqualTo(400);
    }

    [Fact]
    public void MapTopLeft_WithScaledViewport_ScalesAnchorAndHeroFrame()
    {
        var topLeft = HeroSpriteLayout.MapTopLeft(
            new SceneCoordinate(294, 323),
            550,
            400,
            1100,
            800);

        topLeft.ShouldBe(new SceneCoordinate(545, 493));
    }
}
