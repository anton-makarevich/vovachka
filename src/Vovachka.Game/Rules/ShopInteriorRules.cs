using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds shop interior interaction rules.</summary>
internal static class ShopInteriorRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        .. ProductRule("shop-interior.bread", Hotspots.ShopInteriorBread, Texts.ShopInteriorBreadLook, Texts.ShopInteriorBuyAtSeller),
        .. ProductRule("shop-interior.baton", Hotspots.ShopInteriorBaton, Texts.ShopInteriorBatonLook, Texts.ShopInteriorBuyAtSeller),
        .. ProductRule("shop-interior.cola", Hotspots.ShopInteriorCola, Texts.ShopInteriorColaLook, Texts.ShopInteriorBuyAtSeller),
        .. ProductRule("shop-interior.milk", Hotspots.ShopInteriorMilk, Texts.ShopInteriorMilkLook, Texts.ShopInteriorMilkUse),
        .. ProductRule("shop-interior.sausage", Hotspots.ShopInteriorSausage, Texts.ShopInteriorSausageLook, Texts.ShopInteriorBuyAtSeller),
        Act2Rules.Message("shop-interior.window-broken.look", Hotspots.ShopInteriorWindowBroken, Verbs.Look, Texts.StreetWindowBrokenLook),
        Act2Rules.Message("shop-interior.window-broken.use", Hotspots.ShopInteriorWindowBroken, Verbs.Use, Texts.StreetWindowBrokenUse),
        .. ProductRule("shop-interior.sausage-counter", Hotspots.ShopInteriorSausageCounter, Texts.ShopInteriorSausageLook, Texts.ShopInteriorBuyAtSeller),
        .. SignRule("shop-interior.bread-label", Hotspots.ShopInteriorBreadLabel),
        .. SignRule("shop-interior.drinks-label", Hotspots.ShopInteriorDrinksLabel),
        .. SignRule("shop-interior.sausage-label", Hotspots.ShopInteriorSausageLabel),
        Act2Rules.Message("shop-interior.moonshine.look", Hotspots.ShopInteriorMoonshine, Verbs.Look, Texts.ShopInteriorMoonshineLook),
        Act2Rules.Message("shop-interior.moonshine.use", Hotspots.ShopInteriorMoonshine, Verbs.Use, Texts.ShopInteriorMoonshineUse),
        .. ProductRule("shop-interior.bread-sign", Hotspots.ShopInteriorBreadSign, Texts.ShopInteriorBreadLook, Texts.ShopInteriorBuyAtSeller),
        .. ProductRule("shop-interior.baton-sign", Hotspots.ShopInteriorBatonSign, Texts.ShopInteriorBatonLook, Texts.ShopInteriorBuyAtSeller),
        Act2Rules.Message("shop-interior.floor.look", Hotspots.ShopInteriorFloor, Verbs.Look, Texts.ShopInteriorFloorLook),
        Act2Rules.Message("shop-interior.floor.use", Hotspots.ShopInteriorFloor, Verbs.Use, Texts.ShopInteriorFloorUse),
        Act2Rules.Message("shop-interior.exit.look", Hotspots.ShopInteriorExit, Verbs.Look, Texts.ShopInteriorExitLook),
        StreetRules.ExitRule("shop-interior.exit.use", Hotspots.ShopInteriorExit, Verbs.Use, Connections.ShopInteriorToShopExterior),
        Act2Rules.NoOp("shop-interior.exit.walk", Hotspots.ShopInteriorExit, Verbs.Walk),
        Act2Rules.Message("shop-interior.window.look", Hotspots.ShopInteriorWindow, Verbs.Look, Texts.ShopInteriorWindowLook),
        Act2Rules.NoOp("shop-interior.window.use", Hotspots.ShopInteriorWindow, Verbs.Use),
        Act2Rules.Message("shop-interior.register.look", Hotspots.ShopInteriorRegister, Verbs.Look, Texts.ShopInteriorRegisterLook),
        Act2Rules.Message("shop-interior.register.use", Hotspots.ShopInteriorRegister, Verbs.Use, Texts.ShopInteriorRegisterUse),
        Act2Rules.Message("shop-interior.cashier.look", Hotspots.ShopInteriorCashier, Verbs.Look, Texts.ShopInteriorCashierLook),
        new(
            Act2Rules.Id("shop-interior.cashier.use"),
            RuleMatch.ForHotspot(Hotspots.ShopInteriorCashier, Verbs.Use),
            Effects: [new StartDialogue(Dialogues.Shop)],
            Approach: InteractionApproach.WalkThenApply),
        Act2Rules.NoOp("shop-interior.cashier.walk", Hotspots.ShopInteriorCashier, Verbs.Walk)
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
