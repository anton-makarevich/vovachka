using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable audio cue identifiers used by Vovachka content.</summary>
public static class AudioCues
{
    /// <summary>Door or wardrobe sound effect.</summary>
    public static readonly AudioCueId Door = new("sfx.door");

    /// <summary>Item pickup sound effect.</summary>
    public static readonly AudioCueId Item = new("sfx.item");

    /// <summary>Hammer hit sound effect.</summary>
    public static readonly AudioCueId HammerHit = new("sfx.bol");

    /// <summary>Toilet sound effect.</summary>
    public static readonly AudioCueId Toilet = new("sfx.tual");

    /// <summary>Walking footstep sound effect.</summary>
    public static readonly AudioCueId Step = new("sfx.krok");

    /// <summary>Breaking glass sound effect.</summary>
    public static readonly AudioCueId Glass = new("sfx.glass");

    /// <summary>Policeman shout sound effect.</summary>
    public static readonly AudioCueId Mentor = new("sfx.mentor");

    /// <summary>Policeman footstep sound effect.</summary>
    public static readonly AudioCueId MentorStep = new("sfx.mentor-step");

    /// <summary>Alarm loop sound effect.</summary>
    public static readonly AudioCueId Alarm = new("sfx.alarm");

    /// <summary>Bus engine loop sound effect.</summary>
    public static readonly AudioCueId BusEngine = new("sfx.bus-engine");

    /// <summary>Bus stop sound effect.</summary>
    public static readonly AudioCueId BusStop = new("sfx.bus-stop");

    /// <summary>Hallway music theme.</summary>
    public static readonly AudioCueId MusicHall = new("music.hall");

    /// <summary>Street music theme.</summary>
    public static readonly AudioCueId MusicStreet = new("music.street");

    /// <summary>Failure ending music theme.</summary>
    public static readonly AudioCueId MusicFailure = new("music.failure");
}
