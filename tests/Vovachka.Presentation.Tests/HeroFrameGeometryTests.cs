using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.Presentation.Tests;

public class HeroFrameGeometryTests
{
    [Fact]
    public void Constants_UseLegacyLogicalFrameDimensionsAndFootAnchor()
    {
        HeroFrameGeometry.FrameWidth.ShouldBe(86);
        HeroFrameGeometry.FrameHeight.ShouldBe(170);
        HeroFrameGeometry.FootAnchorRatio.ShouldBe(0.95);
    }

    [Fact]
    public void MapTopLeft_CentersFrameHorizontallyAndAnchorsFoot()
    {
        var topLeft = HeroFrameGeometry.MapTopLeft(new SceneCoordinate(588, 646));

        topLeft.ShouldBe(new SceneCoordinate(545, 484.5));
    }

    [Fact]
    public void Contains_PointInsideOrOnFrameBoundary_ReturnsTrue()
    {
        var anchor = new SceneCoordinate(588, 646);

        HeroFrameGeometry.Contains(anchor, new SceneCoordinate(588, 600)).ShouldBeTrue();
        HeroFrameGeometry.Contains(anchor, new SceneCoordinate(545, 484.5)).ShouldBeTrue();
        HeroFrameGeometry.Contains(anchor, new SceneCoordinate(631, 654.5)).ShouldBeTrue();
    }

    [Fact]
    public void Contains_PointOutsideFrame_ReturnsFalse()
    {
        var anchor = new SceneCoordinate(588, 646);

        HeroFrameGeometry.Contains(anchor, new SceneCoordinate(544, 600)).ShouldBeFalse();
        HeroFrameGeometry.Contains(anchor, new SceneCoordinate(632, 600)).ShouldBeFalse();
        HeroFrameGeometry.Contains(anchor, new SceneCoordinate(588, 484)).ShouldBeFalse();
        HeroFrameGeometry.Contains(anchor, new SceneCoordinate(588, 655)).ShouldBeFalse();
    }
}
