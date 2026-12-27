using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds shared hotspot interaction rules.</summary>
internal static class HotspotRuleHelpers
{
    internal static QuestRule MessageRule(RuleId id, HotspotId hotspot, VerbId verb, TextKey text) =>
        new(
            id,
            RuleMatch.ForHotspot(hotspot, verb),
            Effects: [new ShowMessage(text)],
            Approach: InteractionApproach.Immediate);

    internal static QuestRule ToolMessageRule(RuleId id, HotspotId hotspot, ItemId tool, TextKey text) =>
        new(
            id,
            RuleMatch.ForHotspot(hotspot, tool: tool),
            Effects: [new ShowMessage(text)],
            Approach: InteractionApproach.Immediate);

    internal static QuestRule NoOpRule(RuleId id, HotspotId hotspot, VerbId verb) =>
        new(
            id,
            RuleMatch.ForHotspot(hotspot, verb),
            Effects: [],
            Approach: InteractionApproach.Immediate);
}
