using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;

namespace Sanet.Vovachka.UI.Tests;

public class SceneCoordinateMapperTests
{
    [Fact]
    public void MapToScene_ViewportPoint_MapsProportionallyToSceneSpace()
    {
        var point = SceneCoordinateMapper.MapToScene(200, 150, 800, 600, 800, 600);

        point.ShouldBe(new SceneCoordinate(200, 150));
    }

    [Fact]
    public void MapToScene_OutOfBoundsPoint_IsClampedToSceneBounds()
    {
        var low = SceneCoordinateMapper.MapToScene(-100, -100, 800, 600, 800, 600);
        var high = SceneCoordinateMapper.MapToScene(1000, 900, 800, 600, 800, 600);

        low.ShouldBe(new SceneCoordinate(0, 0));
        high.ShouldBe(new SceneCoordinate(800, 600));
    }

    [Fact]
    public void MapToScene_NonPositiveViewportOrSceneSize_ReturnsOrigin()
    {
        var point = SceneCoordinateMapper.MapToScene(100, 100, 0, 600, 800, 600);

        point.ShouldBe(new SceneCoordinate(0, 0));
    }
}
