using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable deterministic sequence identifiers.</summary>
public static class Sequences
{
    /// <summary>Walk-then-take sequence for the hallway letter.</summary>
    public static readonly SequenceId HallLetterTake = new("sequence.hall.letter.take");

    /// <summary>Walk-then-take sequence for the bedroom hammer.</summary>
    public static readonly SequenceId BedroomHammerTake = new("sequence.bedroom.hammer.take");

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
}
