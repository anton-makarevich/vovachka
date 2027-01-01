using Sanet.Quest.Core;
using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.Monogame;

internal sealed class HostCueHandler
{
    private const float ShakeMagnitude = 8f;
    private const double DefaultTransitionFadeSeconds = 0.25;
    private readonly HostAudioService _audio;
    private readonly HostAssetScopeController _assetScope;
    private double _shakeRemaining;
    private double _shakeDuration;
    private double _fadeRemaining;
    private double _fadeDuration;

    public HostCueHandler(HostAudioService audio, HostAssetScopeController assetScope)
    {
        ArgumentNullException.ThrowIfNull(audio);
        ArgumentNullException.ThrowIfNull(assetScope);
        _audio = audio;
        _assetScope = assetScope;
    }

    public AnimationCueId? LastAnimationCue { get; private set; }

    public ActorId? LastAnimationActor { get; private set; }

    public float TransitionAlpha =>
        _fadeDuration <= 0 || _fadeRemaining <= 0
            ? 0f
            : (float)Math.Clamp(_fadeRemaining / _fadeDuration, 0, 1);

    public void Handle(HostCue cue)
    {
        switch (cue)
        {
            case SoundHostCue sound:
                _audio.PlaySound(sound.Cue, sound.Loop);
                break;
            case MusicHostCue music:
                _audio.PlayMusic(music.Cue);
                break;
            case StopSoundHostCue stopSound:
                _audio.StopLoopingSound(stopSound.Cue);
                break;
            case StopMusicHostCue:
                _audio.StopMusic();
                break;
            case AnimationHostCue animation:
                LastAnimationCue = animation.Cue;
                LastAnimationActor = animation.Actor;
                break;
            case SceneTransitionHostCue transition:
                StartTransition(transition.Style);
                break;
            case ShakeScreenHostCue shake:
                StartShake(shake.DurationSeconds);
                break;
            case ChapterChangedHostCue chapter:
                _assetScope.QueueChapterRelease(chapter.Chapter);
                break;
        }
    }

    public void QueueReleaseAllChapterScopedAssets() => _assetScope.QueueReleaseAll();

    public void Update(TimeSpan delta)
    {
        var seconds = delta.TotalSeconds;
        _shakeRemaining = Math.Max(0, _shakeRemaining - seconds);
        _fadeRemaining = Math.Max(0, _fadeRemaining - seconds);
        _assetScope.Apply();
    }

    public (float X, float Y) GetShakeOffset()
    {
        if (_shakeDuration <= 0 || _shakeRemaining <= 0)
        {
            return (0f, 0f);
        }

        var strength = (float)(_shakeRemaining / _shakeDuration);
        var phase = (float)(_shakeRemaining * 120);
        return (MathF.Sin(phase) * ShakeMagnitude * strength, MathF.Cos(phase * 1.3f) * ShakeMagnitude * 0.5f * strength);
    }

    private void StartTransition(SceneTransitionStyle style)
    {
        if (style == SceneTransitionStyle.Instant)
        {
            _fadeRemaining = 0;
            _fadeDuration = 0;
            return;
        }

        _fadeDuration = DefaultTransitionFadeSeconds;
        _fadeRemaining = _fadeDuration;
    }

    private void StartShake(double durationSeconds)
    {
        if (durationSeconds <= 0)
        {
            return;
        }

        _shakeDuration = durationSeconds;
        _shakeRemaining = durationSeconds;
    }
}
