using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds Act I inventory interaction rules.</summary>
internal static class InventoryRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        ReadLetterRule(RuleIds.InventoryLetterLook, Verbs.Look),
        ReadLetterRule(RuleIds.InventoryLetterUse, Verbs.Use),
        KeyOnLetterRule(),
        ItemRule(RuleIds.InventoryHammerLook, Items.Hammer, Verbs.Look, Texts.ItemHammerLook),
        ItemRule(RuleIds.InventoryHammerUse, Items.Hammer, Verbs.Use, Texts.ItemHammerUse),
        ItemRule(RuleIds.InventoryKeyLook, Items.Key, Verbs.Look, Texts.ItemKeyLook),
        ItemRule(RuleIds.InventoryKeyUse, Items.Key, Verbs.Use, Texts.ItemKeyUse),
        ItemRule(
            RuleIds.InventoryWalletLook,
            Items.Wallet,
            Verbs.Look,
            Texts.ItemWalletLook,
            arguments: [new VariableReference(ItemVariables.WalletMoney, Items.Wallet)]),
        ItemRule(RuleIds.InventoryWalletUse, Items.Wallet, Verbs.Use, Texts.ItemWalletUse)
    ];

    private static QuestRule ReadLetterRule(RuleId id, VerbId verb) =>
        new(
            id,
            RuleMatch.ForInventoryItem(Items.Letter, verb),
            Effects: [new StartDialogue(Dialogues.GrandfatherLetter)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule KeyOnLetterRule() =>
        new(
            RuleIds.InventoryLetterKeyJoke,
            RuleMatch.ForInventoryItem(Items.Letter, tool: Items.Key),
            Effects: [new ShowMessage(Texts.InventoryLetterKeyJoke)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule ItemRule(
        RuleId id,
        ItemId item,
        VerbId verb,
        TextKey text,
        IReadOnlyList<VariableReference>? arguments = null) =>
        new(
            id,
            RuleMatch.ForInventoryItem(item, verb),
            Effects: [new ShowMessage(text, Arguments: arguments)],
            Approach: InteractionApproach.Immediate);
}
