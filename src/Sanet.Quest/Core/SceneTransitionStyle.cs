namespace Sanet.Quest.Core;

/// <summary>Presentation hint for how a scene transition should be shown.</summary>
public enum SceneTransitionStyle
{
    /// <summary>Walk through the transition without a fade.</summary>
    WalkThrough,

    /// <summary>Fade out and in.</summary>
    Fade,

    /// <summary>Show a loading screen.</summary>
    LoadingScreen,

    /// <summary>Show a travel transition.</summary>
    Travel,

    /// <summary>Show a cutscene transition.</summary>
    Cutscene,

    /// <summary>Switch immediately.</summary>
    Instant
}
