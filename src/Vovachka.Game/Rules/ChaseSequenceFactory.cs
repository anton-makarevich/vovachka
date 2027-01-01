using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds shared chapter-scoped chase sequences with capture cleanup.</summary>
internal static class ChaseSequenceFactory
{
    internal static SequenceDefinition CreateChaseSequence(
        SequenceId id,
        ActorId pursuer,
        ActorId target,
        double captureDistance,
        IReadOnlyList<IQuestEffect> startEffects,
        EndingId captureEnding,
        IReadOnlyList<AudioCueId>? stopAudioOnCapture = null)
    {
        var captureEffects = new List<IQuestEffect>();
        if (stopAudioOnCapture is not null)
        {
            foreach (var cue in stopAudioOnCapture)
            {
                captureEffects.Add(new StopSound(cue));
            }
        }

        captureEffects.Add(new PlayMusic(AudioCues.MusicFailure));
        captureEffects.Add(new EndGame(captureEnding));
        return new SequenceDefinition(
            id,
            SequenceScope.Chapter,
            [
                new ApplyEffectsStep(startEffects),
                new PursueActorStep(pursuer, target, captureDistance, captureEffects)
            ],
            LocksInput: false);
    }
}
