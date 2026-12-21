namespace Sanet.Quest;

/// <summary>One typed save validation failure.</summary>
public sealed record SaveGameValidationError(SaveGameErrorCode Code, string Message);
