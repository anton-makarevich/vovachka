using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable actor identifiers for the Vovachka world.</summary>
public static class Actors
{
    /// <summary>The player-controlled hero.</summary>
    public static readonly ActorId Hero = new("actor.hero");

    /// <summary>Pursuing policeman in Act II.</summary>
    public static readonly ActorId Policeman = new("actor.policeman");

    /// <summary>Bekish's dog in Act III.</summary>
    public static readonly ActorId Dog = new("actor.dog");
}
