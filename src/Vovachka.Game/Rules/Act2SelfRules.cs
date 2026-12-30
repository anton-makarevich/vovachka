using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds Act II item-on-self rules.</summary>
internal static class Act2SelfRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        new(
            Act2Rules.Id("self.milk"),
            RuleMatch.ForActor(Actors.Hero, tool: Items.Milk),
            Effects:
            [
                new RemoveItem(Items.Milk),
                new ShowMessage(Texts.SelfMilk)
            ],
            Approach: InteractionApproach.Immediate),
        new(
            Act2Rules.Id("self.cola"),
            RuleMatch.ForActor(Actors.Hero, tool: Items.Cola),
            Effects:
            [
                new RemoveItem(Items.Cola),
                new ShowMessage(Texts.SelfCola)
            ],
            Approach: InteractionApproach.Immediate),
        new(
            Act2Rules.Id("self.moonshine"),
            RuleMatch.ForActor(Actors.Hero, tool: Items.Moonshine),
            Effects: [new ShowMessage(Texts.SelfMoonshine)],
            Approach: InteractionApproach.Immediate)
    ];
}
