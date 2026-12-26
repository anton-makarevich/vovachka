using Sanet.Quest.Rules;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds self-handler rules for the hallway wardrobe mirror.</summary>
internal static class HallwayMirrorRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
        MirrorSelfRules.Create(
            Hotspots.HallWardrobeMirror,
            new MirrorRuleIds(
                RuleIds.HallWardrobeMirrorLook,
                RuleIds.HallWardrobeMirrorUse,
                RuleIds.HallWardrobeMirrorHammerHit1,
                RuleIds.HallWardrobeMirrorHammerHit2,
                RuleIds.HallWardrobeMirrorHammerHit3,
                RuleIds.HallWardrobeMirrorKeyJoke));
}
