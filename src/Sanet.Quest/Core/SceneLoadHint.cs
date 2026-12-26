namespace Sanet.Quest.Core;

/// <summary>Host hint for how much of a scene to load.</summary>
public enum SceneLoadHint
{
    /// <summary>Load the whole scene.</summary>
    WholeScene,

    /// <summary>Stream the scene's declared regions.</summary>
    StreamRegions,

    /// <summary>Preload adjacent scenes.</summary>
    PreloadAdjacent
}
