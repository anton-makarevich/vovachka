using Sanet.Quest.Rules;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds self-handler rules for the living-room cabinet mirror.</summary>
internal static class LivingMirrorRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
        MirrorSelfRules.Create(
            Hotspots.LivingCabinetMirror,
            new MirrorRuleIds(
                RuleIds.LivingCabinetMirrorLook,
                RuleIds.LivingCabinetMirrorUse,
                RuleIds.LivingCabinetMirrorHammerHit1,
                RuleIds.LivingCabinetMirrorHammerHit2,
                RuleIds.LivingCabinetMirrorHammerHit3,
                RuleIds.LivingCabinetMirrorKeyJoke));
}
