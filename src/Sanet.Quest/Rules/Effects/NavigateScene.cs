using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Navigates through a declared scene connection.</summary>
public sealed record NavigateScene(SceneConnectionId Connection) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Flow.NavigateConnection(Connection, context.EventBuffer);
}
