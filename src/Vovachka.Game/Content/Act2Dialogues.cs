using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Rules;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act II shop, pharmacy and bus ticket dialogues.</summary>
internal static class Act2Dialogues
{
    private const int BreadPrice = 19;
    private const int BatonPrice = 27;
    private const int MilkPrice = 29;
    private const int ColaPrice = 34;
    private const int MoonshinePrice = 30;
    private const int SausagePrice = 45;
    private const int VitaminsPrice = 38;
    private const int AspirinPrice = 48;
    private const int SavichiPrice = 56;
    private const int VaroniPrice = 54;
    private const int PociPrice = 52;

    internal static IReadOnlyList<DialogueDefinition> Create() =>
    [
        ShopDialogue(),
        PharmacyDialogue(),
        BusTicketDialogue()
    ];

    private static DialogueDefinition ShopDialogue()
    {
        var options = new List<DialogueChoice>();
        var nodes = new List<DialogueNode>
        {
            new EffectsNode(
                "shop.no-money",
                [SellerMessage(Texts.ShopNoMoney, Texts.SpeakerShopkeeper)],
                Next: "shop"),
            new EffectsNode(
                "shop.moonshine-denied",
                [SellerMessage(Texts.ShopMoonshineDenied, Texts.SpeakerShopkeeper)],
                Next: "shop")
        };
        AddShopItem(options, nodes, "shop.bread", Texts.ShopBreadOption, Items.Bread, Flags.ShopBreadSold, BreadPrice, 1);
        AddShopItem(options, nodes, "shop.baton", Texts.ShopBatonOption, Items.Baton, Flags.ShopBatonSold, BatonPrice, null);
        AddShopItem(options, nodes, "shop.milk", Texts.ShopMilkOption, Items.Milk, Flags.ShopMilkSold, MilkPrice, null);
        AddShopItem(options, nodes, "shop.cola", Texts.ShopColaOption, Items.Cola, Flags.ShopColaSold, ColaPrice, null);
        AddMoonshine(options, nodes);
        AddShopItem(options, nodes, "shop.sausage", Texts.ShopSausageOption, Items.Sausage, Flags.ShopSausageSold, SausagePrice, 5);
        options.Add(new DialogueChoice(
            "shop.leave",
            Texts.ShopLeaveOption,
            Effects: [SellerMessage(Texts.ShopThanks, Texts.SpeakerShopkeeper)]));
        nodes.Add(new ChoiceNode("shop", options, Texts.ShopGreeting, Texts.SpeakerShopkeeper));
        return new DialogueDefinition(Dialogues.Shop, "shop", nodes);
    }

    private static void AddShopItem(
        List<DialogueChoice> options,
        List<DialogueNode> nodes,
        string id,
        TextKey text,
        ItemId item,
        FlagId soldFlag,
        int price,
        int? score)
    {
        options.Add(new DialogueChoice(id, text, Conditions: [new FlagClear(soldFlag)], Next: $"{id}.check"));
        nodes.Add(new ConditionNode(
            $"{id}.check",
            new ItemVariableAtLeast(Items.Wallet, ItemVariables.WalletMoney, price),
            $"{id}.buy",
            "shop.no-money"));
        var effects = new List<IQuestEffect>();
        if (score is int amount)
        {
            effects.Add(RuleScoring.OneTimeScore($"dialogue.{id}", amount));
        }

        effects.Add(new SetFlag(soldFlag));
        effects.Add(new AddItemVariable(Items.Wallet, ItemVariables.WalletMoney, -price));
        effects.Add(new GiveItem(item));
        nodes.Add(new EffectsNode($"{id}.buy", effects, Next: "shop"));
    }

    private static void AddMoonshine(List<DialogueChoice> options, List<DialogueNode> nodes)
    {
        options.Add(new DialogueChoice(
            "shop.moonshine",
            Texts.ShopMoonshineOption,
            Conditions: [new FlagClear(Flags.ShopMoonshineSold)],
            Next: "shop.moonshine.check"));
        nodes.Add(new ConditionNode(
            "shop.moonshine.check",
            new ItemVariableAtLeast(Items.Wallet, ItemVariables.WalletMoney, MoonshinePrice),
            "shop.moonshine.buy",
            "shop.moonshine-denied"));
        nodes.Add(new EffectsNode(
            "shop.moonshine.buy",
            [
                RuleScoring.OneTimeScore("dialogue.shop.moonshine", 5),
                new SetFlag(Flags.ShopMoonshineSold),
                new AddItemVariable(Items.Wallet, ItemVariables.WalletMoney, -MoonshinePrice),
                new GiveItem(Items.Moonshine),
                SellerMessage(Texts.ShopMoonshineOffer, Texts.SpeakerShopkeeper)
            ],
            Next: "shop"));
    }

    private static DialogueDefinition PharmacyDialogue()
    {
        var options = new List<DialogueChoice>();
        var nodes = new List<DialogueNode>
        {
            new EffectsNode(
                "pharmacy.no-money",
                [SellerMessage(Texts.ShopNoMoney, Texts.SpeakerPharmacist)],
                Next: "pharmacy"),
            new EffectsNode(
                "pharmacy.prescription",
                [SellerMessage(Texts.PharmacyPrescription, Texts.SpeakerPharmacist)],
                Next: "pharmacy")
        };
        AddPharmacyItem(options, nodes, "pharmacy.vitamins", Texts.PharmacyVitaminsOption, Items.Vitamins, Flags.PharmacyVitaminsSold, VitaminsPrice, null);
        AddPharmacyItem(options, nodes, "pharmacy.aspirin", Texts.PharmacyAspirinOption, Items.Aspirin, Flags.PharmacyAspirinSold, AspirinPrice, null);
        options.Add(new DialogueChoice(
            "pharmacy.sleeping-pills",
            Texts.PharmacySleepingOption,
            Next: "pharmacy.prescription"));
        options.Add(new DialogueChoice(
            "pharmacy.leave",
            Texts.ShopLeaveOption,
            Effects: [SellerMessage(Texts.ShopThanks, Texts.SpeakerPharmacist)]));
        nodes.Add(new ChoiceNode("pharmacy", options, Texts.ShopGreeting, Texts.SpeakerPharmacist));
        return new DialogueDefinition(Dialogues.Pharmacy, "pharmacy", nodes);
    }

    private static void AddPharmacyItem(
        List<DialogueChoice> options,
        List<DialogueNode> nodes,
        string id,
        TextKey text,
        ItemId item,
        FlagId soldFlag,
        int price,
        int? score)
    {
        options.Add(new DialogueChoice(id, text, Conditions: [new FlagClear(soldFlag)], Next: $"{id}.check"));
        nodes.Add(new ConditionNode(
            $"{id}.check",
            new ItemVariableAtLeast(Items.Wallet, ItemVariables.WalletMoney, price),
            $"{id}.buy",
            "pharmacy.no-money"));
        var effects = new List<IQuestEffect>();
        if (score is int amount)
        {
            effects.Add(RuleScoring.OneTimeScore($"dialogue.{id}", amount));
        }

        effects.Add(new SetFlag(soldFlag));
        effects.Add(new AddItemVariable(Items.Wallet, ItemVariables.WalletMoney, -price));
        effects.Add(new GiveItem(item));
        nodes.Add(new EffectsNode($"{id}.buy", effects, Next: "pharmacy"));
    }

    private static DialogueDefinition BusTicketDialogue()
    {
        var options = new List<DialogueChoice>();
        var nodes = new List<DialogueNode>
        {
            new EffectsNode(
                "bus.no-money",
                [new ShowMessage(Texts.ShopNoMoney, FeedOnly: true)],
                Next: "bus")
        };
        AddBusDestination(options, nodes, "bus.savichi", Texts.BusSavichiOption, SavichiPrice, wrong: true);
        AddBusDestination(options, nodes, "bus.varoni", Texts.BusVaroniOption, VaroniPrice, wrong: false);
        AddBusDestination(options, nodes, "bus.poci", Texts.BusPociOption, PociPrice, wrong: true);
        options.Add(new DialogueChoice("bus.leave", Texts.BusLeaveOption));
        nodes.Add(new ChoiceNode("bus", options, Texts.BusGreeting));
        return new DialogueDefinition(Dialogues.BusTicket, "bus", nodes);
    }

    private static void AddBusDestination(
        List<DialogueChoice> options,
        List<DialogueNode> nodes,
        string id,
        TextKey text,
        int price,
        bool wrong)
    {
        IQuestEffect destinationEffect = wrong
            ? new ClearFlag(Flags.BusCorrectDestination)
            : new SetFlag(Flags.BusCorrectDestination);
        options.Add(new DialogueChoice(id, text, Next: $"{id}.check"));
        nodes.Add(new ConditionNode(
            $"{id}.check",
            new ItemVariableAtLeast(Items.Wallet, ItemVariables.WalletMoney, price),
            $"{id}.buy",
            "bus.no-money"));
        var effects = new List<IQuestEffect>();
        if (!wrong)
        {
            effects.Add(RuleScoring.OneTimeScore($"dialogue.{id}", 10));
        }

        effects.Add(new AddItemVariable(Items.Wallet, ItemVariables.WalletMoney, -price));
        effects.Add(destinationEffect);
        effects.Add(new StopAllSequences());
        effects.Add(new StartSequence(Sequences.BusRide));
        nodes.Add(new EffectsNode($"{id}.buy", effects));
    }

    private static ShowMessage SellerMessage(TextKey text, TextKey speaker) =>
        new(text, speaker, FeedOnly: true);
}
