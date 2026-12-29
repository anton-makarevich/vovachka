using Sanet.Quest.Rules;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds self-handler rules for the living-room cabinet mirror.</summary>
internal static class LivingMirrorRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
        MirrorSelfRules.Create(
            Hotspots.LivingDoorMirror,
            new MirrorRuleIds(
                RuleIds.LivingDoorMirrorLook,
                RuleIds.LivingDoorMirrorUse,
                RuleIds.LivingDoorMirrorHammerHit1,
                RuleIds.LivingDoorMirrorHammerHit2,
                RuleIds.LivingDoorMirrorHammerHit3,
                RuleIds.LivingDoorMirrorKeyJoke));
}
