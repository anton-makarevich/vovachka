using Gum.DataTypes;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary.Graphics;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>
/// Renderer-neutral background element for an <see cref="OverlayPanel"/>. It owns the full-size
/// layout and palette style, and delegates actual rectangle rendering to the Gum standard
/// Rectangle element supplied by the active renderer.
/// </summary>
internal sealed class OverlayPanelBackground : InteractiveGue
{
    public OverlayPanelBackground(OverlayPanelStyle style)
        : base(new InvisibleRenderable())
    {
        Fill = style.Fill;
        Border = style.Border;
        BorderThickness = style.BorderThickness;
        Name = nameof(OverlayPanelBackground);
        X = 0;
        Y = 0;
        WidthUnits = DimensionUnitType.RelativeToParent;
        Width = 0;
        HeightUnits = DimensionUnitType.RelativeToParent;
        Height = 0;
        HasEvents = false;
        ExposeChildrenEvents = false;

        var rectangle = ElementSaveExtensions.CreateGueForElement(
            new StandardElementSave { Name = "Rectangle" },
            fullInstantiation: true);
        if (rectangle.RenderableComponent is null)
        {
            throw new InvalidOperationException(
                "OverlayPanelBackground requires a runtime Rectangle renderable. " +
                "Initialize GumService for the active renderer before constructing overlay panels.");
        }

        rectangle.Name = "OverlayPanelBackgroundFill";
        rectangle.SetProperty("X", 0f);
        rectangle.SetProperty("Y", 0f);
        rectangle.SetProperty("WidthUnits", DimensionUnitType.RelativeToParent);
        rectangle.SetProperty("Width", 0f);
        rectangle.SetProperty("HeightUnits", DimensionUnitType.RelativeToParent);
        rectangle.SetProperty("Height", 0f);
        rectangle.SetProperty("IsFilled", true);
        ApplyColor(rectangle, "Fill", style.Fill);
        ApplyColor(rectangle, "Stroke", style.Border);
        rectangle.SetProperty("StrokeWidth", style.BorderThickness);
        Children.Add(rectangle);
    }

    public UiColor Fill { get; }

    public UiColor Border { get; }

    public float BorderThickness { get; }

    private static void ApplyColor(GraphicalUiElement element, string prefix, UiColor color)
    {
        element.SetProperty(prefix + "Red", (int)color.R);
        element.SetProperty(prefix + "Green", (int)color.G);
        element.SetProperty(prefix + "Blue", (int)color.B);
        element.SetProperty(prefix + "Alpha", (int)color.A);
    }
}
