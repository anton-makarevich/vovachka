namespace Sanet.Quest.Core;

/// <summary>How an interaction approaches its target.</summary>
public enum InteractionApproach
{
    /// <summary>Let the rule, verb or target decide.</summary>
    Auto,

    /// <summary>Apply effects immediately without walking.</summary>
    Immediate,

    /// <summary>Walk into interaction range and then apply effects.</summary>
    WalkThenApply,

    /// <summary>Only walk to the target position.</summary>
    WalkOnly
}
