namespace Sanet.Quest.Core;

/// <summary>Reason the runtime is paused.</summary>
public enum PauseReason
{
    /// <summary>The inventory is open.</summary>
    Inventory,

    /// <summary>A dialogue is active.</summary>
    Dialogue,

    /// <summary>A menu is open.</summary>
    Menu,

    /// <summary>A cutscene pause is active.</summary>
    Cutscene
}
