using Gum.DataTypes;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary.Graphics;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumGlobalStateCollection.Name)]
public class OverlayPanelBackgroundTests : IDisposable
{
    public OverlayPanelBackgroundTests()
    {
        HeadlessGumForms.RegisterRectangleElement();
    }

    [Fact]
    public void Constructor_WithRectangleRuntime_AddsFullSizeFilledRectangleChild()
    {
        var panel = new OverlayPanel();
        var background = panel.Visual.Children.Single(child => child.Name == "OverlayPanelBackground");

        background.Children.Count.ShouldBe(1);
        var fill = background.Children[0].ShouldBeOfType<HeadlessRectangleElement>();
        fill.Name.ShouldBe("OverlayPanelBackgroundFill");
        fill.RenderableComponent.ShouldNotBeNull();
        fill.TryGetProperty("X", out var x).ShouldBeTrue();
        x.ShouldBe(0f);
        fill.TryGetProperty("Y", out var y).ShouldBeTrue();
        y.ShouldBe(0f);
        fill.TryGetProperty("WidthUnits", out var widthUnits).ShouldBeTrue();
        widthUnits.ShouldBe(DimensionUnitType.RelativeToParent);
        fill.TryGetProperty("Width", out var width).ShouldBeTrue();
        width.ShouldBe(0f);
        fill.TryGetProperty("HeightUnits", out var heightUnits).ShouldBeTrue();
        heightUnits.ShouldBe(DimensionUnitType.RelativeToParent);
        fill.TryGetProperty("Height", out var height).ShouldBeTrue();
        height.ShouldBe(0f);
        fill.TryGetProperty("IsFilled", out var isFilled).ShouldBeTrue();
        isFilled.ShouldBe(true);
        fill.TryGetProperty("StrokeWidth", out var strokeWidth).ShouldBeTrue();
        strokeWidth.ShouldBe(OverlayPanelStyle.Default.BorderThickness);
        fill.IsFilled.ShouldBeTrue();
        fill.StrokeWidth.ShouldBe(OverlayPanelStyle.Default.BorderThickness);
    }

    [Theory]
    [InlineData("Fill", 30, 26, 22, 255)]
    [InlineData("Stroke", 120, 104, 78, 255)]
    public void Constructor_WithRectangleRuntime_AppliesStyleColorsToRectangle(
        string prefix, int red, int green, int blue, int alpha)
    {
        var panel = new OverlayPanel();
        var background = panel.Visual.Children.Single(child => child.Name == "OverlayPanelBackground");
        var fill = (HeadlessRectangleElement)background.Children[0];

        fill.TryGetProperty(prefix + "Red", out var appliedRed).ShouldBeTrue();
        appliedRed.ShouldBe(red);
        fill.TryGetProperty(prefix + "Green", out var appliedGreen).ShouldBeTrue();
        appliedGreen.ShouldBe(green);
        fill.TryGetProperty(prefix + "Blue", out var appliedBlue).ShouldBeTrue();
        appliedBlue.ShouldBe(blue);
        fill.TryGetProperty(prefix + "Alpha", out var appliedAlpha).ShouldBeTrue();
        appliedAlpha.ShouldBe(alpha);
    }

    [Fact]
    public void Constructor_WithoutRectangleRenderable_ThrowsInvalidOperationException()
    {
        ElementSaveExtensions.RegisterGueInstantiation(
            "Rectangle",
            () => new GraphicalUiElement(),
            overwriteIfAlreadyExists: true);

        var exception = Should.Throw<InvalidOperationException>(() => new OverlayPanel());

        exception.Message.ShouldContain("Rectangle");
        exception.Message.ShouldContain("GumService");
    }

    [Fact]
    public void Constructor_WhenRectangleDoesNotSupportRequiredVariable_ThrowsInvalidOperationException()
    {
        ElementSaveExtensions.RegisterGueInstantiation(
            "Rectangle",
            () => new GraphicalUiElement(new InvisibleRenderable(), null),
            overwriteIfAlreadyExists: true);

        var exception = Should.Throw<InvalidOperationException>(() => new OverlayPanel());

        exception.Message.ShouldContain("Rectangle");
        exception.Message.ShouldContain("IsFilled");
    }

    [Fact]
    public void Constructor_WhenRectangleIgnoresRequiredVariable_ThrowsInvalidOperationException()
    {
        ElementSaveExtensions.RegisterGueInstantiation(
            "Rectangle",
            () => new IgnoredStrokeWidthRectangle(),
            overwriteIfAlreadyExists: true);

        var exception = Should.Throw<InvalidOperationException>(() => new OverlayPanel());

        exception.Message.ShouldContain("Rectangle");
        exception.Message.ShouldContain("StrokeWidth");
        exception.Message.ShouldContain("did not apply");
    }

    public void Dispose()
    {
        HeadlessGumForms.RegisterRectangleElement();
    }

    private sealed class IgnoredStrokeWidthRectangle : HeadlessRectangleElement
    {
        public override float StrokeWidth { get => 0f; set { } }
    }
}
