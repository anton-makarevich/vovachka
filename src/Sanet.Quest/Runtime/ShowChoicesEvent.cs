namespace Sanet.Quest;

/// <summary>Requests presentation to show dialogue choices.</summary>
public sealed record ShowChoicesEvent(IReadOnlyList<ChoiceOption> Options) : QuestEvent;
