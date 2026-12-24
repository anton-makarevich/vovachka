using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Tests;

public class ShellPointerMappingTests
{
    [Fact]
    public void MapToScene_BaseShell_MapsLogicalScenePointOneToOne()
    {
        var mapping = new ShellPointerMapping(0, 0, 1, 1);

        var point = mapping.MapToScene(600, 300, UiStyles.SceneWidth, UiStyles.SceneHeight);

        point.ShouldBe(new SceneCoordinate(600, 300));
    }

    [Fact]
    public void MapToScene_LetterboxedSurface_AppliesShellOffsetAndScale()
    {
        var mapping = new ShellPointerMapping(80, 0, 1.125, 1.125);

        var point = mapping.MapToScene(
            80 + (600 * 1.125),
            300 * 1.125,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);

        point.ShouldBe(new SceneCoordinate(600, 300));
    }

    [Fact]
    public void MapToScene_PointOutsideSceneContent_IsClampedToSceneBounds()
    {
        var mapping = new ShellPointerMapping(0, 64, 0.8, 0.8);

        var low = mapping.MapToScene(-100, 0, UiStyles.SceneWidth, UiStyles.SceneHeight);
        var high = mapping.MapToScene(2000, 900, UiStyles.SceneWidth, UiStyles.SceneHeight);

        low.ShouldBe(new SceneCoordinate(0, 0));
        high.ShouldBe(new SceneCoordinate(1100, 800));
    }

    [Fact]
    public void MapToScene_NonPositiveScaleOrSceneSize_ReturnsOrigin()
    {
        var mapping = new ShellPointerMapping(0, 0, 0, 1);

        var point = mapping.MapToScene(100, 100, UiStyles.SceneWidth, UiStyles.SceneHeight);

        point.ShouldBe(new SceneCoordinate(0, 0));
    }
}
