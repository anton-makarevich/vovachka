using Sanet.Quest;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Presentation projection of a hotspot in the current scene.</summary>
public sealed class HotspotViewModel
{
    /// <summary>Creates a hotspot view model from its definition and evaluated state.</summary>
    public HotspotViewModel(HotspotDefinition definition, bool isVisible, bool isEnabled, string? name)
    {
        ArgumentNullException.ThrowIfNull(definition);
        Id = definition.Id;
        Scene = definition.Scene;
        Shape = definition.Shape;
        ApproachPoint = definition.ApproachPoint;
        InteractionRange = definition.InteractionRange;
        Priority = definition.Priority;
        NameKey = definition.Name;
        IsVisible = isVisible;
        IsEnabled = isEnabled;
        Name = name;
    }

    /// <summary>Stable hotspot identifier.</summary>
    public HotspotId Id { get; }

    /// <summary>Scene owning the hotspot.</summary>
    public SceneId Scene { get; }

    /// <summary>Scene-space hit shape.</summary>
    public ScenePolygon Shape { get; }

    /// <summary>Optional approach point where the hero interacts.</summary>
    public ScenePoint? ApproachPoint { get; }

    /// <summary>Optional interaction range around the approach point.</summary>
    public double? InteractionRange { get; }

    /// <summary>Priority used to order overlapping hotspots.</summary>
    public int Priority { get; }

    /// <summary>Optional localization key for the hotspot name.</summary>
    public TextKey? NameKey { get; }

    /// <summary>Localized hotspot name, when content declares one.</summary>
    public string? Name { get; }

    /// <summary>Whether the hotspot is currently visible.</summary>
    public bool IsVisible { get; }

    /// <summary>Whether the hotspot is currently enabled.</summary>
    public bool IsEnabled { get; }

    /// <summary>Whether the hotspot can be selected by hit-testing.</summary>
    public bool IsClickable => IsVisible && IsEnabled;

    /// <summary>Returns whether <paramref name="point"/> lies inside the hotspot shape.</summary>
    public bool Contains(ScenePoint point) => Shape.Contains(point);
}
