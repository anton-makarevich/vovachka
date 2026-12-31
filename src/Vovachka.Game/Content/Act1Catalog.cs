using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Act I verbs, items, actors and endings.</summary>
internal static class Act1Catalog
{
    internal static IReadOnlyList<VerbDefinition> CreateVerbs() =>
    [
        new VerbDefinition(
            Verbs.Walk,
            Texts.VerbWalk,
            Assets.WalkCursor,
            AcceptsScenePosition: true,
            DefaultApproach: InteractionApproach.WalkThenApply),
        new VerbDefinition(
            Verbs.Use,
            Texts.VerbUse,
            Assets.UseCursor,
            DefaultApproach: InteractionApproach.WalkThenApply),
        new VerbDefinition(
            Verbs.Look,
            Texts.VerbLook,
            Assets.LookCursor,
            DefaultApproach: InteractionApproach.Immediate)
    ];

    internal static IReadOnlyList<ItemDefinition> CreateItems() =>
    [
        new ItemDefinition(
            Items.Letter,
            Texts.ItemLetterName,
            Texts.ItemLetterDescription,
            Assets.LetterIcon,
            LookText: Texts.ItemLetterLook,
            UseText: Texts.ItemLetterUse),
        new ItemDefinition(
            Items.Hammer,
            Texts.ItemHammerName,
            Texts.ItemHammerDescription,
            Assets.HammerIcon,
            LookText: Texts.ItemHammerLook,
            UseText: Texts.ItemHammerUse),
        new ItemDefinition(
            Items.Wallet,
            Texts.ItemWalletName,
            Texts.ItemWalletDescription,
            Assets.WalletIcon,
            LookText: Texts.ItemWalletLook,
            UseText: Texts.ItemWalletUse,
            DescriptionArguments: [new VariableReference(ItemVariables.WalletMoney, Items.Wallet)]),
        new ItemDefinition(
            Items.Key,
            Texts.ItemKeyName,
            Texts.ItemKeyDescription,
            Assets.KeyIcon,
            LookText: Texts.ItemKeyLook,
            UseText: Texts.ItemKeyUse),
        new ItemDefinition(
            Items.Pencil,
            Texts.ItemPencilName,
            Texts.ItemPencilDescription,
            Assets.PencilIcon,
            LookText: Texts.ItemPencilLook,
            UseText: Texts.ItemPencilUse)
    ];

    internal static IReadOnlyList<ActorDefinition> CreateActors() =>
    [
        new ActorDefinition(
            Actors.Hero,
            Texts.ActorHeroName,
            ActorScope.Global,
            SpeedUnitsPerSecond: 200,
            IsHero: true)
    ];

    internal static IReadOnlyList<EndingDefinition> CreateEndings() =>
    [
        new EndingDefinition(Endings.Suicide, EndingKind.Failure, [Texts.SelfHammerDeath]),
        new EndingDefinition(Endings.ToiletAccident, EndingKind.Failure, [Texts.StreetToiletAccident])
    ];
}
