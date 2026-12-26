namespace Sanet.Quest.Core;

/// <summary>High-level status of a quest session.</summary>
public enum QuestStatus
{
    /// <summary>The quest is running.</summary>
    Running,

    /// <summary>The game reached an ending.</summary>
    Ended,

    /// <summary>The chapter is being restored.</summary>
    Restarting
}
