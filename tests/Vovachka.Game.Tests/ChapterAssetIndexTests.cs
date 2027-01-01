using System.Reflection;
using Sanet.Quest.Core;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Tests;

public class ChapterAssetIndexTests
{
    [Fact]
    public void CreateAssetIndex_EveryDeclaredTextureAsset_IsClassified()
    {
        var index = VovachkaWorld.CreateAssetIndex();
        var keys = typeof(Assets)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!);

        foreach (var key in keys)
        {
            (index.IsGlobalTexture(key) || index.GetTextureChapters(key).Count > 0)
                .ShouldBeTrue($"Texture asset '{key}' is not classified by the chapter asset index.");
        }
    }

    [Fact]
    public void CreateAssetIndex_EveryDeclaredAudioCue_IsClassified()
    {
        var index = VovachkaWorld.CreateAssetIndex();
        var cues = typeof(AudioCues)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.FieldType == typeof(AudioCueId))
            .Select(field => (AudioCueId)field.GetValue(null)!);

        foreach (var cue in cues)
        {
            (index.IsGlobalAudioCue(cue) || index.GetAudioChapters(cue).Count > 0)
                .ShouldBeTrue($"Audio cue '{cue}' is not classified by the chapter asset index.");
        }
    }

    [Fact]
    public void GetReleasableAssets_ActiveAct2_ReleasesChapterScopedAssetsNotReferencedByAct2()
    {
        var index = VovachkaWorld.CreateAssetIndex();

        var textures = index.GetReleasableTextures(Chapters.Act2);
        var cues = index.GetReleasableAudioCues(Chapters.Act2);

        textures.ShouldContain(Assets.HallwayBackground);
        textures.ShouldContain(Assets.BedroomBackground);
        textures.ShouldContain(Assets.LivingBackground);
        textures.ShouldContain(Assets.CorridorBackground);
        textures.ShouldContain(Assets.HallWardrobeOpenOverlay);
        textures.ShouldContain(Assets.VillageBackground);
        textures.ShouldNotContain(Assets.StreetBackground);
        textures.ShouldNotContain(Assets.BusStopBus);
        textures.ShouldNotContain(Assets.HeroIdleFrame);
        textures.ShouldNotContain(Assets.LetterIcon);
        textures.ShouldNotContain(Assets.WalkCursor);
        textures.ShouldNotContain(Assets.MenuIcon);
        cues.ShouldContain(AudioCues.MusicHall);
        cues.ShouldContain(AudioCues.Toilet);
        cues.ShouldContain(AudioCues.MusicVillage);
        cues.ShouldNotContain(AudioCues.MusicStreet);
        cues.ShouldNotContain(AudioCues.Door);
        cues.ShouldNotContain(AudioCues.Item);
        cues.ShouldNotContain(AudioCues.Glass);
        cues.ShouldNotContain(AudioCues.MusicFailure);
        cues.ShouldNotContain(AudioCues.Step);
    }

    [Fact]
    public void GetReleasableAssets_ActiveAct1_ReleasesLaterChapterAssets()
    {
        var index = VovachkaWorld.CreateAssetIndex();

        var textures = index.GetReleasableTextures(Chapters.Act1);
        var cues = index.GetReleasableAudioCues(Chapters.Act1);

        textures.ShouldContain(Assets.StreetBackground);
        textures.ShouldContain(Assets.VillageBackground);
        textures.ShouldContain(Assets.BusStopBus);
        textures.ShouldNotContain(Assets.HallwayBackground);
        textures.ShouldNotContain(Assets.HeroIdleFrame);
        cues.ShouldContain(AudioCues.MusicStreet);
        cues.ShouldContain(AudioCues.MusicVillage);
        cues.ShouldNotContain(AudioCues.MusicHall);
        cues.ShouldNotContain(AudioCues.Glass);
        cues.ShouldNotContain(AudioCues.BusEngine);
    }

    [Fact]
    public void GetReleasableAssets_Act2ToAct3_ReleasesAct2OnlyAssetsAndRetainsSharedBusAssets()
    {
        var index = VovachkaWorld.CreateAssetIndex();

        var textures = index.GetReleasableTextures(Chapters.Act3);
        var cues = index.GetReleasableAudioCues(Chapters.Act3);

        textures.ShouldContain(Assets.StreetBackground);
        textures.ShouldContain(Assets.ShopExteriorBackground);
        textures.ShouldContain(Assets.PharmacyExteriorBackground);
        textures.ShouldContain(Assets.ShopInteriorBackground);
        textures.ShouldContain(Assets.PharmacyInteriorBackground);
        textures.ShouldContain(Assets.BusStopBackground);
        textures.ShouldContain(Assets.StreetWindowLeftBrokenOverlay);
        textures.ShouldContain(Assets.PolicemanFrame1);
        textures.ShouldNotContain(Assets.BusStopBus);
        textures.ShouldNotContain(Assets.VillageBackground);
        textures.ShouldNotContain(Assets.BekishYardBackground);
        textures.ShouldNotContain(Assets.GrandfatherYardBackground);
        textures.ShouldNotContain(Assets.DogIdleFrame);
        textures.ShouldNotContain(Assets.HeroIdleFrame);
        cues.ShouldContain(AudioCues.MusicStreet);
        cues.ShouldContain(AudioCues.Alarm);
        cues.ShouldContain(AudioCues.Policeman);
        cues.ShouldContain(AudioCues.PolicemanStep);
        cues.ShouldNotContain(AudioCues.Glass);
        index.IsGlobalAudioCue(AudioCues.Glass).ShouldBeTrue();
        cues.ShouldNotContain(AudioCues.MusicVillage);
        cues.ShouldNotContain(AudioCues.Dog);
        cues.ShouldNotContain(AudioCues.DogHit);
        cues.ShouldNotContain(AudioCues.BusEngine);
        cues.ShouldNotContain(AudioCues.BusStop);
        cues.ShouldNotContain(AudioCues.MusicFailure);
        cues.ShouldNotContain(AudioCues.Step);
    }

    [Fact]
    public void CreateAssetIndex_CrossActSharedAssets_AreRecordedForBothChapters()
    {
        var index = VovachkaWorld.CreateAssetIndex();

        index.GetTextureChapters(Assets.BusStopBus)
            .ShouldBe([Chapters.Act2, Chapters.Act3]);
        index.GetAudioChapters(AudioCues.BusEngine)
            .ShouldBe([Chapters.Act2, Chapters.Act3]);
        index.GetAudioChapters(AudioCues.BusStop)
            .ShouldBe([Chapters.Act2, Chapters.Act3]);
        index.IsGlobalTexture(Assets.BusStopBus).ShouldBeFalse();
        index.IsGlobalAudioCue(AudioCues.BusEngine).ShouldBeTrue();
    }

    [Fact]
    public void GetChapterScopedAssets_ReleaseAll_ExcludesGlobalHeroItemVerbCursorUiAndSharedCues()
    {
        var index = VovachkaWorld.CreateAssetIndex();

        var textures = index.GetChapterScopedTextures();
        var cues = index.GetChapterScopedAudioCues();

        textures.ShouldContain(Assets.HallwayBackground);
        textures.ShouldContain(Assets.StreetBackground);
        textures.ShouldContain(Assets.VillageBackground);
        textures.ShouldContain(Assets.BusStopBus);
        textures.ShouldNotContain(Assets.HeroIdleFrame);
        textures.ShouldNotContain(Assets.LetterIcon);
        textures.ShouldNotContain(Assets.WalkCursor);
        textures.ShouldNotContain(Assets.PipeCursor);
        textures.ShouldNotContain(Assets.MenuIcon);
        textures.ShouldNotContain(Assets.SaveIcon);
        index.GlobalTextureKeys.ShouldContain(Assets.MenuIcon);
        index.GlobalTextureKeys.ShouldContain(Assets.SaveIcon);
        index.GlobalAudioCues.ShouldContain(AudioCues.Step);
        cues.ShouldContain(AudioCues.MusicHall);
        cues.ShouldContain(AudioCues.MusicStreet);
        cues.ShouldContain(AudioCues.MusicVillage);
        cues.ShouldContain(AudioCues.Alarm);
        cues.ShouldNotContain(AudioCues.Step);
        cues.ShouldNotContain(AudioCues.Door);
        cues.ShouldNotContain(AudioCues.Item);
        cues.ShouldNotContain(AudioCues.MusicFailure);
        cues.ShouldNotContain(AudioCues.BusEngine);
    }

    [Fact]
    public void Chapters_ReturnsStoryOrder()
    {
        var index = VovachkaWorld.CreateAssetIndex();

        index.Chapters.ShouldBe([Chapters.Act1, Chapters.Act2, Chapters.Act3]);
    }

    [Fact]
    public void GetReleasableTextures_UnknownChapter_ReturnsEmpty()
    {
        var index = VovachkaWorld.CreateAssetIndex();

        var textures = index.GetReleasableTextures(new ChapterId("unknown.chapter"));

        textures.ShouldBeEmpty();
    }

    [Fact]
    public void GetReleasableAudioCues_UnknownChapter_ReturnsEmpty()
    {
        var index = VovachkaWorld.CreateAssetIndex();

        var cues = index.GetReleasableAudioCues(new ChapterId("unknown.chapter"));

        cues.ShouldBeEmpty();
    }
}
