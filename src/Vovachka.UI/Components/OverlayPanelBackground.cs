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
        ApplyProperty(rectangle, "X", 0f);
        ApplyProperty(rectangle, "Y", 0f);
        ApplyProperty(rectangle, "WidthUnits", DimensionUnitType.RelativeToParent);
        ApplyProperty(rectangle, "Width", 0f);
        ApplyProperty(rectangle, "HeightUnits", DimensionUnitType.RelativeToParent);
        ApplyProperty(rectangle, "Height", 0f);
        ApplyProperty(rectangle, "IsFilled", true);
        ApplyColor(rectangle, "Fill", style.Fill);
        ApplyColor(rectangle, "Stroke", style.Border);
        ApplyProperty(rectangle, "StrokeWidth", style.BorderThickness);
        Children.Add(rectangle);
    }

    public UiColor Fill { get; }

    public UiColor Border { get; }

    public float BorderThickness { get; }

    private static void ApplyColor(GraphicalUiElement element, string prefix, UiColor color)
    {
        ApplyProperty(element, prefix + "Red", (int)color.R);
        ApplyProperty(element, prefix + "Green", (int)color.G);
        ApplyProperty(element, prefix + "Blue", (int)color.B);
        ApplyProperty(element, prefix + "Alpha", (int)color.A);
    }

    private static void ApplyProperty(GraphicalUiElement element, string name, object value)
    {
        if (!element.TryGetProperty(name, out _))
        {
            throw new InvalidOperationException(
                $"The active renderer's standard Rectangle element ('{element.GetType().Name}') does not support required Gum variable '{name}'. " +
                "Initialize GumService with a renderer that provides the standard Rectangle element before constructing overlay panels.");
        }

        element.SetProperty(name, value);
        if (!element.TryGetProperty(name, out var applied) || !Equals(applied, value))
        {
            throw new InvalidOperationException(
                $"The active renderer's standard Rectangle element ('{element.GetType().Name}') did not apply required Gum variable '{name}' " +
                $"(expected '{value}', applied '{applied ?? "<null>"}').");
        }
    }
}
