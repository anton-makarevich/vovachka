using Sanet.Quest.Core;
using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class SaveSlotViewModelTests
{
    [Fact]
    public void Constructor_ProjectsMetadataAndLocalizedDisplayFields()
    {
        var chapter = new ChapterId("chapter.test");
        var scene = new SceneId("scene.test");
        var ending = new EndingId("ending.test");
        var info = new SaveSlotInfo(
            "slot-1",
            new TextKey("text.test.title"),
            new TextKey("text.test.chapter"),
            new TextKey("text.test.scene"),
            TestGameFactory.FixedNow,
            chapter,
            scene,
            ending,
            TestGameFactory.FixedNow.AddMinutes(1),
            "save-id-1",
            true);

        var sut = new SaveSlotViewModel(info, TestGameFactory.CreateLocalization());

        sut.SlotId.ShouldBe("slot-1");
        sut.Title.ShouldBe("loc:text.test.title");
        sut.ChapterName.ShouldBe("loc:text.test.chapter");
        sut.SceneName.ShouldBe("loc:text.test.scene");
        sut.SavedAtUtc.ShouldBe(TestGameFactory.FixedNow);
        sut.WrittenAtUtc.ShouldBe(TestGameFactory.FixedNow.AddMinutes(1));
        sut.SavedAtDisplay.ShouldBe("2026-02-03 04:05");
        sut.WrittenAtDisplay.ShouldBe("2026-02-03 04:06");
        sut.SaveId.ShouldBe("save-id-1");
        sut.IsCompatible.ShouldBeTrue();
        sut.Chapter.ShouldBe(chapter);
        sut.Scene.ShouldBe(scene);
        sut.Ending.ShouldBe(ending);
    }
}
