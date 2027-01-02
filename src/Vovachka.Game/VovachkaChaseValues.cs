using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game;

/// <summary>Golden gameplay values for the Act II policeman and Act III dog chases.</summary>
public static class VovachkaChaseValues
{
    /// <summary>Distance within which the policeman catches the hero.</summary>
    public const double PolicemanCaptureDistance = 30;

    /// <summary>Policeman movement speed in scene units per second.</summary>
    public const double PolicemanSpeed = 200;

    /// <summary>Initial policeman anchor when the hero entered from the left edge.</summary>
    public static readonly ScenePoint PolicemanLeftAnchor = new(100, 698);

    /// <summary>Initial policeman anchor when the hero entered from the right edge.</summary>
    public static readonly ScenePoint PolicemanRightAnchor = new(1000, 698);

    /// <summary>Distance into the scene from a top or bottom door entry where the policeman starts.</summary>
    public const double PolicemanDoorOffset = 100;

    /// <summary>Delay before the street, shop or exterior window alarm starts the policeman chase.</summary>
    public static readonly TimeSpan AlarmDelay = TimeSpan.FromSeconds(5);

    /// <summary>Delay before the pharmacy cabinet alarm starts the policeman chase.</summary>
    public static readonly TimeSpan PharmacyAlarmDelay = TimeSpan.FromSeconds(10);

    /// <summary>Distance within which the dog catches the hero.</summary>
    public const double DogCaptureDistance = 50;

    /// <summary>Dog movement speed in scene units per second.</summary>
    public const double DogSpeed = 300;

    /// <summary>Initial dog position when a new chase begins in the village.</summary>
    public static readonly ScenePoint DogVillageStart = new(550, 690);

    /// <summary>Initial dog position when a new chase begins in Bekish yard.</summary>
    public static readonly ScenePoint DogBekishStart = new(961, 600);

    /// <summary>Initial dog chase delay when entering Bekish yard.</summary>
    public static readonly TimeSpan DogBekishDelay = TimeSpan.FromSeconds(10);

    /// <summary>Village sleeping-dog wake duration.</summary>
    public static readonly TimeSpan DogVillageSleepDuration = TimeSpan.FromSeconds(10);

    /// <summary>Bekish yard sleeping-dog wake duration.</summary>
    public static readonly TimeSpan DogBekishSleepDuration = TimeSpan.FromSeconds(20);
}
