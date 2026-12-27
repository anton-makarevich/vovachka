namespace Sanet.Quest.State;

/// <summary>Overrides for a hotspot's derived visibility and enabled state.</summary>
public sealed class HotspotRuntimeState
{
    /// <summary>Explicit visibility override, or null to evaluate conditions.</summary>
    public bool? VisibleOverride { get; set; }

    /// <summary>Explicit enabled override, or null to evaluate conditions.</summary>
    public bool? EnabledOverride { get; set; }

    /// <summary>Creates an independent copy of this state.</summary>
    public HotspotRuntimeState Clone() => new()
    {
        VisibleOverride = VisibleOverride,
        EnabledOverride = EnabledOverride
    };
}
