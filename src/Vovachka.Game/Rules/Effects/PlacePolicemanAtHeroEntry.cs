using Sanet.Quest.Rules.Effects;

namespace Sanet.Vovachka.Game.Rules.Effects;

/// <summary>Places the pursuing policeman using the hero's recorded scene entry side.</summary>
internal sealed record PlacePolicemanAtHeroEntry : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        PolicemanChasePlacement.PlaceAtHeroEntry(context);
}
