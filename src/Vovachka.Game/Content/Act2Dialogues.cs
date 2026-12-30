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
            new SayNode("shop.greeting", Texts.ShopGreeting, Speaker: Texts.SpeakerShopkeeper, Next: "shop"),
            new SayNode("shop.moonshine-bought", Texts.ShopMoonshineOffer, Speaker: Texts.SpeakerShopkeeper, Next: "shop"),
            new SayNode("shop.moonshine-denied", Texts.ShopMoonshineDenied, Speaker: Texts.SpeakerShopkeeper, Next: "shop"),
            new SayNode("shop.no-money", Texts.ShopNoMoney, Speaker: Texts.SpeakerShopkeeper, Next: "shop"),
            new SayNode("shop.thanks", Texts.ShopThanks, Speaker: Texts.SpeakerShopkeeper)
        };
        AddShopItem(options, nodes, "shop.bread", Texts.ShopBreadOption, Items.Bread, Flags.ShopBreadSold, BreadPrice, 1);
        AddShopItem(options, nodes, "shop.baton", Texts.ShopBatonOption, Items.Baton, Flags.ShopBatonSold, BatonPrice, 1);
        AddShopItem(options, nodes, "shop.milk", Texts.ShopMilkOption, Items.Milk, Flags.ShopMilkSold, MilkPrice, 1);
        AddShopItem(options, nodes, "shop.cola", Texts.ShopColaOption, Items.Cola, Flags.ShopColaSold, ColaPrice, 1);
        AddMoonshine(options, nodes);
        AddShopItem(options, nodes, "shop.sausage", Texts.ShopSausageOption, Items.Sausage, Flags.ShopSausageSold, SausagePrice, 5);
        options.Add(new DialogueChoice("shop.leave", Texts.ShopLeaveOption, Next: "shop.thanks"));
        nodes.Add(new ChoiceNode("shop", options));
        return new DialogueDefinition(Dialogues.Shop, "shop.greeting", nodes);
    }

    private static void AddShopItem(
        List<DialogueChoice> options,
        List<DialogueNode> nodes,
        string id,
        TextKey text,
        ItemId item,
        FlagId soldFlag,
        int price,
        int score)
    {
        options.Add(new DialogueChoice(id, text, Conditions: [new FlagClear(soldFlag)], Next: $"{id}.check"));
        nodes.Add(new ConditionNode(
            $"{id}.check",
            new ItemVariableAtLeast(Items.Wallet, ItemVariables.WalletMoney, price),
            $"{id}.buy",
            "shop.no-money"));
        nodes.Add(new EffectsNode(
            $"{id}.buy",
            [
                RuleScoring.OneTimeScore($"dialogue.{id}", score),
                new SetFlag(soldFlag),
                new AddItemVariable(Items.Wallet, ItemVariables.WalletMoney, -price),
                new GiveItem(item)
            ],
            Next: "shop"));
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
                new GiveItem(Items.Moonshine)
            ],
            Next: "shop.moonshine-bought"));
    }

    private static DialogueDefinition PharmacyDialogue()
    {
        var options = new List<DialogueChoice>();
        var nodes = new List<DialogueNode>
        {
            new SayNode("pharmacy.greeting", Texts.ShopGreeting, Speaker: Texts.SpeakerPharmacist, Next: "pharmacy"),
            new SayNode("pharmacy.no-money", Texts.ShopNoMoney, Speaker: Texts.SpeakerPharmacist, Next: "pharmacy"),
            new SayNode("pharmacy.prescription", Texts.PharmacyPrescription, Speaker: Texts.SpeakerPharmacist, Next: "pharmacy"),
            new SayNode("pharmacy.thanks", Texts.ShopThanks, Speaker: Texts.SpeakerPharmacist)
        };
        AddPharmacyItem(options, nodes, "pharmacy.vitamins", Texts.PharmacyVitaminsOption, Items.Vitamins, Flags.PharmacyVitaminsSold, VitaminsPrice, 1);
        AddPharmacyItem(options, nodes, "pharmacy.aspirin", Texts.PharmacyAspirinOption, Items.Aspirin, Flags.PharmacyAspirinSold, AspirinPrice, 1);
        options.Add(new DialogueChoice(
            "pharmacy.sleeping-pills",
            Texts.PharmacySleepingOption,
            Next: "pharmacy.prescription"));
        options.Add(new DialogueChoice("pharmacy.leave", Texts.ShopLeaveOption, Next: "pharmacy.thanks"));
        nodes.Add(new ChoiceNode("pharmacy", options));
        return new DialogueDefinition(Dialogues.Pharmacy, "pharmacy.greeting", nodes);
    }

    private static void AddPharmacyItem(
        List<DialogueChoice> options,
        List<DialogueNode> nodes,
        string id,
        TextKey text,
        ItemId item,
        FlagId soldFlag,
        int price,
        int score)
    {
        options.Add(new DialogueChoice(id, text, Conditions: [new FlagClear(soldFlag)], Next: $"{id}.check"));
        nodes.Add(new ConditionNode(
            $"{id}.check",
            new ItemVariableAtLeast(Items.Wallet, ItemVariables.WalletMoney, price),
            $"{id}.buy",
            "pharmacy.no-money"));
        nodes.Add(new EffectsNode(
            $"{id}.buy",
            [
                RuleScoring.OneTimeScore($"dialogue.{id}", score),
                new SetFlag(soldFlag),
                new AddItemVariable(Items.Wallet, ItemVariables.WalletMoney, -price),
                new GiveItem(item)
            ],
            Next: "pharmacy"));
    }

    private static DialogueDefinition BusTicketDialogue()
    {
        var options = new List<DialogueChoice>();
        var nodes = new List<DialogueNode>
        {
            new SayNode("bus.greeting", Texts.BusGreeting, Next: "bus"),
            new SayNode("bus.no-money", Texts.ShopNoMoney, Next: "bus")
        };
        AddBusDestination(options, nodes, "bus.savichi", Texts.BusSavichiOption, SavichiPrice, wrong: true);
        AddBusDestination(options, nodes, "bus.varoni", Texts.BusVaroniOption, VaroniPrice, wrong: false);
        AddBusDestination(options, nodes, "bus.poci", Texts.BusPociOption, PociPrice, wrong: true);
        options.Add(new DialogueChoice("bus.leave", Texts.BusLeaveOption));
        nodes.Add(new ChoiceNode("bus", options));
        return new DialogueDefinition(Dialogues.BusTicket, "bus.greeting", nodes);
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
}
