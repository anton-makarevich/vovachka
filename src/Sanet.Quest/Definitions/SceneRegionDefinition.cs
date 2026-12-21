namespace Sanet.Quest;

/// <summary>Describes a named region or streaming cell inside a scene.</summary>
public sealed record SceneRegionDefinition(
    SceneRegionId Id,
    ScenePolygon? Shape = null,
    TextKey? Name = null);
