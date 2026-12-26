using Sanet.Quest.Core;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Definitions;

/// <summary>Describes behaviour that runs when entering or leaving a scene.</summary>
public sealed record SceneEventDefinition(
    SceneEventId Id,
    SceneEventKind Kind,
    IReadOnlyList<IQuestCondition>? Conditions = null,
    IReadOnlyList<IQuestEffect>? Effects = null,
    SequenceId? Sequence = null);
