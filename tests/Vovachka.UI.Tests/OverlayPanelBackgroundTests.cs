using Gum.DataTypes;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary.Graphics;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumGlobalStateCollection.Name)]
public class OverlayPanelBackgroundTests : IDisposable
{
    private readonly Func<IRenderableIpso, GraphicalUiElement, string, object?, bool> _previousHook;
    private readonly Dictionary<string, object?> _renderableProperties = new();

    public OverlayPanelBackgroundTests()
    {
        _previousHook = GraphicalUiElement.SetPropertyOnRenderable
            ?? ((_, _, _, _) => false);
        GraphicalUiElement.SetPropertyOnRenderable = (ipso, element, propertyName, value) =>
        {
            if (element?.Name == "OverlayPanelBackgroundFill")
            {
                _renderableProperties[propertyName] = value;
            }

            return _previousHook(ipso, element!, propertyName, value);
        };

        RegisterRenderableRectangle();
    }

    [Fact]
    public void Constructor_WithRectangleRuntime_AddsFullSizeFilledRectangleChild()
    {
        // Act
        var panel = new OverlayPanel();
        var background = panel.Visual.Children.Single(child => child.Name == "OverlayPanelBackground");

        // Assert
        background.Children.Count.ShouldBe(1);
        var fill = background.Children[0];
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
        _renderableProperties["IsFilled"].ShouldBe(true);
        _renderableProperties["StrokeWidth"].ShouldBe(OverlayPanelStyle.Default.BorderThickness);
    }

    [Theory]
    [InlineData("Fill", 30, 26, 22, 255)]
    [InlineData("Stroke", 120, 104, 78, 255)]
    public void Constructor_WithRectangleRuntime_AppliesStyleColorsToRectangle(
        string prefix, int red, int green, int blue, int alpha)
    {
        // Act
        _ = new OverlayPanel();

        // Assert
        _renderableProperties[prefix + "Red"].ShouldBe(red);
        _renderableProperties[prefix + "Green"].ShouldBe(green);
        _renderableProperties[prefix + "Blue"].ShouldBe(blue);
        _renderableProperties[prefix + "Alpha"].ShouldBe(alpha);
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

    public void Dispose()
    {
        GraphicalUiElement.SetPropertyOnRenderable = _previousHook;
        RegisterRenderableRectangle();
    }

    private static void RegisterRenderableRectangle() =>
        ElementSaveExtensions.RegisterGueInstantiation(
            "Rectangle",
            () => new GraphicalUiElement(new InvisibleRenderable(), null),
            overwriteIfAlreadyExists: true);
}
