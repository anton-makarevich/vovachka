using Sanet.Quest.Core;

namespace Sanet.Quest.State;

/// <summary>Runtime state scoped to one scene.</summary>
public sealed class SceneRuntimeState
{
    /// <summary>Hotspot overrides keyed by hotspot id.</summary>
    public Dictionary<HotspotId, HotspotRuntimeState> Hotspots { get; init; } = [];

    /// <summary>Optional scene-local string properties.</summary>
    public Dictionary<string, string> Properties { get; init; } = [];

    /// <summary>Runtime top-left position overrides for animated scene sprites keyed by asset key.</summary>
    public Dictionary<string, ScenePoint> SpritePositions { get; init; } = [];

    /// <summary>Number of times the scene has been entered.</summary>
    public int VisitCount { get; set; }

    /// <summary>Returns the hotspot runtime entry, creating it when absent.</summary>
    public HotspotRuntimeState GetHotspot(HotspotId id)
    {
        if (!Hotspots.TryGetValue(id, out var state))
        {
            state = new HotspotRuntimeState();
            Hotspots[id] = state;
        }

        return state;
    }

    /// <summary>Creates an independent copy of this state.</summary>
    public SceneRuntimeState Clone()
    {
        var clone = new SceneRuntimeState { VisitCount = VisitCount };
        foreach (var entry in Hotspots)
        {
            clone.Hotspots[entry.Key] = entry.Value.Clone();
        }

        foreach (var entry in Properties)
        {
            clone.Properties[entry.Key] = entry.Value;
        }

        foreach (var entry in SpritePositions)
        {
            clone.SpritePositions[entry.Key] = entry.Value;
        }

        return clone;
    }
}
