namespace Sanet.Quest;

/// <summary>Requests presentation to show a message identified by text keys.</summary>
public sealed record ShowMessageEvent(TextKey Text, TextKey? Speaker = null) : QuestEvent;
