namespace Sanet.Quest.Core;

/// <summary>Semantic kind of a game ending.</summary>
public enum EndingKind
{
    /// <summary>A successful ending.</summary>
    Success,

    /// <summary>A failure ending.</summary>
    Failure,

    /// <summary>An ending that restarts content.</summary>
    Restart
}
