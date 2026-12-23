using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;

namespace Sanet.Vovachka.UI.Tests;

public class SceneCoordinateMapperTests
{
    [Fact]
    public void MapToScene_ViewportPoint_MapsProportionallyToSceneSpace()
    {
        var point = SceneCoordinateMapper.MapToScene(400, 300, 1100, 800, 1100, 800);

        point.ShouldBe(new SceneCoordinate(400, 300));
    }

    [Fact]
    public void MapToScene_OutOfBoundsPoint_IsClampedToSceneBounds()
    {
        var low = SceneCoordinateMapper.MapToScene(-100, -100, 1100, 800, 1100, 800);
        var high = SceneCoordinateMapper.MapToScene(2000, 1800, 1100, 800, 1100, 800);

        low.ShouldBe(new SceneCoordinate(0, 0));
        high.ShouldBe(new SceneCoordinate(1100, 800));
    }

    [Fact]
    public void MapToScene_NonPositiveViewportOrSceneSize_ReturnsOrigin()
    {
        var point = SceneCoordinateMapper.MapToScene(100, 100, 0, 800, 1100, 800);

        point.ShouldBe(new SceneCoordinate(0, 0));
    }
}
