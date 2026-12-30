using Sanet.Quest.Runtime;

namespace Sanet.Vovachka.Presentation;

internal static class HostCueTranslator
{
    internal static HostCue? Translate(QuestEvent questEvent) =>
        questEvent switch
        {
            PlaySoundEvent sound => new SoundHostCue(sound.Cue, sound.Loop),
            StopSoundEvent stop => new StopSoundHostCue(stop.Cue),
            PlayMusicEvent music => new MusicHostCue(music.Cue),
            StopMusicEvent => new StopMusicHostCue(),
            PlayAnimationEvent animation => new AnimationHostCue(animation.Cue, animation.Actor),
            SceneChangedEvent change => new SceneTransitionHostCue(
                change.From,
                change.To,
                change.Spawn,
                change.Style,
                change.Cause),
            ShakeScreenEvent shake => new ShakeScreenHostCue(shake.DurationSeconds),
            _ => null
        };
}
