using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Reports that the game reached an ending.</summary>
public sealed record EndGameEvent(EndingId Ending, EndingKind Kind = EndingKind.Success) : QuestEvent;
