namespace Sanet.Quest;

/// <summary>Ends the game with an ending.</summary>
public sealed record EndGameStep(EndingId Ending) : SequenceStep;
