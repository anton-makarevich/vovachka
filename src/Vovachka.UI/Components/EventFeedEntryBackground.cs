using Gum.DataTypes;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary.Graphics;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>
/// Renderer-neutral background for an <see cref="EventFeedEntryPanel"/>. Owns the full-size
/// layout and applies the entry style and fade opacity to a Gum standard Rectangle element.
/// </summary>
internal sealed class EventFeedEntryBackground : InteractiveGue
{
    private readonly GraphicalUiElement _rectangle;

    public EventFeedEntryBackground()
        : base(new InvisibleRenderable())
    {
        Name = nameof(EventFeedEntryBackground);
        X = 0;
        Y = 0;
        WidthUnits = DimensionUnitType.RelativeToParent;
        Width = 0;
        HeightUnits = DimensionUnitType.RelativeToParent;
        Height = 0;
        HasEvents = false;
        ExposeChildrenEvents = false;

        _rectangle = ElementSaveExtensions.CreateGueForElement(
            new StandardElementSave { Name = "Rectangle" },
            fullInstantiation: true);
        if (_rectangle.RenderableComponent is null)
        {
            throw new InvalidOperationException(
                "EventFeedEntryBackground requires a runtime Rectangle renderable. " +
                "Initialize GumService for the active renderer before constructing feed entries.");
        }

        _rectangle.Name = "EventFeedEntryBackgroundFill";
        ApplyProperty(_rectangle, "X", 0f);
        ApplyProperty(_rectangle, "Y", 0f);
        ApplyProperty(_rectangle, "WidthUnits", DimensionUnitType.RelativeToParent);
        ApplyProperty(_rectangle, "Width", 0f);
        ApplyProperty(_rectangle, "HeightUnits", DimensionUnitType.RelativeToParent);
        ApplyProperty(_rectangle, "Height", 0f);
        ApplyProperty(_rectangle, "IsFilled", true);
        Children.Add(_rectangle);
    }

    public void Apply(EventFeedEntryStyle style, float opacity)
    {
        var clampedOpacity = Math.Clamp(opacity, 0f, 1f);
        ApplyColor(_rectangle, "Fill", style.Fill, clampedOpacity);
        ApplyColor(_rectangle, "Stroke", style.Border, clampedOpacity);
        ApplyProperty(_rectangle, "StrokeWidth", style.BorderThickness);
    }

    private static void ApplyColor(GraphicalUiElement element, string prefix, UiColor color, float opacity)
    {
        ApplyProperty(element, prefix + "Red", (int)color.R);
        ApplyProperty(element, prefix + "Green", (int)color.G);
        ApplyProperty(element, prefix + "Blue", (int)color.B);
        ApplyProperty(element, prefix + "Alpha", (int)MathF.Round(color.A * opacity));
    }

    private static void ApplyProperty(GraphicalUiElement element, string name, object value)
    {
        if (!element.TryGetProperty(name, out _))
        {
            throw new InvalidOperationException(
                $"The active renderer's standard Rectangle element ('{element.GetType().Name}') does not support required Gum variable '{name}'. " +
                "Initialize GumService with a renderer that provides the standard Rectangle element before constructing feed entries.");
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
