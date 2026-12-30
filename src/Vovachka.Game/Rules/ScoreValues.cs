using Sanet.Quest.Core;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Per-action score values awarded by Vovachka gameplay rules.</summary>
internal static class ScoreValues
{
    internal static readonly IReadOnlyDictionary<RuleId, int> ActionScores = new Dictionary<RuleId, int>
    {
        [RuleIds.HallWardrobeOpen] = 1,
        [RuleIds.HallBagTake] = 10,
        [RuleIds.HallLetterTake] = 5,
        [RuleIds.HallExitStreetKey] = 10,
        [RuleIds.BedroomHammerTake] = 5,
        [RuleIds.BedroomLampSwitchUse] = 1,
        [RuleIds.LivingDoorOpen] = 1,
        [RuleIds.LivingKeyTake] = 5,
        [RuleIds.LivingWalletTake] = 5,
        [RuleIds.CorridorToiletUse] = 1,
        [RuleIds.CorridorToiletSeatUse] = 10,
        [new RuleId("street.window.left.hammer")] = 1,
        [new RuleId("street.window.middle.hammer")] = 1,
        [new RuleId("street.window.right.hammer")] = 1,
        [new RuleId("shop-exterior.window.hammer")] = 1,
        [new RuleId("shop-exterior.shop-window.hammer")] = 5,
        [new RuleId("pharmacy-exterior.window.hammer")] = 5,
        [new RuleId("pharmacy-interior.cabinet.hammer")] = 10,
        [new RuleId("pharmacy-interior.pills.use")] = 5,
        [new RuleId("policeman.moonshine")] = 10
    };
}
