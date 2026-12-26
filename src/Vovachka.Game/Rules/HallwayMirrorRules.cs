using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds self-handler rules for the hallway wardrobe mirror.</summary>
internal static class HallwayMirrorRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        MessageRule(RuleIds.HallWardrobeMirrorLook, Verbs.Look, Texts.SelfLook),
        MessageRule(RuleIds.HallWardrobeMirrorUse, Verbs.Use, Texts.SelfUse),
        HammerRule(RuleIds.HallWardrobeMirrorHammerHit1, 0, Texts.SelfHammerHit1),
        HammerRule(RuleIds.HallWardrobeMirrorHammerHit2, 1, Texts.SelfHammerHit2),
        new(
            RuleIds.HallWardrobeMirrorHammerHit3,
            RuleMatch.ForHotspot(Hotspots.HallWardrobeMirror, tool: Items.Hammer),
            Conditions: [new VariableEquals(Variables.HammerHits, 2)],
            Effects:
            [
                new SetVariable(Variables.HammerHits, 3),
                new PlaySound(AudioCues.HammerHit),
                new ShowMessage(Texts.SelfHammerDeath),
                new EndGame(Endings.Suicide)
            ],
            Approach: InteractionApproach.Immediate),
        new(
            RuleIds.HallWardrobeMirrorKeyJoke,
            RuleMatch.ForHotspot(Hotspots.HallWardrobeMirror, tool: Items.Key),
            Effects: [new ShowMessage(Texts.SelfKeyJoke)],
            Approach: InteractionApproach.Immediate)
    ];

    private static QuestRule MessageRule(RuleId id, VerbId verb, TextKey text) =>
        new(
            id,
            RuleMatch.ForHotspot(Hotspots.HallWardrobeMirror, verb),
            Effects: [new ShowMessage(text)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule HammerRule(RuleId id, int expectedHits, TextKey text) =>
        new(
            id,
            RuleMatch.ForHotspot(Hotspots.HallWardrobeMirror, tool: Items.Hammer),
            Conditions: [new VariableEquals(Variables.HammerHits, expectedHits)],
            Effects:
            [
                new AddVariable(Variables.HammerHits, 1),
                new PlaySound(AudioCues.HammerHit),
                new ShowMessage(text)
            ],
            Approach: InteractionApproach.Immediate);
}
