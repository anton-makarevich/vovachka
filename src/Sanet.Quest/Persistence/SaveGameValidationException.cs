namespace Sanet.Quest.Persistence;

/// <summary>Thrown when a save snapshot cannot be restored.</summary>
public sealed class SaveGameValidationException : Exception
{
    /// <summary>Creates an exception with a typed validation error.</summary>
    public SaveGameValidationException(SaveGameValidationError error)
        : base(error.Message)
    {
        Error = error;
    }

    /// <summary>Typed validation error.</summary>
    public SaveGameValidationError Error { get; }

    /// <summary>Typed error code.</summary>
    public SaveGameErrorCode ErrorCode => Error.Code;
}
