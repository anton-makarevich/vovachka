using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Quest.Tests;

public class SceneSpriteDefinitionTests
{
    [Fact]
    public void Constructor_WithRequiredArguments_DefaultsOptionalVisualAndAnimationState()
    {
        var sut = new SceneSpriteDefinition("sprite.test.static", new ScenePoint(10, 20), 30, 40);

        sut.AssetKey.ShouldBe("sprite.test.static");
        sut.Position.ShouldBe(new ScenePoint(10, 20));
        sut.Width.ShouldBe(30);
        sut.Height.ShouldBe(40);
        sut.VisibleWhen.ShouldBeNull();
        sut.LinkedHotspot.ShouldBeNull();
        sut.AboveActors.ShouldBeFalse();
        sut.FrameKeys.ShouldBeNull();
        sut.FrameDuration.ShouldBeNull();
    }

    [Fact]
    public void Constructor_WithExplicitValues_PreservesLayerAndAnimationMetadata()
    {
        string?[] frames = [null, "sprite.test.frame"];
        var duration = TimeSpan.FromMilliseconds(200);
        var sut = new SceneSpriteDefinition(
            "sprite.test.animated",
            new ScenePoint(5, 6),
            70,
            80,
            LinkedHotspot: new HotspotId("hotspot.test"),
            AboveActors: true,
            FrameKeys: frames,
            FrameDuration: duration);

        sut.AboveActors.ShouldBeTrue();
        sut.LinkedHotspot.ShouldBe(new HotspotId("hotspot.test"));
        sut.FrameKeys.ShouldBeSameAs(frames);
        sut.FrameDuration.ShouldBe(duration);
    }
}
