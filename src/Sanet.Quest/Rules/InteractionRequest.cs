using Sanet.Quest.Core;

namespace Sanet.Quest.Rules;

/// <summary>Names the verb, tool and target of an interaction.</summary>
public sealed record InteractionRequest(
    VerbId? Verb,
    ItemId? Tool,
    InteractionTarget Target,
    ScenePoint? Position = null,
    InteractionApproach Approach = InteractionApproach.Auto);
