using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds pharmacy interior interaction rules.</summary>
internal static class PharmacyInteriorRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        .. ProductRule("pharmacy-interior.vitamins", Hotspots.PharmacyInteriorVitamins, Texts.PharmacyInteriorVitaminsLook, Texts.ShopInteriorBuyAtSeller),
        .. ProductRule("pharmacy-interior.aspirin", Hotspots.PharmacyInteriorAspirin, Texts.PharmacyInteriorAspirinLook, Texts.ShopInteriorBuyAtSeller),
        Act2Rules.NoOp("pharmacy-interior.pills.look", Hotspots.PharmacyInteriorPills, Verbs.Look),
        new(
            Act2Rules.Id("pharmacy-interior.pills.use"),
            RuleMatch.ForHotspot(Hotspots.PharmacyInteriorPills, Verbs.Use),
            Effects: [new StartSequence(Sequences.PharmacyPillsTake)],
            Approach: InteractionApproach.WalkThenApply),
        Act2Rules.Message("pharmacy-interior.cabinet.look", Hotspots.PharmacyInteriorCabinet, Verbs.Look, Texts.PharmacyInteriorCabinetLook),
        Act2Rules.Message("pharmacy-interior.cabinet.use", Hotspots.PharmacyInteriorCabinet, Verbs.Use, Texts.PharmacyInteriorCabinetUse),
        new(
            Act2Rules.Id("pharmacy-interior.cabinet.hammer"),
            RuleMatch.ForHotspot(Hotspots.PharmacyInteriorCabinet, tool: Items.Hammer),
            Effects:
            [
                new PlaySound(AudioCues.Glass),
                new PlaySound(AudioCues.Alarm, Loop: true),
                new SetFlag(Flags.PharmacyGlassBroken),
                new RemoveItem(Items.Hammer),
                new ShowMessage(Texts.PharmacyInteriorBreakMessage, Speaker: Texts.SpeakerPharmacist),
                new StartSequence(Sequences.PharmacyAlarmDelay)
            ],
            Approach: InteractionApproach.Immediate),
        Act2Rules.Message("pharmacy-interior.floor.look", Hotspots.PharmacyInteriorFloor, Verbs.Look, Texts.ShopInteriorFloorLook),
        Act2Rules.Message("pharmacy-interior.floor.use", Hotspots.PharmacyInteriorFloor, Verbs.Use, Texts.ShopInteriorFloorUse),
        Act2Rules.Message("pharmacy-interior.exit.look", Hotspots.PharmacyInteriorExit, Verbs.Look, Texts.ShopInteriorExitLook),
        StreetRules.ExitRule("pharmacy-interior.exit.use", Hotspots.PharmacyInteriorExit, Verbs.Use, Connections.PharmacyInteriorToPharmacyExterior),
        Act2Rules.NoOp("pharmacy-interior.exit.walk", Hotspots.PharmacyInteriorExit, Verbs.Walk),
        Act2Rules.Message("pharmacy-interior.cashier.look", Hotspots.PharmacyInteriorCashier, Verbs.Look, Texts.ShopInteriorCashierLook),
        new(
            Act2Rules.Id("pharmacy-interior.cashier.use"),
            RuleMatch.ForHotspot(Hotspots.PharmacyInteriorCashier, Verbs.Use),
            Effects: [new StartDialogue(Dialogues.Pharmacy)],
            Approach: InteractionApproach.WalkThenApply),
        Act2Rules.NoOp("pharmacy-interior.cashier.walk", Hotspots.PharmacyInteriorCashier, Verbs.Walk),
        Act2Rules.Message("pharmacy-interior.cabinet-sign.look", Hotspots.PharmacyInteriorCabinetSign, Verbs.Look, Texts.PharmacyInteriorCabinetSignLook),
        Act2Rules.Message("pharmacy-interior.cabinet-sign.use", Hotspots.PharmacyInteriorCabinetSign, Verbs.Use, Texts.PharmacyInteriorCabinetSignUse),
        Act2Rules.ToolMessage("pharmacy-interior.cabinet-sign.hammer", Hotspots.PharmacyInteriorCabinetSign, Items.Hammer, Texts.PharmacyInteriorCabinetSignUse),
        .. ProductRule("pharmacy-interior.aspirin-sign", Hotspots.PharmacyInteriorAspirinSign, Texts.PharmacyInteriorAspirinLook, Texts.ShopInteriorBuyAtSeller),
        .. ProductRule("pharmacy-interior.vitamins-sign", Hotspots.PharmacyInteriorVitaminsSign, Texts.PharmacyInteriorVitaminsLook, Texts.ShopInteriorBuyAtSeller),
        .. SignRule("pharmacy-interior.vitamins-label", Hotspots.PharmacyInteriorVitaminsLabel),
        .. SignRule("pharmacy-interior.medicine-label", Hotspots.PharmacyInteriorMedicineLabel),
        Act2Rules.Message("pharmacy-interior.register.look", Hotspots.PharmacyInteriorRegister, Verbs.Look, Texts.ShopInteriorRegisterLook),
        Act2Rules.Message("pharmacy-interior.register.use", Hotspots.PharmacyInteriorRegister, Verbs.Use, Texts.ShopInteriorRegisterUse)
    ];

    private static IEnumerable<QuestRule> ProductRule(
        string prefix,
        HotspotId hotspot,
        TextKey lookText,
        TextKey useText)
    {
        yield return Act2Rules.Message($"{prefix}.look", hotspot, Verbs.Look, lookText);
        yield return Act2Rules.Message($"{prefix}.use", hotspot, Verbs.Use, useText);
    }

    private static IEnumerable<QuestRule> SignRule(string prefix, HotspotId hotspot)
    {
        yield return Act2Rules.Message($"{prefix}.look", hotspot, Verbs.Look, Texts.ShopInteriorSignLook);
        yield return Act2Rules.Message($"{prefix}.use", hotspot, Verbs.Use, Texts.ShopInteriorSignUse);
    }
}
