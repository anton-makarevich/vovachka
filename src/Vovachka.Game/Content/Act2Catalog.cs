using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Act II items, the pursuing policeman and failure endings.</summary>
internal static class Act2Catalog
{
    internal static IReadOnlyList<ItemDefinition> CreateItems() =>
    [
        new ItemDefinition(
            Items.Bread,
            Texts.ItemBreadName,
            Texts.ItemBreadDescription,
            Assets.BreadIcon,
            LookText: Texts.ItemBreadLook,
            UseText: Texts.ItemUseGeneric),
        new ItemDefinition(
            Items.Baton,
            Texts.ItemBatonName,
            Texts.ItemBatonDescription,
            Assets.BatonIcon,
            LookText: Texts.ItemBatonLook,
            UseText: Texts.ItemUseGeneric),
        new ItemDefinition(
            Items.Milk,
            Texts.ItemMilkName,
            Texts.ItemMilkDescription,
            Assets.MilkIcon,
            LookText: Texts.ItemMilkLook,
            UseText: Texts.ItemUseGeneric),
        new ItemDefinition(
            Items.Cola,
            Texts.ItemColaName,
            Texts.ItemColaDescription,
            Assets.ColaIcon,
            LookText: Texts.ItemColaLook,
            UseText: Texts.ItemUseGeneric),
        new ItemDefinition(
            Items.Sausage,
            Texts.ItemSausageName,
            Texts.ItemSausageDescription,
            Assets.SausageIcon,
            LookText: Texts.ItemSausageLook,
            UseText: Texts.ItemUseGeneric),
        new ItemDefinition(
            Items.Moonshine,
            Texts.ItemMoonshineName,
            Texts.ItemMoonshineDescription,
            Assets.MoonshineIcon,
            LookText: Texts.ItemMoonshineLook,
            UseText: Texts.ItemUseGeneric),
        new ItemDefinition(
            Items.Vitamins,
            Texts.ItemVitaminsName,
            Texts.ItemVitaminsDescription,
            Assets.VitaminsIcon,
            LookText: Texts.ItemVitaminsLook,
            UseText: Texts.ItemUseGeneric),
        new ItemDefinition(
            Items.Aspirin,
            Texts.ItemAspirinName,
            Texts.ItemAspirinDescription,
            Assets.AspirinIcon,
            LookText: Texts.ItemAspirinLook,
            UseText: Texts.ItemUseGeneric),
        new ItemDefinition(
            Items.SleepingPills,
            Texts.ItemSleepingPillsName,
            Texts.ItemSleepingPillsDescription,
            Assets.SleepingPillsIcon,
            LookText: Texts.ItemSleepingPillsLook,
            UseText: Texts.ItemUseGeneric),
        new ItemDefinition(
            Items.SausageSleeping,
            Texts.ItemSausageSleepingName,
            Texts.ItemSausageSleepingDescription,
            Assets.SausageIcon,
            LookText: Texts.ItemSausageSleepingLook,
            UseText: Texts.ItemUseGeneric),
        new ItemDefinition(
            Items.SausageDoctors,
            Texts.ItemSausageDoctorsName,
            Texts.ItemSausageDoctorsDescription,
            Assets.SausageIcon,
            LookText: Texts.ItemSausageDoctorsLook,
            UseText: Texts.ItemUseGeneric),
        new ItemDefinition(
            Items.SausageSleepingDoctors,
            Texts.ItemSausageSleepingDoctorsName,
            Texts.ItemSausageSleepingDoctorsDescription,
            Assets.SausageIcon,
            LookText: Texts.ItemSausageSleepingDoctorsLook,
            UseText: Texts.ItemUseGeneric)
    ];

    internal static IReadOnlyList<ActorDefinition> CreateActors() =>
    [
        new ActorDefinition(
            Actors.Policeman,
            Texts.ActorPolicemanName,
            ActorScope.Chapter,
            DefaultScene: Scenes.Street,
            DefaultPosition: VovachkaChaseValues.PolicemanLeftAnchor,
            DefaultFacing: Facing.Right,
            SpeedUnitsPerSecond: VovachkaChaseValues.PolicemanSpeed,
            VisibleWhen: [new Sanet.Quest.Rules.Conditions.FlagSet(Flags.AlarmActive)])
    ];

    internal static IReadOnlyList<EndingDefinition> CreateEndings() =>
    [
        new EndingDefinition(Endings.Arrested, EndingKind.Failure, [Texts.PolicemanArrested]),
        new EndingDefinition(Endings.WrongVillage, EndingKind.Failure, [Texts.BusWrongVillage])
    ];
}
