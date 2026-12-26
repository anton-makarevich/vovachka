using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Ends the game with an ending.</summary>
public sealed record EndGame(EndingId Ending) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Chapters.EndGame(Ending, context.EventBuffer);
}
