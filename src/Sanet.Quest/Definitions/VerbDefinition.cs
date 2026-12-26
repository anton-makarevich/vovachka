using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Describes a verb that can be used in interaction requests.</summary>
public sealed record VerbDefinition(
    VerbId Id,
    TextKey Name,
    string? CursorKey = null,
    bool AcceptsScenePosition = false,
    bool AcceptsTarget = true,
    InteractionApproach DefaultApproach = InteractionApproach.Auto,
    int Priority = 0);
