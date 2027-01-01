using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable story flag identifiers.</summary>
public static class Flags
{
    /// <summary>Whether the hallway wardrobe is open.</summary>
    public static readonly FlagId HallWardrobeOpen = new("flag.hall.wardrobe.open");

    /// <summary>Whether the hero has taken the bag.</summary>
    public static readonly FlagId BagAcquired = new("flag.bag.acquired");

    /// <summary>Whether the hero has used the toilet.</summary>
    public static readonly FlagId ToiletDone = new("flag.toilet.done");

    /// <summary>Whether the bedroom lamp is on.</summary>
    public static readonly FlagId BedroomLampOn = new("flag.bedroom.lamp.on");

    /// <summary>Whether the hero has drawn in Sashka's book with the pencil.</summary>
    public static readonly FlagId BedroomBookDrawn = new("flag.bedroom.book.drawn");

    /// <summary>Whether the living-room door is open.</summary>
    public static readonly FlagId LivingDoorOpen = new("flag.living.door.open");

    /// <summary>Whether the corridor toilet door is open.</summary>
    public static readonly FlagId CorridorToiletOpen = new("flag.corridor.toilet.open");

    /// <summary>Whether the Act II street entry gate has already run.</summary>
    public static readonly FlagId StreetEntered = new("flag.street.entered");

    /// <summary>Whether the left street window is broken.</summary>
    public static readonly FlagId StreetWindowLeftBroken = new("flag.street.window-left.broken");

    /// <summary>Whether the middle street window is broken.</summary>
    public static readonly FlagId StreetWindowMiddleBroken = new("flag.street.window-middle.broken");

    /// <summary>Whether the shared right neighbor window is broken.</summary>
    public static readonly FlagId RightNeighborWindowBroken = new("flag.window.right-neighbor.broken");

    /// <summary>Whether the shop facade window is broken.</summary>
    public static readonly FlagId ShopWindowBroken = new("flag.shop.window.broken");

    /// <summary>Whether the pharmacy facade window is broken.</summary>
    public static readonly FlagId PharmacyWindowBroken = new("flag.pharmacy.window.broken");

    /// <summary>Whether the pharmacy medicine cabinet glass is broken.</summary>
    public static readonly FlagId PharmacyGlassBroken = new("flag.pharmacy.glass.broken");

    /// <summary>Whether the pharmacy sleeping pills have been taken.</summary>
    public static readonly FlagId PharmacyPillsTaken = new("flag.pharmacy.pills.taken");

    /// <summary>Whether the alarm is active and the policeman is hunting.</summary>
    public static readonly FlagId AlarmActive = new("flag.alarm.active");

    /// <summary>Whether bread has been purchased from the shop.</summary>
    public static readonly FlagId ShopBreadSold = new("flag.shop.bread.sold");

    /// <summary>Whether a baton has been purchased from the shop.</summary>
    public static readonly FlagId ShopBatonSold = new("flag.shop.baton.sold");

    /// <summary>Whether milk has been purchased from the shop.</summary>
    public static readonly FlagId ShopMilkSold = new("flag.shop.milk.sold");

    /// <summary>Whether cola has been purchased from the shop.</summary>
    public static readonly FlagId ShopColaSold = new("flag.shop.cola.sold");

    /// <summary>Whether sausage has been purchased from the shop.</summary>
    public static readonly FlagId ShopSausageSold = new("flag.shop.sausage.sold");

    /// <summary>Whether moonshine has been purchased from the shop.</summary>
    public static readonly FlagId ShopMoonshineSold = new("flag.shop.moonshine.sold");

    /// <summary>Whether vitamins have been purchased from the pharmacy.</summary>
    public static readonly FlagId PharmacyVitaminsSold = new("flag.pharmacy.vitamins.sold");

    /// <summary>Whether aspirin has been purchased from the pharmacy.</summary>
    public static readonly FlagId PharmacyAspirinSold = new("flag.pharmacy.aspirin.sold");

    /// <summary>Whether a bus ticket to the correct destination has been bought.</summary>
    public static readonly FlagId BusCorrectDestination = new("flag.bus.correct-destination");

    /// <summary>Whether the animated bus overlay is currently visible.</summary>
    public static readonly FlagId BusVisible = new("flag.bus.visible");

    /// <summary>Whether the hero has drawn Sashka's slogan on the left side of the bus-stop fence.</summary>
    public static readonly FlagId BusStopFenceLeftDrawn = new("flag.bus-stop.fence.left.drawn");

    /// <summary>Whether the hero has drawn Sashka's slogan on the right side of the bus-stop fence.</summary>
    public static readonly FlagId BusStopFenceRightDrawn = new("flag.bus-stop.fence.right.drawn");

    /// <summary>Whether Bekish's dog is dead.</summary>
    public static readonly FlagId DogDead = new("flag.dog.dead");

    /// <summary>Whether Bekish's dog is asleep from sleeping sausage.</summary>
    public static readonly FlagId DogAsleep = new("flag.dog.asleep");

    /// <summary>Whether Bekish's dog is actively chasing the hero.</summary>
    public static readonly FlagId DogChasing = new("flag.dog.chasing");

    /// <summary>Whether the winning grandparents scene is visible.</summary>
    public static readonly FlagId EndingWin = new("flag.ending.win");
}
