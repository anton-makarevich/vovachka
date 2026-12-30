using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds Act II inventory look, use and combination rules.</summary>
internal static class Act2InventoryRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        .. ItemLookUseRules(),
        Combine(RuleIds.InventorySausageSleepingPills.Value, Items.SleepingPills, Items.Sausage,
            new TransformItem(Items.Sausage, Items.SausageSleeping),
            new RemoveItem(Items.SleepingPills),
            new ShowMessage(Texts.SausageSleepingMade)),
        Combine(RuleIds.InventorySausageDoctorsSleepingPills.Value, Items.SleepingPills, Items.SausageDoctors,
            new TransformItem(Items.SausageDoctors, Items.SausageSleepingDoctors),
            new RemoveItem(Items.SleepingPills),
            new ShowMessage(Texts.SausageSleepingMade)),
        Combine("inventory.sausage-sleeping.sleeping-pills", Items.SleepingPills, Items.SausageSleeping,
            new RemoveItem(Items.SleepingPills),
            new ShowMessage(Texts.SausageSleepingMade)),
        Combine("inventory.sausage-sleeping-doctors.sleeping-pills", Items.SleepingPills, Items.SausageSleepingDoctors,
            new RemoveItem(Items.SleepingPills),
            new ShowMessage(Texts.SausageSleepingMade)),
        Combine("inventory.sausage.vitamins", Items.Vitamins, Items.Sausage,
            new TransformItem(Items.Sausage, Items.SausageDoctors),
            new RemoveItem(Items.Vitamins),
            new ShowMessage(Texts.SausageDoctorsVitaminsMade)),
        Combine("inventory.sausage.aspirin", Items.Aspirin, Items.Sausage,
            new TransformItem(Items.Sausage, Items.SausageDoctors),
            new RemoveItem(Items.Aspirin),
            new ShowMessage(Texts.SausageDoctorsAspirinMade)),
        Combine("inventory.sausage-sleeping.vitamins", Items.Vitamins, Items.SausageSleeping,
            new TransformItem(Items.SausageSleeping, Items.SausageSleepingDoctors),
            new RemoveItem(Items.Vitamins),
            new ShowMessage(Texts.SausageDoctorsVitaminsMade)),
        Combine("inventory.sausage-sleeping.aspirin", Items.Aspirin, Items.SausageSleeping,
            new TransformItem(Items.SausageSleeping, Items.SausageSleepingDoctors),
            new RemoveItem(Items.Aspirin),
            new ShowMessage(Texts.SausageDoctorsAspirinMade)),
        Combine("inventory.sausage-doctors.vitamins", Items.Vitamins, Items.SausageDoctors,
            new RemoveItem(Items.Vitamins),
            new ShowMessage(Texts.SausageMolotov)),
        Combine("inventory.sausage-doctors.aspirin", Items.Aspirin, Items.SausageDoctors,
            new RemoveItem(Items.Aspirin),
            new ShowMessage(Texts.SausageMolotov)),
        Combine("inventory.sausage-sleeping-doctors.vitamins", Items.Vitamins, Items.SausageSleepingDoctors,
            new RemoveItem(Items.Vitamins),
            new ShowMessage(Texts.SausageMolotov)),
        Combine("inventory.sausage-sleeping-doctors.aspirin", Items.Aspirin, Items.SausageSleepingDoctors,
            new RemoveItem(Items.Aspirin),
            new ShowMessage(Texts.SausageMolotov)),
        Combine("inventory.bread.sleeping-pills", Items.SleepingPills, Items.Bread,
            new RemoveItem(Items.SleepingPills),
            new ShowMessage(Texts.SleepingPillsOnBread)),
        .. BreadHitRules(),
        Combine("inventory.milk.hammer", Items.Hammer, Items.Milk,
            new RemoveItem(Items.Milk),
            new PlaySound(AudioCues.Glass),
            new ShowMessage(Texts.HammerOnMilk)),
        Combine("inventory.moonshine.hammer", Items.Hammer, Items.Moonshine,
            new RemoveItem(Items.Moonshine),
            new PlaySound(AudioCues.Glass),
            new ShowMessage(Texts.HammerOnMoonshine)),
        Combine("inventory.cola.hammer", Items.Hammer, Items.Cola,
            new ShowMessage(Texts.HammerOnCola)),
        Combine("inventory.key.hammer", Items.Hammer, Items.Key,
            new ShowMessage(Texts.HammerOnKey)),
        Combine("inventory.sausage.hammer", Items.Hammer, Items.Sausage,
            new ShowMessage(Texts.HammerOnSausage)),
        Combine("inventory.sausage-sleeping.hammer", Items.Hammer, Items.SausageSleeping,
            new ShowMessage(Texts.HammerOnSausage)),
        Combine("inventory.sausage-doctors.hammer", Items.Hammer, Items.SausageDoctors,
            new ShowMessage(Texts.HammerOnSausage)),
        Combine("inventory.sausage-sleeping-doctors.hammer", Items.Hammer, Items.SausageSleepingDoctors,
            new ShowMessage(Texts.HammerOnSausage))
    ];

    private static IEnumerable<QuestRule> ItemLookUseRules() =>
    [
        InventoryRule("inventory.bread.look", Items.Bread, Verbs.Look, Texts.ItemBreadLook),
        InventoryRule("inventory.bread.use", Items.Bread, Verbs.Use, Texts.ItemUseGeneric),
        InventoryRule("inventory.baton.look", Items.Baton, Verbs.Look, Texts.ItemBatonLook),
        InventoryRule("inventory.baton.use", Items.Baton, Verbs.Use, Texts.ItemUseGeneric),
        InventoryRule("inventory.milk.look", Items.Milk, Verbs.Look, Texts.ItemMilkLook),
        InventoryRule("inventory.milk.use", Items.Milk, Verbs.Use, Texts.ItemUseGeneric),
        InventoryRule("inventory.cola.look", Items.Cola, Verbs.Look, Texts.ItemColaLook),
        InventoryRule("inventory.cola.use", Items.Cola, Verbs.Use, Texts.ItemUseGeneric),
        InventoryRule("inventory.sausage.look", Items.Sausage, Verbs.Look, Texts.ItemSausageLook),
        InventoryRule("inventory.sausage.use", Items.Sausage, Verbs.Use, Texts.ItemUseGeneric),
        InventoryRule("inventory.sausage-sleeping.look", Items.SausageSleeping, Verbs.Look, Texts.ItemSausageSleepingLook),
        InventoryRule("inventory.sausage-sleeping.use", Items.SausageSleeping, Verbs.Use, Texts.ItemUseGeneric),
        InventoryRule("inventory.sausage-doctors.look", Items.SausageDoctors, Verbs.Look, Texts.ItemSausageDoctorsLook),
        InventoryRule("inventory.sausage-doctors.use", Items.SausageDoctors, Verbs.Use, Texts.ItemUseGeneric),
        InventoryRule("inventory.sausage-sleeping-doctors.look", Items.SausageSleepingDoctors, Verbs.Look, Texts.ItemSausageSleepingDoctorsLook),
        InventoryRule("inventory.sausage-sleeping-doctors.use", Items.SausageSleepingDoctors, Verbs.Use, Texts.ItemUseGeneric),
        InventoryRule("inventory.moonshine.look", Items.Moonshine, Verbs.Look, Texts.ItemMoonshineLook),
        InventoryRule("inventory.moonshine.use", Items.Moonshine, Verbs.Use, Texts.ItemUseGeneric),
        InventoryRule("inventory.vitamins.look", Items.Vitamins, Verbs.Look, Texts.ItemVitaminsLook),
        InventoryRule("inventory.vitamins.use", Items.Vitamins, Verbs.Use, Texts.ItemUseGeneric),
        InventoryRule("inventory.aspirin.look", Items.Aspirin, Verbs.Look, Texts.ItemAspirinLook),
        InventoryRule("inventory.aspirin.use", Items.Aspirin, Verbs.Use, Texts.ItemUseGeneric),
        InventoryRule("inventory.sleeping-pills.look", Items.SleepingPills, Verbs.Look, Texts.ItemSleepingPillsLook),
        InventoryRule("inventory.sleeping-pills.use", Items.SleepingPills, Verbs.Use, Texts.ItemUseGeneric)
    ];

    private static IEnumerable<QuestRule> BreadHitRules()
    {
        foreach (var tool in new[] { Items.Bread, Items.Baton })
        {
            foreach (var target in new[] { Items.Bread, Items.Baton })
            {
                yield return Combine(
                    $"inventory.{target.Value[(target.Value.LastIndexOf('.') + 1)..]}.{tool.Value[(tool.Value.LastIndexOf('.') + 1)..]}.batter",
                    tool,
                    target,
                    new ShowMessage(Texts.BreadHitRefusal));
            }
        }
    }

    private static QuestRule InventoryRule(string id, ItemId item, VerbId verb, TextKey text) =>
        new(
            Act2Rules.Id(id),
            RuleMatch.ForInventoryItem(item, verb),
            Effects: [new ShowMessage(text)],
            Approach: InteractionApproach.Immediate);

    private static QuestRule Combine(
        string id,
        ItemId tool,
        ItemId target,
        params IQuestEffect[] effects) =>
        new(
            Act2Rules.Id(id),
            RuleMatch.ForInventoryItem(target, tool: tool),
            Effects: effects,
            Approach: InteractionApproach.Immediate);
}
