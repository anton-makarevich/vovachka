namespace Sanet.Quest.Runtime;

/// <summary>Signals that persistent state changed and presentation may refresh.</summary>
public sealed record SnapshotChangedEvent : QuestEvent;
