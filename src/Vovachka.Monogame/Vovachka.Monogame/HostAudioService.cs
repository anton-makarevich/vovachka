using System.Diagnostics;
using Microsoft.Xna.Framework.Audio;
using Sanet.Quest.Core;

namespace Sanet.Vovachka.Monogame;

internal sealed class HostAudioService : IDisposable
{
    private readonly GameAssetProvider _assets;
    private readonly HostSettings _settings;
    private readonly Dictionary<string, SoundEffect> _effects = [with(StringComparer.Ordinal)];
    private readonly HashSet<string> _missingCues = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, SoundEffectInstance> _loopingSoundInstances = [with(StringComparer.Ordinal)];
    private SoundEffectInstance? _musicInstance;
    private string? _musicCue;
    private bool _disposed;

    public HostAudioService(GameAssetProvider assets, HostSettings settings)
    {
        ArgumentNullException.ThrowIfNull(assets);
        ArgumentNullException.ThrowIfNull(settings);
        _assets = assets;
        _settings = settings;
    }

    public void PlaySound(AudioCueId cue, bool loop)
    {
        if (_disposed)
        {
            return;
        }

        var effect = LoadEffect(cue);
        if (effect is null)
        {
            return;
        }

        try
        {
            if (loop)
            {
                var cueKey = cue.Value;
                StopLoopingSound(cueKey);
                var instance = effect.CreateInstance();
                instance.IsLooped = true;
                instance.Volume = GetSfxVolume();
                instance.Play();
                _loopingSoundInstances[cueKey] = instance;
            }
            else
            {
                effect.Play(GetSfxVolume(), 0f, 0f);
            }
        }
        catch (Exception)
        {
            // Audio device failures must never interrupt gameplay.
        }
    }

    public void PlayMusic(AudioCueId cue)
    {
        if (_disposed)
        {
            return;
        }

        if (string.Equals(_musicCue, cue.Value, StringComparison.Ordinal) &&
            _musicInstance?.State == SoundState.Playing)
        {
            return;
        }

        StopMusic();
        var effect = LoadEffect(cue);
        if (effect is null)
        {
            return;
        }

        try
        {
            _musicInstance = effect.CreateInstance();
            _musicInstance.IsLooped = true;
            _musicInstance.Volume = GetMusicVolume();
            _musicInstance.Play();
            _musicCue = cue.Value;
        }
        catch (Exception)
        {
            _musicCue = null;
            _musicInstance?.Dispose();
            _musicInstance = null;
        }
    }

    public void StopMusic()
    {
        if (_musicInstance is not null)
        {
            try
            {
                _musicInstance.Stop();
            }
            catch (Exception)
            {
                // Ignore device failures while shutting down a cue.
            }

            _musicInstance.Dispose();
            _musicInstance = null;
        }

        _musicCue = null;
    }

    public void Release(IReadOnlyCollection<AudioCueId> cueIds)
    {
        ArgumentNullException.ThrowIfNull(cueIds);
        if (_disposed)
        {
            return;
        }

        foreach (var cue in cueIds)
        {
            var cueKey = cue.Value;
            if (string.Equals(_musicCue, cueKey, StringComparison.Ordinal))
            {
                StopMusic();
            }

            StopLoopingSound(cueKey);
            _missingCues.Remove(cueKey);
            if (_effects.Remove(cueKey, out var effect))
            {
                effect.Dispose();
            }
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        StopMusic();
        StopLoopingSound();
        foreach (var effect in _effects.Values)
        {
            effect.Dispose();
        }

        _effects.Clear();
        GC.SuppressFinalize(this);
    }

    private SoundEffect? LoadEffect(AudioCueId cue)
    {
        if (_effects.TryGetValue(cue.Value, out var existing))
        {
            return existing;
        }

        if (_missingCues.Contains(cue.Value))
        {
            return null;
        }

        try
        {
            using var stream = _assets.TryOpenAudioStream(cue);
            if (stream is null)
            {
                _missingCues.Add(cue.Value);
                Debug.WriteLine($"Recovered audio cue '{cue.Value}' was not found under Content/Audio.");
                return null;
            }

            var effect = SoundEffect.FromStream(stream);
            _effects[cue.Value] = effect;
            return effect;
        }
        catch (Exception exception)
        {
            _missingCues.Add(cue.Value);
            Debug.WriteLine($"Audio cue '{cue.Value}' could not be loaded: {exception.Message}");
            return null;
        }
    }

    public void StopLoopingSound(AudioCueId? cue = null)
    {
        if (cue is { } activeCue)
        {
            StopLoopingSound(activeCue.Value);
            return;
        }

        foreach (var instance in _loopingSoundInstances.Values)
        {
            StopLoopingSound(instance);
        }

        _loopingSoundInstances.Clear();
    }

    private void StopLoopingSound(string cueKey)
    {
        if (_loopingSoundInstances.Remove(cueKey, out var instance))
        {
            StopLoopingSound(instance);
        }
    }

    private static void StopLoopingSound(SoundEffectInstance instance)
    {
        try
        {
            instance.Stop();
        }
        catch (Exception)
        {
            // Ignore device failures while shutting down a looping cue.
        }

        instance.Dispose();
    }

    private float GetMusicVolume() => _settings.IsMuted ? 0f : Math.Clamp(_settings.MusicVolume, 0f, 1f);

    private float GetSfxVolume() => _settings.IsMuted ? 0f : Math.Clamp(_settings.SfxVolume, 0f, 1f);
}
