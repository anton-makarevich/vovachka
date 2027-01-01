using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game;

/// <summary>
/// Maps content assets and audio cues to the chapters that reference them so hosts can
/// release resources that later chapters no longer need.
/// </summary>
public sealed class ChapterAssetIndex
{
    private static readonly string[] AlwaysRetainedTexturePrefixes =
    [
        "item.",
        "verb.",
        "cursor.",
        "ui.",
        "actor.hero."
    ];

    private readonly IReadOnlyList<ChapterId> _chapters;
    private readonly Dictionary<ChapterId, int> _chapterOrder;
    private readonly Dictionary<string, IReadOnlyList<ChapterId>> _textureChapters;
    private readonly Dictionary<AudioCueId, IReadOnlyList<ChapterId>> _audioChapters;
    private readonly HashSet<string> _globalTextures;
    private readonly HashSet<AudioCueId> _globalAudioCues;

    internal ChapterAssetIndex(
        IReadOnlyList<ChapterId> chapters,
        IReadOnlyDictionary<string, HashSet<ChapterId>> textureReferences,
        IReadOnlyDictionary<AudioCueId, HashSet<ChapterId>> audioReferences,
        IReadOnlySet<string> globalTextures,
        IReadOnlySet<AudioCueId> globalAudioCues)
    {
        ArgumentNullException.ThrowIfNull(chapters);
        ArgumentNullException.ThrowIfNull(textureReferences);
        ArgumentNullException.ThrowIfNull(audioReferences);
        ArgumentNullException.ThrowIfNull(globalTextures);
        ArgumentNullException.ThrowIfNull(globalAudioCues);
        _chapters = [.. chapters];
        _chapterOrder = [];
        for (var index = 0; index < _chapters.Count; index++)
        {
            _chapterOrder[_chapters[index]] = index;
        }

        _textureChapters = [with(StringComparer.Ordinal)];
        foreach (var pair in textureReferences)
        {
            if (pair.Value.Count == 0)
            {
                continue;
            }

            _textureChapters[pair.Key] = OrderChapters(pair.Value);
        }

        _audioChapters = [];
        _globalAudioCues = [.. globalAudioCues];
        foreach (var pair in audioReferences)
        {
            if (pair.Value.Count == 0)
            {
                continue;
            }

            var ordered = OrderChapters(pair.Value);
            _audioChapters[pair.Key] = ordered;
            if (ordered.Count > 1)
            {
                _globalAudioCues.Add(pair.Key);
            }
        }

        _globalTextures = [.. globalTextures];
        foreach (var assetKey in _textureChapters.Keys)
        {
            if (IsAlwaysRetainedTextureKey(assetKey))
            {
                _globalTextures.Add(assetKey);
            }
        }
    }

    /// <summary>Chapters in story order.</summary>
    public IReadOnlyList<ChapterId> Chapters => _chapters;

    /// <summary>Asset keys retained for the whole application lifetime.</summary>
    public IReadOnlyCollection<string> GlobalTextureKeys =>
        [.. _globalTextures.Order(StringComparer.Ordinal)];

    /// <summary>Audio cues retained for the whole application lifetime.</summary>
    public IReadOnlyCollection<AudioCueId> GlobalAudioCues =>
        [.. _globalAudioCues.OrderBy(cue => cue.Value, StringComparer.Ordinal)];

    /// <summary>Asset keys assigned to chapter scopes.</summary>
    public IReadOnlyCollection<string> ChapterScopedTextureKeys =>
        [.. _textureChapters.Keys
            .Where(assetKey => !IsGlobalTexture(assetKey))
            .Order(StringComparer.Ordinal)];

    /// <summary>Audio cues assigned to chapter scopes.</summary>
    public IReadOnlyCollection<AudioCueId> ChapterScopedAudioCues =>
        [.. _audioChapters.Keys
            .Where(cue => !IsGlobalAudioCue(cue))
            .OrderBy(cue => cue.Value, StringComparer.Ordinal)];

    /// <summary>Returns the chapters that reference the supplied texture asset key.</summary>
    public IReadOnlyList<ChapterId> GetTextureChapters(string assetKey) =>
        _textureChapters.TryGetValue(assetKey, out var chapters) ? chapters : [];

    /// <summary>Returns the chapters that reference the supplied audio cue.</summary>
    public IReadOnlyList<ChapterId> GetAudioChapters(AudioCueId cue) =>
        _audioChapters.TryGetValue(cue, out var chapters) ? chapters : [];

    /// <summary>Returns whether a texture asset key is retained regardless of chapter.</summary>
    public bool IsGlobalTexture(string assetKey) =>
        _globalTextures.Contains(assetKey) || IsAlwaysRetainedTextureKey(assetKey);

    /// <summary>Returns whether an audio cue is retained regardless of chapter.</summary>
    public bool IsGlobalAudioCue(AudioCueId cue) =>
        _globalAudioCues.Contains(cue) || !_audioChapters.ContainsKey(cue);

    /// <summary>
    /// Returns chapter-scoped texture keys whose last referencing chapter is before
    /// <paramref name="activeChapter"/>.
    /// </summary>
    public IReadOnlyCollection<string> GetReleasableTextures(ChapterId activeChapter)
    {
        if (!_chapterOrder.TryGetValue(activeChapter, out var activeIndex))
        {
            return [];
        }

        return
        [
            .. _textureChapters
                .Where(pair => !IsGlobalTexture(pair.Key) &&
                               LastChapterIndex(pair.Value) < activeIndex)
                .Select(pair => pair.Key)
                .Order(StringComparer.Ordinal)
        ];
    }

    /// <summary>
    /// Returns chapter-scoped audio cues whose last referencing chapter is before
    /// <paramref name="activeChapter"/>.
    /// </summary>
    public IReadOnlyCollection<AudioCueId> GetReleasableAudioCues(ChapterId activeChapter)
    {
        if (!_chapterOrder.TryGetValue(activeChapter, out var activeIndex))
        {
            return [];
        }

        return
        [
            .. _audioChapters
                .Where(pair => !IsGlobalAudioCue(pair.Key) &&
                               LastChapterIndex(pair.Value) < activeIndex)
                .Select(pair => pair.Key)
                .OrderBy(cue => cue.Value, StringComparer.Ordinal)
        ];
    }

    /// <summary>Returns every chapter-scoped texture key, regardless of chapter.</summary>
    public IReadOnlyCollection<string> GetChapterScopedTextures() => ChapterScopedTextureKeys;

    /// <summary>Returns every chapter-scoped audio cue, regardless of chapter.</summary>
    public IReadOnlyCollection<AudioCueId> GetChapterScopedAudioCues() => ChapterScopedAudioCues;

    internal static bool IsAlwaysRetainedTextureKey(string assetKey)
    {
        foreach (var prefix in AlwaysRetainedTexturePrefixes)
        {
            if (assetKey.StartsWith(prefix, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private IReadOnlyList<ChapterId> OrderChapters(HashSet<ChapterId> chapters) =>
        [.. chapters
            .OrderBy(chapter => _chapterOrder.TryGetValue(chapter, out var index) ? index : int.MaxValue)];

    private int LastChapterIndex(IReadOnlyList<ChapterId> chapters)
    {
        var maximum = -1;
        foreach (var chapter in chapters)
        {
            if (_chapterOrder.TryGetValue(chapter, out var index) && index > maximum)
            {
                maximum = index;
            }
        }

        return maximum;
    }
}
