using Sanet.Quest.Core;
using Sanet.Vovachka.Game;

namespace Sanet.Vovachka.Monogame;

internal sealed class HostAssetScopeController
{
    private readonly GameAssetProvider _assets;
    private readonly HostAudioService _audio;
    private readonly ChapterAssetIndex _index;
    private readonly Lock _gate = new();
    private ChapterId? _pendingChapter;
    private bool _pendingReleaseAll;

    public HostAssetScopeController(
        GameAssetProvider assets,
        HostAudioService audio,
        ChapterAssetIndex index)
    {
        ArgumentNullException.ThrowIfNull(assets);
        ArgumentNullException.ThrowIfNull(audio);
        ArgumentNullException.ThrowIfNull(index);
        _assets = assets;
        _audio = audio;
        _index = index;
    }

    public void QueueChapterRelease(ChapterId chapter)
    {
        lock (_gate)
        {
            _pendingChapter = chapter;
        }
    }

    public void QueueReleaseAll()
    {
        lock (_gate)
        {
            _pendingReleaseAll = true;
        }
    }

    public void Apply()
    {
        ChapterId? chapter;
        bool releaseAll;
        lock (_gate)
        {
            chapter = _pendingChapter;
            releaseAll = _pendingReleaseAll;
            _pendingChapter = null;
            _pendingReleaseAll = false;
        }

        if (releaseAll)
        {
            Release(_index.GetChapterScopedTextures(), _index.GetChapterScopedAudioCues());
            return;
        }

        if (chapter is { } activeChapter)
        {
            Release(
                _index.GetReleasableTextures(activeChapter),
                _index.GetReleasableAudioCues(activeChapter));
        }
    }

    private void Release(
        IReadOnlyCollection<string> textureKeys,
        IReadOnlyCollection<AudioCueId> audioCues)
    {
        _audio.Release(audioCues);
        _assets.Release(textureKeys);
    }
}
