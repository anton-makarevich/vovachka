namespace Sanet.Quest;

/// <summary>Snapshot representation of a hotspot's runtime overrides.</summary>
public sealed record SaveHotspotRuntime(bool? VisibleOverride = null, bool? EnabledOverride = null);
