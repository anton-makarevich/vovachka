namespace Sanet.Quest.Core;

/// <summary>How a scene connection can be triggered.</summary>
public enum SceneConnectionTrigger
{
    /// <summary>A portal, door, gate or transition area.</summary>
    Portal,

    /// <summary>Walking off a map edge.</summary>
    MapEdge,

    /// <summary>A travel node such as a station or teleporter.</summary>
    TravelNode,

    /// <summary>A clickable hotspot using the interaction pipeline.</summary>
    Hotspot,

    /// <summary>No player trigger; navigation is caused by script or chapters.</summary>
    Scripted
}
