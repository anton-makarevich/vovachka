using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds world-level fallback rules and assembles all Act I rules.</summary>
internal static class Act1Rules
{
    internal static IReadOnlyList<QuestRule> Create() =>
        RuleScoring.ApplyProgressScores(
        [
            new QuestRule(
                RuleIds.WorldDefault,
                RuleMatch.WorldDefault(),
                Effects: [new ShowMessage(Texts.WorldDefault)],
                Approach: InteractionApproach.Immediate),
            .. HallwayRules.Create(),
            .. BedroomRules.Create(),
            .. LivingRules.Create(),
            .. CorridorRules.Create(),
            .. InventoryRules.Create(),
            .. SelfRules.Create()
        ]);
}
