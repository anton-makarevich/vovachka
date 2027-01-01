using Sanet.Quest.Core;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Per-action score values awarded by Vovachka gameplay rules and dialogues.</summary>
internal static class ScoreValues
{
    internal const int BedroomPencilTake = 5;
    internal const int BedroomBookDraw = 5;
    internal const int BusStopFenceFirstPencil = 5;
    internal const int BusStopFenceSecondPencil = 10;
    internal const int VillageStickTake = 5;
    internal const int DogStickKill = 20;
    internal const int GrandfatherBread = 5;

    internal static readonly IReadOnlyDictionary<RuleId, int> ActionScores = new Dictionary<RuleId, int>
    {
        [RuleIds.HallWardrobeOpen] = 1,
        [RuleIds.HallBagTake] = 10,
        [RuleIds.HallLetterTake] = 5,
        [RuleIds.HallExitStreetKey] = 10,
        [RuleIds.BedroomHammerTake] = 5,
        [RuleIds.BedroomPencilTake] = BedroomPencilTake,
        [RuleIds.BedroomBookDraw] = BedroomBookDraw,
        [RuleIds.BedroomLampSwitchUse] = 1,
        [RuleIds.LivingDoorOpen] = 1,
        [RuleIds.LivingKeyTake] = 5,
        [RuleIds.LivingWalletTake] = 5,
        [RuleIds.CorridorToiletUse] = 1,
        [RuleIds.CorridorToiletSeatUse] = 10,
        [RuleIds.PharmacyInteriorCabinetHammer] = 10,
        [RuleIds.PharmacyInteriorPillsUse] = 5,
        [RuleIds.InventorySausageSleepingPills] = 10,
        [RuleIds.PolicemanMoonshine] = 10,
        [RuleIds.BusStopFencePanelPencil] = BusStopFenceFirstPencil,
        [RuleIds.BusStopFencePanelPencilSecond] = BusStopFenceSecondPencil,
        [RuleIds.BusStopFenceLeftPencil] = BusStopFenceFirstPencil,
        [RuleIds.BusStopFenceLeftPencilSecond] = BusStopFenceSecondPencil,
        [RuleIds.BusStopFenceSectionPencil] = BusStopFenceFirstPencil,
        [RuleIds.BusStopFenceSectionPencilSecond] = BusStopFenceSecondPencil,
        [RuleIds.VillageStickTake] = VillageStickTake
    };

    internal static readonly IReadOnlyDictionary<string, int> DialogueScores = new Dictionary<string, int>
    {
        [DialogueChoices.ShopBread] = 1,
        [DialogueChoices.ShopMoonshine] = 5,
        [DialogueChoices.ShopSausage] = 5,
        [DialogueChoices.BusVaroni] = 10
    };
}
