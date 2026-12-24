using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using RenderingLibrary.Graphics;
using Sanet.Vovachka.UI.Components;

namespace Sanet.Vovachka.UI.Tests;

public class OverlayPanelTests
{
    [Fact]
    public void AttachBackground_WithExistingControl_ParentsBackgroundAndPlacesItFirst()
    {
        var panel = new OverlayPanel();
        var control = new Panel();
        panel.AddChild(control);
        var background = new InteractiveGue();

        panel.AttachBackground(background);

        background.Parent.ShouldBeSameAs(panel.Visual);
        panel.Visual.Children.IndexOf(background).ShouldBe(0);
        panel.Visual.Children.IndexOf(control.Visual).ShouldBe(1);
    }

    [Fact]
    public void AttachBackground_WhenCalledTwice_DoesNotDuplicateAndKeepsBackgroundFirst()
    {
        var panel = new OverlayPanel();
        var control = new Panel();
        panel.AddChild(control);
        var background = new InteractiveGue();
        panel.AttachBackground(background);
        panel.Visual.Children.Move(0, 1);

        panel.AttachBackground(background);

        background.Parent.ShouldBeSameAs(panel.Visual);
        panel.Visual.Children.Count(child => ReferenceEquals(child, background)).ShouldBe(1);
        panel.Visual.Children.IndexOf(background).ShouldBe(0);
    }

    [Fact]
    public void AttachBackground_InOffsetPanel_FillsPanelBounds()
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
        var background = new InteractiveGue(new InvisibleRenderable())
        {
            WidthUnits = DimensionUnitType.RelativeToParent,
            Width = 0,
            HeightUnits = DimensionUnitType.RelativeToParent,
            Height = 0
        };
        panel.AttachBackground(background);

        root.Visual.UpdateLayout();

        background.AbsoluteLeft.ShouldBe(260f);
        background.AbsoluteTop.ShouldBe(130f);
        background.AbsoluteWidth.ShouldBe(760f);
        background.AbsoluteHeight.ShouldBe(540f);
    }
}
