using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds Act III inventory look and use rules.</summary>
internal static class Act3InventoryRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        new(
            Act3Rules.Id("inventory.stick-nails.look"),
            RuleMatch.ForInventoryItem(Items.StickNails, Verbs.Look),
            Effects: [new ShowMessage(Texts.ItemStickNailsLook)],
            Approach: InteractionApproach.Immediate),
        new(
            Act3Rules.Id("inventory.stick-nails.use"),
            RuleMatch.ForInventoryItem(Items.StickNails, Verbs.Use),
            Effects: [new ShowMessage(Texts.ItemUseGeneric)],
            Approach: InteractionApproach.Immediate)
    ];
}
