using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Ends the game with an ending.</summary>
public sealed record EndGameStep(EndingId Ending) : SequenceStep;
