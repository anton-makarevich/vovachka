using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Tests;

public class HeroSpriteLayoutTests
{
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
        (topLeft.Y + HeroFrameGeometry.FrameHeight).ShouldBeLessThanOrEqualTo(800);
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

    [Theory]
    [InlineData(0, 800, 1100, 800)]
    [InlineData(1100, 0, 1100, 800)]
    [InlineData(1100, 800, 0, 800)]
    [InlineData(1100, 800, 1100, -1)]
    public void MapTopLeft_WithNonPositiveExtentOrViewport_ReturnsAnchorUnchanged(
        double sceneWidth,
        double sceneHeight,
        double viewportWidth,
        double viewportHeight)
    {
        var anchor = new SceneCoordinate(588, 646);

        var topLeft = HeroSpriteLayout.MapTopLeft(
            anchor,
            sceneWidth,
            sceneHeight,
            viewportWidth,
            viewportHeight);

        topLeft.ShouldBe(anchor);
    }
}
