namespace Sanet.Quest;

/// <summary>Requests presentation to shake the screen.</summary>
public sealed record ShakeScreenEvent(double DurationSeconds = 0.5) : QuestEvent;
