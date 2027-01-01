using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Vovachka.Game;

internal sealed class ChapterAssetIndexCollector
{
    private readonly QuestDefinition _definition;
    private readonly Dictionary<ChapterId, HashSet<string>> _texturesByChapter = [];
    private readonly Dictionary<ChapterId, HashSet<AudioCueId>> _audioByChapter = [];
    private readonly HashSet<string> _globalTextures = [with(StringComparer.Ordinal)];
    private readonly HashSet<AudioCueId> _globalAudioCues = [];

    internal ChapterAssetIndexCollector(QuestDefinition definition)
    {
        _definition = definition;
    }

    internal void AddTexture(string? assetKey, ChapterId? chapter)
    {
        if (string.IsNullOrWhiteSpace(assetKey))
        {
            return;
        }

        var key = assetKey.Trim();
        if (chapter is { } scope)
        {
            GetOrCreate(_texturesByChapter, scope).Add(key);
        }

        if (chapter is null || ChapterAssetIndex.IsAlwaysRetainedTextureKey(key))
        {
            _globalTextures.Add(key);
        }
    }

    internal void AddAudio(AudioCueId cue, ChapterId? chapter)
    {
        if (string.IsNullOrWhiteSpace(cue.Value))
        {
            return;
        }

        if (chapter is { } scope)
        {
            GetOrCreate(_audioByChapter, scope).Add(cue);
        }
        else
        {
            _globalAudioCues.Add(cue);
        }
    }

    internal ChapterAssetIndex Build()
    {
        var textureReferences = new Dictionary<string, HashSet<ChapterId>>(StringComparer.Ordinal);
        foreach (var pair in _texturesByChapter)
        {
            foreach (var assetKey in pair.Value)
            {
                if (!textureReferences.TryGetValue(assetKey, out var chapters))
                {
                    chapters = [];
                    textureReferences[assetKey] = chapters;
                }

                chapters.Add(pair.Key);
            }
        }

        var audioReferences = new Dictionary<AudioCueId, HashSet<ChapterId>>();
        foreach (var pair in _audioByChapter)
        {
            foreach (var cue in pair.Value)
            {
                if (!audioReferences.TryGetValue(cue, out var chapters))
                {
                    chapters = [];
                    audioReferences[cue] = chapters;
                }

                chapters.Add(pair.Key);
            }
        }

        return new ChapterAssetIndex(
            _definition.Chapters.Select(chapter => chapter.Id).ToList(),
            textureReferences,
            audioReferences,
            _globalTextures,
            _globalAudioCues);
    }

    private static HashSet<TValue> GetOrCreate<TKey, TValue>(
        Dictionary<TKey, HashSet<TValue>> map,
        TKey key)
        where TKey : notnull
    {
        if (!map.TryGetValue(key, out var values))
        {
            values = [];
            map[key] = values;
        }

        return values;
    }
}
