using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds self-handler rules shared by mirror hotspots.</summary>
internal static class MirrorSelfRules
{
    internal static IReadOnlyList<QuestRule> Create(HotspotId hotspot, MirrorRuleIds ids) =>
    [
        HotspotRuleHelpers.MessageRule(ids.Look, hotspot, Verbs.Look, Texts.SelfLook),
        HotspotRuleHelpers.MessageRule(ids.Use, hotspot, Verbs.Use, Texts.SelfUse),
        HammerRule(hotspot, ids.HammerHit1, 0, Texts.SelfHammerHit1),
        HammerRule(hotspot, ids.HammerHit2, 1, Texts.SelfHammerHit2),
        new(
            ids.HammerHit3,
            RuleMatch.ForHotspot(hotspot, tool: Items.Hammer),
            Conditions: [new VariableEquals(Variables.HammerHits, 2)],
            Effects:
            [
                new SetVariable(Variables.HammerHits, 3),
                new PlaySound(AudioCues.HammerHit),
                new ShowMessage(Texts.SelfHammerDeath),
                new PlayMusic(AudioCues.MusicFailure),
                new EndGame(Endings.Suicide)
            ],
            Approach: InteractionApproach.Immediate),
        HotspotRuleHelpers.ToolMessageRule(ids.KeyJoke, hotspot, Items.Key, Texts.SelfKeyJoke)
    ];

    private static QuestRule HammerRule(
        HotspotId hotspot,
        RuleId id,
        int expectedHits,
        TextKey text) =>
        new(
            id,
            RuleMatch.ForHotspot(hotspot, tool: Items.Hammer),
            Conditions: [new VariableEquals(Variables.HammerHits, expectedHits)],
            Effects:
            [
                new AddVariable(Variables.HammerHits, 1),
                new PlaySound(AudioCues.HammerHit),
                new ShowMessage(text)
            ],
            Approach: InteractionApproach.Immediate);
}
