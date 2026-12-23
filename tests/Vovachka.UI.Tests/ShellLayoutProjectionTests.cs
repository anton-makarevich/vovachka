using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Tests;

public class ShellLayoutProjectionTests
{
    [Fact]
    public void Calculate_Base1280x800_MapsLogicalSceneOneToOneIntoViewportAndRail()
    {
        var layout = ShellLayoutProjection.Calculate(
            UiStyles.DesignWidth,
            UiStyles.DesignHeight,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);

        layout.Shell.ShouldBe(new LayoutRect(0, 0, 1280, 800));
        layout.SceneViewport.ShouldBe(new LayoutRect(0, 0, 1100, 800));
        layout.SideRail.ShouldBe(new LayoutRect(1100, 0, 180, 800));
        layout.SceneContent.ShouldBe(new LayoutRect(0, 0, 1100, 800));
        layout.ShellScale.ShouldBe(1, 0.0001);
        layout.SceneScale.ShouldBe(1, 0.0001);
        layout.SceneSurfaceScale.ShouldBe(1, 0.0001);
        layout.PointerMapping.ShouldBe(new ShellPointerMapping(0, 0, 1, 1));
    }

    [Fact]
    public void Calculate_WideSurface_LetterboxesShellAndScalesLogicalSceneByShellScale()
    {
        var layout = ShellLayoutProjection.Calculate(1600, 900, UiStyles.SceneWidth, UiStyles.SceneHeight);

        layout.ShellScale.ShouldBe(1.125, 0.0001);
        layout.Shell.ShouldBe(new LayoutRect(80, 0, 1440, 900));
        layout.SceneViewport.ShouldBe(new LayoutRect(80, 0, 1237.5, 900));
        layout.SideRail.ShouldBe(new LayoutRect(1317.5, 0, 202.5, 900));
        layout.SceneContent.ShouldBe(new LayoutRect(80, 0, 1237.5, 900));
        layout.SceneScale.ShouldBe(1, 0.0001);
        layout.SceneSurfaceScale.ShouldBe(1.125, 0.0001);
        layout.PointerMapping.ShouldBe(new ShellPointerMapping(80, 0, 1.125, 1.125));
    }

    [Fact]
    public void Calculate_TallSurface_PillarboxesShellAndScalesLogicalSceneByShellScale()
    {
        var layout = ShellLayoutProjection.Calculate(1024, 768, UiStyles.SceneWidth, UiStyles.SceneHeight);

        layout.ShellScale.ShouldBe(0.8, 0.0001);
        layout.Shell.ShouldBe(new LayoutRect(0, 64, 1024, 640));
        layout.SceneViewport.ShouldBe(new LayoutRect(0, 64, 880, 640));
        layout.SideRail.ShouldBe(new LayoutRect(880, 64, 144, 640));
        layout.SceneContent.ShouldBe(new LayoutRect(0, 64, 880, 640));
        layout.SceneScale.ShouldBe(1, 0.0001);
        layout.SceneSurfaceScale.ShouldBe(0.8, 0.0001);
        layout.PointerMapping.ShouldBe(new ShellPointerMapping(0, 64, 0.8, 0.8));
    }

    [Fact]
    public void Calculate_NonPositiveSurface_ReturnsSafeFallback()
    {
        var layout = ShellLayoutProjection.Calculate(0, 600, UiStyles.SceneWidth, UiStyles.SceneHeight);

        layout.Shell.ShouldBe(new LayoutRect(0, 0, 0, 600));
        layout.SceneViewport.ShouldBe(new LayoutRect(0, 0, 0, 0));
        layout.SideRail.ShouldBe(new LayoutRect(0, 0, 0, 0));
        layout.SceneContent.ShouldBe(new LayoutRect(0, 0, 0, 0));
        layout.ShellScale.ShouldBe(1);
        layout.SceneScale.ShouldBe(1);
        layout.SceneSurfaceScale.ShouldBe(1);
        layout.PointerMapping.ShouldBe(new ShellPointerMapping(0, 0, 1, 1));
    }
}
