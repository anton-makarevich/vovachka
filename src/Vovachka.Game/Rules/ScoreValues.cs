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
        [RuleIds.StreetWindowLeftHammer] = 1,
        [RuleIds.StreetWindowMiddleHammer] = 1,
        [RuleIds.StreetWindowRightHammer] = 1,
        [RuleIds.ShopExteriorWindowHammer] = 1,
        [RuleIds.ShopExteriorShopWindowHammer] = 5,
        [RuleIds.PharmacyExteriorWindowHammer] = 5,
        [RuleIds.PharmacyInteriorCabinetHammer] = 10,
        [RuleIds.PharmacyInteriorPillsUse] = 5,
        [RuleIds.InventorySausageSleepingPills] = 10,
        [RuleIds.PolicemanMoonshine] = 10
    };
}
