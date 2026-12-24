using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Tests;

public class OverlayPanelTests
{
    [Fact]
    public void Constructor_DefaultBackground_ParentsToPanelAndPlacesItBehindControls()
    {
        var panel = new OverlayPanel();
        var control = new Panel();
        panel.AddChild(control);

        var background = panel.Visual.Children[0];

        panel.Visual.Children.Count(child => child.Name == "OverlayPanelBackground").ShouldBe(1);
        background.Parent.ShouldBeSameAs(panel.Visual);
        panel.Visual.Children.IndexOf(background).ShouldBe(0);
        panel.Visual.Children.IndexOf(control.Visual).ShouldBe(1);
    }

    [Fact]
    public void Constructor_DefaultBackground_UsesOverlayPanelStyleDefault()
    {
        var panel = new OverlayPanel();
        var background = panel.Visual.Children[0];

        background.TryGetProperty("Fill", out var fill).ShouldBeTrue();
        fill.ShouldBe(OverlayPanelStyle.Default.Fill);
        background.TryGetProperty("Border", out var border).ShouldBeTrue();
        border.ShouldBe(OverlayPanelStyle.Default.Border);
        background.TryGetProperty("BorderThickness", out var thickness).ShouldBeTrue();
        thickness.ShouldBe(OverlayPanelStyle.Default.BorderThickness);
    }

    [Fact]
    public void Constructor_DefaultBackground_IsNonInteractive()
    {
        var panel = new OverlayPanel();
        var background = (InteractiveGue)panel.Visual.Children[0];

        background.HasEvents.ShouldBeFalse();
        background.ExposeChildrenEvents.ShouldBeFalse();
    }

    [Fact]
    public void Constructor_DefaultBackground_UsesRelativeToParentBoundsAndFillsOffsetPanel()
    {
        var root = new Panel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = 1280,
            HeightUnits = DimensionUnitType.Absolute,
            Height = 800
        };
        var panel = new OverlayPanel
        {
            X = 260,
            Y = 130,
            WidthUnits = DimensionUnitType.Absolute,
            Width = 760,
            HeightUnits = DimensionUnitType.Absolute,
            Height = 540
        };
        root.AddChild(panel);
        var background = panel.Visual.Children[0];

        background.WidthUnits.ShouldBe(DimensionUnitType.RelativeToParent);
        background.Width.ShouldBe(0f);
        background.HeightUnits.ShouldBe(DimensionUnitType.RelativeToParent);
        background.Height.ShouldBe(0f);

        root.Visual.UpdateLayout();

        background.AbsoluteLeft.ShouldBe(260f);
        background.AbsoluteTop.ShouldBe(130f);
        background.AbsoluteWidth.ShouldBe(760f);
        background.AbsoluteHeight.ShouldBe(540f);
    }
}
