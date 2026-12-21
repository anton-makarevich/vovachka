namespace Sanet.Quest;

/// <summary>Describes walkable polygons and optional blocked zones in a scene.</summary>
public sealed record WalkAreaDefinition(
    ScenePolygon Area,
    IReadOnlyList<ScenePolygon>? BlockedAreas = null);
