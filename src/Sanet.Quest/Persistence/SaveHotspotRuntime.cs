namespace Sanet.Quest.Persistence;

/// <summary>Snapshot representation of a hotspot's runtime overrides.</summary>
public sealed record SaveHotspotRuntime(bool? VisibleOverride = null, bool? EnabledOverride = null);
