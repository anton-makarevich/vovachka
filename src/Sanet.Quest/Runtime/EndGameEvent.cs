namespace Sanet.Quest;

/// <summary>Reports that the game reached an ending.</summary>
public sealed record EndGameEvent(EndingId Ending, EndingKind Kind = EndingKind.Success) : QuestEvent;
