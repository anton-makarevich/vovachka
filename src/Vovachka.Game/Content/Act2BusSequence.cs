using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the Act II bus departure sequence.</summary>
internal static class Act2BusSequence
{
    internal static readonly ScenePoint RightEntryPosition = new(
        SceneGeometry.DefaultExtent.Width,
        Act2SceneSprites.BusStopPosition.Y);
    internal static readonly ScenePoint LeftExitPosition = new(
        -Act2SceneSprites.BusWidth,
        Act2SceneSprites.BusStopPosition.Y);
    internal static readonly TimeSpan TravelDuration = TimeSpan.FromSeconds(4);

    internal static IReadOnlyList<SequenceDefinition> Create() =>
    [
        new(
            Sequences.BusRide,
            SequenceScope.Scene,
            [
                new ApplyEffectsStep(
                [
                    new StopSound(AudioCues.Alarm),
                    new StopSound(AudioCues.PolicemanStep),
                    new PlaySound(AudioCues.BusEngine, Loop: true),
                    new SetFlag(Flags.BusVisible)
                ]),
                new MoveSceneSpriteStep(
                    Assets.BusStopBus,
                    RightEntryPosition,
                    Act2SceneSprites.BusStopPosition,
                    TravelDuration),
                new ApplyEffectsStep(
                [
                    new StopSound(AudioCues.BusEngine),
                    new PlaySound(AudioCues.BusStop, Loop: true),
                    new SetFlag(Flags.BusAtStop),
                    new SetActorVisible(Actors.Hero, false)
                ]),
                new WaitStep(TimeSpan.FromSeconds(5)),
                new ApplyEffectsStep(
                [
                    new ClearFlag(Flags.BusAtStop),
                    new StopSound(AudioCues.BusStop),
                    new PlaySound(AudioCues.BusEngine, Loop: true)
                ]),
                new MoveSceneSpriteStep(
                    Assets.BusStopBus,
                    Act2SceneSprites.BusStopPosition,
                    LeftExitPosition,
                    TravelDuration),
                new ApplyEffectsStep(
                [
                    new StopSound(AudioCues.BusEngine),
                    new ClearFlag(Flags.BusVisible),
                    new Conditional(
                        new FlagSet(Flags.BusCorrectDestination),
                        [new NavigateScene(Connections.BusStopToVillage)],
                        [
                            new PlayMusic(AudioCues.MusicFailure),
                            new EndGame(Endings.WrongVillage)
                        ])
                ])
            ])
    ];
}
