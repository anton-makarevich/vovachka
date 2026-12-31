using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable ending identifiers.</summary>
public static class Endings
{
    /// <summary>Hero kills himself with the hammer.</summary>
    public static readonly EndingId Suicide = new("ending.suicide");

    /// <summary>Hero enters the street without using the toilet first.</summary>
    public static readonly EndingId ToiletAccident = new("ending.toilet-accident");

    /// <summary>Policeman catches the hero in Act II.</summary>
    public static readonly EndingId Arrested = new("ending.arrested");

    /// <summary>Bus reaches the wrong village.</summary>
    public static readonly EndingId WrongVillage = new("ending.wrong-village");

    /// <summary>Bekish's dog catches the hero in Act III.</summary>
    public static readonly EndingId DogCatch = new("ending.dog-catch");

    /// <summary>Hero kills the dog and reaches grandfather's house.</summary>
    public static readonly EndingId Win = new("ending.win");
}
