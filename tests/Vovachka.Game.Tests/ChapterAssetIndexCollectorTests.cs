using System.Reflection;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Vovachka.Game.Tests;

public class ChapterAssetIndexCollectorTests
{
    private static readonly Assembly GameAssembly = typeof(ChapterAssetIndex).Assembly;
    private static readonly Type CollectorType = GameAssembly.GetType(
        "Sanet.Vovachka.Game.ChapterAssetIndexCollector",
        throwOnError: true)!;
    private static readonly MethodInfo AddAudioMethod = CollectorType.GetMethod(
        "AddAudio",
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;
    private static readonly MethodInfo BuildMethod = CollectorType.GetMethod(
        "Build",
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;

    private readonly ChapterId _chapter = new("test.chapter");
    private readonly object _sut;

    public ChapterAssetIndexCollectorTests()
    {
        var definition = new QuestDefinition
        {
            WorldId = "test-world",
            FormatVersion = 1,
            Chapters = [new ChapterDefinition(_chapter, new SceneId("scene.test"))]
        };
        _sut = Activator.CreateInstance(
            CollectorType,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            null,
            [definition],
            null)!;
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddAudio_BlankOrWhitespaceCue_IsIgnored(string? cueValue)
    {
        // Arrange
        var blankCue = new AudioCueId(cueValue!);
        var chapterCue = new AudioCueId("sfx.test.chapter");
        var globalCue = new AudioCueId("sfx.test.global");

        // Act
        AddAudioMethod.Invoke(_sut, [blankCue, _chapter]);
        AddAudioMethod.Invoke(_sut, [blankCue, null]);
        AddAudioMethod.Invoke(_sut, [chapterCue, _chapter]);
        AddAudioMethod.Invoke(_sut, [globalCue, null]);
        var index = (ChapterAssetIndex)BuildMethod.Invoke(_sut, null)!;

        // Assert
        index.ChapterScopedAudioCues.ShouldBe([chapterCue]);
        index.GlobalAudioCues.ShouldBe([globalCue]);
    }
}
