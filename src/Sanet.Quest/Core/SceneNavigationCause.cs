namespace Sanet.Quest.Core;

/// <summary>Why a scene transition happened.</summary>
public enum SceneNavigationCause
{
    /// <summary>The player used an exit.</summary>
    PlayerExit,

    /// <summary>Script or sequence travel.</summary>
    Scripted,

    /// <summary>A dialogue caused the transition.</summary>
    Dialogue,

    /// <summary>A chapter transition caused the transition.</summary>
    ChapterTransition,

    /// <summary>A respawn caused the transition.</summary>
    Respawn,

    /// <summary>A chapter restart caused the transition.</summary>
    Restart,

    /// <summary>Debug tooling caused the transition.</summary>
    Debug
}
