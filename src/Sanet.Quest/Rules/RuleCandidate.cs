using Sanet.Quest.Core;

namespace Sanet.Quest.Rules;

/// <summary>Candidate rule paired with its ordering key.</summary>
internal sealed record RuleCandidate(
    QuestRule Rule,
    RuleSpecificity Specificity,
    int Order,
    SceneConnectionId? ConnectionId = null);
