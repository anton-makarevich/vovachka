using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class HotspotViewModelTests
{
    [Fact]
    public void Constructor_ProjectsDefinitionShapeAndApproachCoordinates()
    {
        var shape = new ScenePolygon(
        [
            new ScenePoint(0, 0),
            new ScenePoint(100, 0),
            new ScenePoint(100, 100),
            new ScenePoint(0, 100)
        ]);
        var definition = new HotspotDefinition(
            new HotspotId("hotspot.test"),
            new SceneId("scene.test"),
            shape,
            new ScenePoint(10, 20),
            25,
            Priority: 7,
            Name: new TextKey("text.test.name"),
            CursorKey: "cursor.test");

        var sut = new HotspotViewModel(definition, true, false, "Name");

        sut.IdValue.ShouldBe("hotspot.test");
        sut.Scene.ShouldBe(new SceneId("scene.test"));
        sut.Shape.ShouldBe(shape);
        sut.ShapePoints.Count.ShouldBe(4);
        sut.ShapePoints[0].ShouldBe(new SceneCoordinate(0, 0));
        sut.ApproachPoint.ShouldBe(new ScenePoint(10, 20));
        sut.ApproachPosition.ShouldBe(new SceneCoordinate(10, 20));
        sut.InteractionRange.ShouldBe(25);
        sut.Priority.ShouldBe(7);
        sut.NameKey.ShouldBe(new TextKey("text.test.name"));
        sut.Name.ShouldBe("Name");
        sut.CursorKey.ShouldBe("cursor.test");
        sut.IsVisible.ShouldBeTrue();
        sut.IsEnabled.ShouldBeFalse();
        sut.IsClickable.ShouldBeFalse();
        sut.Contains(new ScenePoint(50, 50)).ShouldBeTrue();
    }

    [Fact]
    public void Constructor_WithoutApproachPoint_LeavesApproachPositionNull()
    {
        var definition = new HotspotDefinition(
            new HotspotId("hotspot.test.no-approach"),
            new SceneId("scene.test"),
            new ScenePolygon(
            [
                new ScenePoint(0, 0),
                new ScenePoint(10, 0),
                new ScenePoint(10, 10)
            ]));

        var sut = new HotspotViewModel(definition, true, true, null);

        sut.ApproachPoint.ShouldBeNull();
        sut.ApproachPosition.ShouldBeNull();
        sut.IsClickable.ShouldBeTrue();
    }
}
