namespace Sanet.Quest.Validation;

/// <summary>Machine-readable category of a content validation error.</summary>
public enum QuestValidationErrorCode
{
    /// <summary>An identifier is empty or duplicated.</summary>
    InvalidOrDuplicateId,

    /// <summary>A referenced scene, spawn, item, actor, verb, dialogue, sequence or ending does not exist.</summary>
    UnknownReference,

    /// <summary>A text key is missing or empty.</summary>
    MissingTextKey,

    /// <summary>A definition contains invalid values or shapes.</summary>
    InvalidDefinition,

    /// <summary>A rule match is ambiguous or invalid.</summary>
    InvalidRuleMatch,

    /// <summary>A target, scene or rule lacks a required fallback rule.</summary>
    MissingFallbackRule,

    /// <summary>A scene cannot be reached from any chapter start.</summary>
    UnreachableScene,

    /// <summary>A chapter start scene cannot be reached from the previous chapter.</summary>
    UnreachableChapterStart,

    /// <summary>A connection condition is permanently unsatisfiable.</summary>
    ConditionDeadlock,

    /// <summary>A bidirectional or reverse connection link is inconsistent.</summary>
    InconsistentReverseLink,

    /// <summary>A scene cycle has no exit or terminal effect.</summary>
    CycleWithoutExit
}
