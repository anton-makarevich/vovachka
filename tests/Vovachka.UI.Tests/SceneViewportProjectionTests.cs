using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Tests;

public class SceneViewportProjectionTests
{
    [Fact]
    public void Fit_LegacyShellViewport_AspectFitsLogicalScene()
    {
        var layout = SceneViewportProjection.Fit(800, 600, UiStyles.SceneWidth, UiStyles.SceneHeight);

        layout.Scale.ShouldBe(800d / 1100d, 0.0001);
        layout.X.ShouldBe(0, 0.0001);
        layout.Y.ShouldBe((600d - (800d * layout.Scale)) / 2d, 0.0001);
        layout.Width.ShouldBe(800, 0.0001);
        layout.Height.ShouldBe(800d * layout.Scale, 0.0001);
        layout.Height.ShouldBe(581.8181818, 0.0001);
    }

    [Fact]
    public void Fit_BaseWidescreenSceneViewport_MapsLogicalSceneOneToOne()
    {
        var layout = SceneViewportProjection.Fit(
            UiStyles.SceneViewportWidth,
            UiStyles.SceneViewportHeight,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);

        layout.ShouldBe(new SceneViewportLayout(0, 0, 1100, 800, 1));
    }

    [Fact]
    public void Fit_WideViewport_NarrowerScene_AddsSideBars()
    {
        var layout = SceneViewportProjection.Fit(1100, 800, 800, 800);

        layout.Scale.ShouldBe(1, 0.0001);
        layout.X.ShouldBe(150, 0.0001);
        layout.Y.ShouldBe(0, 0.0001);
        layout.Width.ShouldBe(800, 0.0001);
        layout.Height.ShouldBe(800, 0.0001);
    }

    [Fact]
    public void Fit_TallViewport_LetterboxesSceneBalanced()
    {
        var layout = SceneViewportProjection.Fit(1100, 1200, 1100, 800);

        layout.Scale.ShouldBe(1, 0.0001);
        layout.X.ShouldBe(0, 0.0001);
        layout.Y.ShouldBe(200, 0.0001);
        layout.Width.ShouldBe(1100, 0.0001);
        layout.Height.ShouldBe(800, 0.0001);
    }

    [Fact]
    public void Fit_NonPositiveSizes_ReturnsSafeFallback()
    {
        var layout = SceneViewportProjection.Fit(0, 600, 1100, 800);

        layout.Width.ShouldBe(0);
        layout.Height.ShouldBe(600);
        layout.Scale.ShouldBe(1);
    }
}
