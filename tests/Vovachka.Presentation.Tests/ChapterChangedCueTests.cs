using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.Presentation.Tests.Fixtures;

namespace Sanet.Vovachka.Presentation.Tests;

public class ChapterChangedCueTests
{
    [Fact]
    public void Update_WhenEnteringStreetFromAct1_RaisesChapterChangedCueAfterStreetMusic()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Update(TimeSpan.Zero);
        cues.Clear();

        game.Session.State.Flags.Add(Flags.ToiletDone);
        game.Session.State.Inventory.Add(Items.Key);
        game.Toolbar.SelectTool(Items.Key);
        game.Scene.ClickHotspot(Hotspots.HallExitStreet);
        game.Update(TimeSpan.FromSeconds(5));

        game.Session.State.Chapter.ShouldBe(Chapters.Act2);
        var musicIndex = cues.FindIndex(cue =>
            cue is MusicHostCue { Cue: var musicCue } && musicCue == AudioCues.MusicStreet);
        var chapterIndex = cues.FindIndex(cue =>
            cue is ChapterChangedHostCue { Chapter: var chapter } && chapter == Chapters.Act2);
        chapterIndex.ShouldBeGreaterThan(-1);
        musicIndex.ShouldBeGreaterThan(-1);
        chapterIndex.ShouldBeGreaterThan(musicIndex);
    }

    [Fact]
    public async Task LoadAsync_WhenLoadingAct2StreetSave_RaisesChapterChangedCueAfterStreetMusic()
    {
        var store = new InMemorySaveStore();
        var writer = TestGameFactory.CreateAct1Game(store: store.Store);
        writer.Update(TimeSpan.Zero);
        writer.Session.State.Flags.Add(Flags.ToiletDone);
        writer.Session.State.Chapter = Chapters.Act2;
        writer.Session.EnterScene(Scenes.Street, Spawns.StreetFromHall);
        await writer.SaveLoad.SaveAsync("street");

        var reader = TestGameFactory.CreateAct1Game(store: store.Store);
        var cues = new List<HostCue>();
        reader.HostCueRequested += (_, cue) => cues.Add(cue);
        reader.Update(TimeSpan.Zero);
        cues.Clear();

        await reader.SaveLoad.LoadAsync("street");

        reader.Scene.CurrentSceneId.ShouldBe(Scenes.Street);
        var musicIndex = cues.FindIndex(cue => cue is MusicHostCue);
        var chapterIndex = cues.FindIndex(cue => cue is ChapterChangedHostCue);
        cues.OfType<MusicHostCue>().ShouldHaveSingleItem().Cue.ShouldBe(AudioCues.MusicStreet);
        cues.OfType<ChapterChangedHostCue>().ShouldHaveSingleItem().Chapter.ShouldBe(Chapters.Act2);
        chapterIndex.ShouldBeGreaterThan(musicIndex);
    }

    [Fact]
    public void OnSessionReplaced_WhenStartingNewAct1Session_RaisesChapterChangedCueForNewSession()
    {
        var game = TestGameFactory.CreateAct1Game();
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);
        game.Update(TimeSpan.Zero);
        cues.Clear();

        game.Quest.NewGame();
        game.OnSessionReplaced();

        cues.OfType<ChapterChangedHostCue>().ShouldHaveSingleItem().Chapter.ShouldBe(Chapters.Act1);
    }

    [Fact]
    public void AttachHandlers_WhenSubscribedBeforeAttach_RaisesChapterChangedCueOnce()
    {
        var game = TestGameFactory.CreateAct1Game(dismissIntro: false);
        var cues = new List<HostCue>();
        game.HostCueRequested += (_, cue) => cues.Add(cue);

        game.AttachHandlers();
        game.Update(TimeSpan.Zero);

        cues.OfType<ChapterChangedHostCue>().ShouldHaveSingleItem().Chapter.ShouldBe(Chapters.Act1);
    }
}
