using Sanet.Quest.Core;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Rules;

/// <summary>Describes a conditional interaction rule and its effects.</summary>
public sealed record QuestRule(
    RuleId Id,
    RuleMatch Match,
    IReadOnlyList<IQuestCondition>? Conditions = null,
    IReadOnlyList<IQuestEffect>? Effects = null,
    int Priority = 0,
    InteractionApproach Approach = InteractionApproach.Auto);
