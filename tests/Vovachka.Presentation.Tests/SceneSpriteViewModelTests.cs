using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class SceneSpriteViewModelTests
{
    [Fact]
    public void Constructor_ProjectsDefinitionAndAnimationState()
    {
        string?[] frames = [null, "sprite.test.frame.1"];
        var duration = TimeSpan.FromMilliseconds(250);
        var definition = new SceneSpriteDefinition(
            "sprite.test.animated",
            new ScenePoint(10, 20),
            30,
            40,
            AboveActors: true,
            FrameKeys: frames,
            FrameDuration: duration);

        var sut = new SceneSpriteViewModel(definition);

        sut.AssetKey.ShouldBe("sprite.test.animated");
        sut.Position.ShouldBe(new SceneCoordinate(10, 20));
        sut.Width.ShouldBe(30);
        sut.Height.ShouldBe(40);
        sut.AboveActors.ShouldBeTrue();
        sut.FrameKeys.ShouldBeSameAs(frames);
        sut.FrameDuration.ShouldBe(duration);
    }

    [Fact]
    public void Constructor_WithPositionOverride_ProjectsOverridePosition()
    {
        var definition = new SceneSpriteDefinition("sprite.test", new ScenePoint(10, 20), 30, 40);

        var sut = new SceneSpriteViewModel(definition, new ScenePoint(50, 60));

        sut.Position.ShouldBe(new SceneCoordinate(50, 60));
    }

    [Fact]
    public void Constructor_WithNullDefinition_ThrowsArgumentNullException()
    {
        Should.Throw<ArgumentNullException>(() => new SceneSpriteViewModel(null!));
    }
}
