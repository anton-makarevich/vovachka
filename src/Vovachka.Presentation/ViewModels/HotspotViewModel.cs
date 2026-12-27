using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Presentation projection of a hotspot in the current scene.</summary>
public sealed class HotspotViewModel
{
    /// <summary>Creates a hotspot view model from its definition and evaluated state.</summary>
    public HotspotViewModel(HotspotDefinition definition, bool isVisible, bool isEnabled, string? name)
    {
        ArgumentNullException.ThrowIfNull(definition);
        Id = definition.Id;
        IdValue = definition.Id.Value;
        Scene = definition.Scene;
        Shape = definition.Shape;
        ShapePoints = BuildShapePoints(definition.Shape);
        ApproachPoint = definition.ApproachPoint;
        ApproachPosition = definition.ApproachPoint is { } point
            ? new SceneCoordinate(point.X, point.Y)
            : null;
        InteractionRange = definition.InteractionRange;
        Priority = definition.Priority;
        NameKey = definition.Name;
        CursorKey = definition.CursorKey;
        IsVisible = isVisible;
        IsEnabled = isEnabled;
        Name = name;
    }

    /// <summary>Stable hotspot identifier.</summary>
    public HotspotId Id { get; }

    /// <summary>String form of the stable hotspot identifier for UI bindings.</summary>
    public string IdValue { get; }

    /// <summary>Scene owning the hotspot.</summary>
    public SceneId Scene { get; }

    /// <summary>Scene-space hit shape.</summary>
    public ScenePolygon Shape { get; }

    /// <summary>Platform-neutral polygon vertices for UI hotspot visuals.</summary>
    public IReadOnlyList<SceneCoordinate> ShapePoints { get; }

    /// <summary>Optional approach point where the hero interacts.</summary>
    public ScenePoint? ApproachPoint { get; }

    /// <summary>Platform-neutral approach point for UI bindings.</summary>
    public SceneCoordinate? ApproachPosition { get; }

    /// <summary>Optional interaction range around the approach point.</summary>
    public double? InteractionRange { get; }

    /// <summary>Priority used to order overlapping hotspots.</summary>
    public int Priority { get; }

    /// <summary>Optional localization key for the hotspot name.</summary>
    public TextKey? NameKey { get; }

    /// <summary>Localized hotspot name, when content declares one.</summary>
    public string? Name { get; }

    /// <summary>Optional cursor asset key shown while hovering this hotspot.</summary>
    public string? CursorKey { get; }

    /// <summary>Whether the hotspot is currently visible.</summary>
    public bool IsVisible { get; }

    /// <summary>Whether the hotspot is currently enabled.</summary>
    public bool IsEnabled { get; }

    /// <summary>Whether the hotspot can be selected by hit-testing.</summary>
    public bool IsClickable => IsVisible && IsEnabled;

    /// <summary>Returns whether <paramref name="point"/> lies inside the hotspot shape.</summary>
    public bool Contains(ScenePoint point) => Shape.Contains(point);

    private static List<SceneCoordinate> BuildShapePoints(ScenePolygon shape)
    {
        var points = new List<SceneCoordinate>(shape.Points.Count);
        foreach (var point in shape.Points)
        {
            points.Add(new SceneCoordinate(point.X, point.Y));
        }

        return points;
    }
}
