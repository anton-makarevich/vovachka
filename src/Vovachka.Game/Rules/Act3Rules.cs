using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds all Act III rules and shared Act III rule helpers.</summary>
internal static class Act3Rules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        .. CreateAct3(),
        .. CreateGlobal()
    ];

    internal static IReadOnlyList<QuestRule> CreateAct3() =>
    [
        .. VillageRules.Create(),
        .. BekishYardRules.Create(),
        .. GrandfatherYardRules.Create(),
        .. DogRules.Create()
    ];

    internal static IReadOnlyList<QuestRule> CreateGlobal() =>
        Act3InventoryRules.Create();

    internal static RuleId Id(string value) => new(value);

    internal static QuestRule Message(string id, HotspotId hotspot, VerbId verb, TextKey text) =>
        new(
            Id(id),
            RuleMatch.ForHotspot(hotspot, verb),
            Effects: [new ShowMessage(text)],
            Approach: InteractionApproach.Immediate);

    internal static QuestRule NoOp(string id, HotspotId hotspot, VerbId verb) =>
        new(
            Id(id),
            RuleMatch.ForHotspot(hotspot, verb),
            Effects: [],
            Approach: InteractionApproach.Immediate);
}
