using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Rule identifiers used by a mirror's self-handler rules.</summary>
internal sealed record MirrorRuleIds(
    RuleId Look,
    RuleId Use,
    RuleId HammerHit1,
    RuleId HammerHit2,
    RuleId HammerHit3,
    RuleId KeyJoke);
