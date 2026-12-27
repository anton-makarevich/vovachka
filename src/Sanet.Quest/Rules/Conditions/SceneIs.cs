using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Conditions;

/// <summary>Succeeds when the current scene equals the expected scene.</summary>
public sealed record SceneIs(SceneId Scene) : IQuestCondition
{
    /// <inheritdoc />
    public bool Evaluate(QuestConditionContext context) => context.State.CurrentScene == Scene;
}
