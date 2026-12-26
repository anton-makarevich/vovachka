namespace Sanet.Quest.Persistence;

/// <summary>Typed reasons a save snapshot can be rejected.</summary>
public enum SaveGameErrorCode
{
    /// <summary>The snapshot schema format version is not supported.</summary>
    UnsupportedFormatVersion,

    /// <summary>The snapshot belongs to a different world.</summary>
    WorldMismatch,

    /// <summary>The snapshot targets an unsupported world content version.</summary>
    UnsupportedWorldVersion,

    /// <summary>The snapshot is structurally incomplete or corrupt.</summary>
    InvalidSnapshot
}
