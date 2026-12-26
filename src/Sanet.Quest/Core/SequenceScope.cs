namespace Sanet.Quest.Core;

/// <summary>Lifetime of a running sequence.</summary>
public enum SequenceScope
{
    /// <summary>Cancelled when the scene changes.</summary>
    Scene,

    /// <summary>Survives scene changes and is cancelled when the chapter changes or restarts.</summary>
    Chapter,

    /// <summary>Survives scene and chapter changes until it completes or the game ends.</summary>
    Global
}
