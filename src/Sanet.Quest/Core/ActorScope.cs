namespace Sanet.Quest.Core;

/// <summary>Lifetime of an actor definition.</summary>
public enum ActorScope
{
    /// <summary>The actor belongs to one scene.</summary>
    Scene,

    /// <summary>The actor belongs to the current chapter.</summary>
    Chapter,

    /// <summary>The actor persists for the whole game.</summary>
    Global
}
