using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Rules;
using PolicemanEffects = Sanet.Vovachka.Game.Rules.Effects;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the shared Act II policeman pursuit sequence.</summary>
internal static class Act2PolicemanChaseSequences
{
    internal static IReadOnlyList<SequenceDefinition> Create() =>
    [
        ChaseSequenceFactory.CreateChaseSequence(
            Sequences.PolicemanChase,
            Actors.Policeman,
            Actors.Hero,
            VovachkaChaseValues.PolicemanCaptureDistance,
            [
                new PlaySound(AudioCues.Policeman),
                new PlaySound(AudioCues.PolicemanStep, Loop: true),
                new PolicemanEffects.PlacePolicemanAtHeroEntry(),
                new SetActorVisible(Actors.Policeman, true)
            ],
            Endings.Arrested,
            [AudioCues.Alarm, AudioCues.PolicemanStep])
    ];
}
