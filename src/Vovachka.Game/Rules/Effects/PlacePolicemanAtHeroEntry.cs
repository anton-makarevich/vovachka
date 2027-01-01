using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules.Effects;

/// <summary>Places the pursuing policeman using the hero's recorded scene entry side.</summary>
internal sealed record PlacePolicemanAtHeroEntry : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        ChasePlacement.PlaceAtHeroEntry(context, Actors.Policeman);
}
