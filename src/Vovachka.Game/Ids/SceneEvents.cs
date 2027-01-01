using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable scene event identifiers.</summary>
public static class SceneEvents
{
    /// <summary>Runs when the hero enters the street.</summary>
    public static readonly SceneEventId StreetEnter = new("event.street.enter");

    /// <summary>Starts the dog encounter when entering Bekish yard.</summary>
    public static readonly SceneEventId BekishYardDogEnter = new("event.bekish-yard.dog-enter");

    /// <summary>Starts the win sequence when entering grandfather yard with the dog dead.</summary>
    public static readonly SceneEventId GrandfatherYardEnter = new("event.grandfather-yard.enter");
}
