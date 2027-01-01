using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds world-level fallback rules and assembles all Act I rules.</summary>
internal static class Act1Rules
{
    internal static IReadOnlyList<QuestRule> Create() =>
        RuleScoring.ApplyActionScores(
        [
            WorldDefaultRule(),
            .. HallwayRules.Create(),
            .. BedroomRules.Create(),
            .. LivingRules.Create(),
            .. CorridorRules.Create(),
            .. Act2Rules.Create(),
            .. Act3Rules.Create(),
            .. InventoryRules.Create(),
            .. SelfRules.Create()
        ]);

    internal static IReadOnlyList<QuestRule> CreateGlobal() =>
        RuleScoring.ApplyActionScores(
        [
            WorldDefaultRule(),
            .. InventoryRules.Create(),
            .. SelfRules.Create()
        ]);

    internal static IReadOnlyList<QuestRule> CreateAct1() =>
        RuleScoring.ApplyActionScores(
        [
            .. HallwayRules.Create(),
            .. BedroomRules.Create(),
            .. LivingRules.Create(),
            .. CorridorRules.Create()
        ]);

    private static QuestRule WorldDefaultRule() =>
        new(
            RuleIds.WorldDefault,
            RuleMatch.WorldDefault(),
            Effects: [new ShowMessage(Texts.WorldDefault)],
            Approach: InteractionApproach.Immediate);
}
