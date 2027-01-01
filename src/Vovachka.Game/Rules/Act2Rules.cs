using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds all Act II rules and shared Act II rule helpers.</summary>
internal static class Act2Rules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        .. CreateAct2(),
        .. CreateGlobal()
    ];

    internal static IReadOnlyList<QuestRule> CreateAct2() =>
    [
        .. StreetRules.Create(),
        .. ShopExteriorRules.Create(),
        .. PharmacyExteriorRules.Create(),
        .. ShopInteriorRules.Create(),
        .. PharmacyInteriorRules.Create(),
        .. BusStopRules.Create(),
        .. PolicemanRules.Create()
    ];

    internal static IReadOnlyList<QuestRule> CreateGlobal() =>
    [
        .. Act2InventoryRules.Create(),
        .. Act2SelfRules.Create()
    ];

    internal static RuleId Id(string value) => new(value);

    internal static QuestRule Message(string id, HotspotId hotspot, VerbId verb, TextKey text) =>
        new(
            Id(id),
            RuleMatch.ForHotspot(hotspot, verb),
            Effects: [new ShowMessage(text)],
            Approach: InteractionApproach.Immediate);

    internal static QuestRule ToolMessage(string id, HotspotId hotspot, ItemId tool, TextKey text) =>
        new(
            Id(id),
            RuleMatch.ForHotspot(hotspot, tool: tool),
            Effects: [new ShowMessage(text)],
            Approach: InteractionApproach.Immediate);

    internal static QuestRule NoOp(string id, HotspotId hotspot, VerbId verb) =>
        new(
            Id(id),
            RuleMatch.ForHotspot(hotspot, verb),
            Effects: [],
            Approach: InteractionApproach.Immediate);
}
