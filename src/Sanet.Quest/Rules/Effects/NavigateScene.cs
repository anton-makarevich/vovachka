namespace Sanet.Quest;

/// <summary>Navigates through a declared scene connection.</summary>
public sealed record NavigateScene(SceneConnectionId Connection) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Flow.NavigateConnection(Connection, context.EventBuffer);
}
