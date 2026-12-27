namespace Sanet.Quest.Definitions;

/// <summary>Waits for a deterministic duration before continuing.</summary>
public sealed record WaitStep(TimeSpan Duration) : SequenceStep;
