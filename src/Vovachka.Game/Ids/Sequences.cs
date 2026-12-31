using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable deterministic sequence identifiers.</summary>
public static class Sequences
{
    /// <summary>Walk-then-take sequence for the hallway letter.</summary>
    public static readonly SequenceId HallLetterTake = new("sequence.hall.letter.take");

    /// <summary>Walk-then-take sequence for the bedroom hammer.</summary>
    public static readonly SequenceId BedroomHammerTake = new("sequence.bedroom.hammer.take");

    /// <summary>Walk-then-take sequence for Sashka's pencil behind the bedroom table.</summary>
    public static readonly SequenceId BedroomPencilTake = new("sequence.bedroom.pencil.take");

    /// <summary>Walk-then-take sequence for the living-room key.</summary>
    public static readonly SequenceId LivingKeyTake = new("sequence.living.key.take");

    /// <summary>Walk-then-take sequence for the living-room wallet.</summary>
    public static readonly SequenceId LivingWalletTake = new("sequence.living.wallet.take");

    /// <summary>Toilet sequence in the corridor.</summary>
    public static readonly SequenceId CorridorToilet = new("sequence.corridor.toilet");

    /// <summary>Timed joke sequence for switching the bedroom lamp on.</summary>
    public static readonly SequenceId BedroomLamp = new("sequence.bedroom.lamp");

    /// <summary>Street transition and entry-gate sequence.</summary>
    public static readonly SequenceId StreetTransition = new("sequence.street-transition");

    /// <summary>Five-second window alarm delay before the policeman starts hunting.</summary>
    public static readonly SequenceId AlarmDelay = new("sequence.alarm.delay");

    /// <summary>Ten-second pharmacy glass alarm delay before the policeman starts hunting.</summary>
    public static readonly SequenceId PharmacyAlarmDelay = new("sequence.pharmacy-alarm.delay");

    /// <summary>Policeman pursuit in the street.</summary>
    public static readonly SequenceId PolicemanChaseStreet = new("sequence.policeman.chase.street");

    /// <summary>Policeman pursuit outside the shop.</summary>
    public static readonly SequenceId PolicemanChaseShopExterior = new("sequence.policeman.chase.shop-exterior");

    /// <summary>Policeman pursuit outside the pharmacy.</summary>
    public static readonly SequenceId PolicemanChasePharmacyExterior = new("sequence.policeman.chase.pharmacy-exterior");

    /// <summary>Policeman pursuit inside the shop.</summary>
    public static readonly SequenceId PolicemanChaseShopInterior = new("sequence.policeman.chase.shop-interior");

    /// <summary>Policeman pursuit inside the pharmacy.</summary>
    public static readonly SequenceId PolicemanChasePharmacyInterior = new("sequence.policeman.chase.pharmacy-interior");

    /// <summary>Policeman pursuit at the bus stop.</summary>
    public static readonly SequenceId PolicemanChaseBusStop = new("sequence.policeman.chase.bus-stop");

    /// <summary>Walk-then-take sequence for the pharmacy sleeping pills.</summary>
    public static readonly SequenceId PharmacyPillsTake = new("sequence.pharmacy.pills.take");

    /// <summary>Bus departure sequence and destination resolution.</summary>
    public static readonly SequenceId BusRide = new("sequence.bus.ride");

    /// <summary>Act III village arrival bus sequence.</summary>
    public static readonly SequenceId Act3Arrival = new("sequence.act3.arrival");

    /// <summary>Delayed dog chase start on entering Bekish yard.</summary>
    public static readonly SequenceId DogChaseBekishYard = new("sequence.dog.chase.bekish-yard");

    /// <summary>Active dog pursuit across Act III scenes.</summary>
    public static readonly SequenceId DogPursuit = new("sequence.dog.chase.pursuit");

    /// <summary>Sleeping dog wake timer in the village.</summary>
    public static readonly SequenceId DogSleepVillage = new("sequence.dog.sleep.village");

    /// <summary>Sleeping dog wake timer in Bekish yard.</summary>
    public static readonly SequenceId DogSleepBekishYard = new("sequence.dog.sleep.bekish-yard");

    /// <summary>Dog retreat after a hammer hit.</summary>
    public static readonly SequenceId DogRetreat = new("sequence.dog.retreat");

    /// <summary>Grandfather yard winning sequence.</summary>
    public static readonly SequenceId GrandfatherEnding = new("sequence.ending.win");
}
