using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable dialogue identifiers.</summary>
public static class Dialogues
{
    /// <summary>Readable document dialogue for grandfather's letter.</summary>
    public static readonly DialogueId GrandfatherLetter = new("dialogue.grandfather-letter");

    /// <summary>Food shop keeper dialogue.</summary>
    public static readonly DialogueId Shop = new("dialogue.shop");

    /// <summary>Pharmacy dialogue.</summary>
    public static readonly DialogueId Pharmacy = new("dialogue.pharmacy");

    /// <summary>Bus ticket window dialogue.</summary>
    public static readonly DialogueId BusTicket = new("dialogue.bus-ticket");
}
