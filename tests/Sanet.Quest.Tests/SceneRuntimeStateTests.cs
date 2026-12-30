using Sanet.Quest.Core;
using Sanet.Quest.State;

namespace Sanet.Quest.Tests;

public class SceneRuntimeStateTests
{
    [Fact]
    public void Clone_WithHotspotsAndProperties_CreatesIndependentCopy()
    {
        var hotspotId = new HotspotId("hotspot.test.door");
        var original = new SceneRuntimeState { VisitCount = 3 };
        original.Hotspots[hotspotId] = new HotspotRuntimeState { VisibleOverride = true };
        original.Properties["mood"] = "calm";

        var clone = original.Clone();

        clone.ShouldNotBeSameAs(original);
        clone.VisitCount.ShouldBe(3);
        clone.Hotspots[hotspotId].ShouldNotBeSameAs(original.Hotspots[hotspotId]);
        clone.Hotspots[hotspotId].VisibleOverride.ShouldBe(true);
        clone.Properties["mood"].ShouldBe("calm");

        clone.Hotspots[hotspotId].VisibleOverride = false;
        clone.Properties["mood"] = "tense";
        clone.Properties["extra"] = "new";

        original.Hotspots[hotspotId].VisibleOverride.ShouldBe(true);
        original.Properties["mood"].ShouldBe("calm");
        original.Properties.ContainsKey("extra").ShouldBeFalse();
    }

    [Fact]
    public void Clone_WithSpritePositions_CreatesIndependentCopy()
    {
        var original = new SceneRuntimeState();
        original.SpritePositions["scene.test.sprite"] = new ScenePoint(10, 20);

        var clone = original.Clone();

        clone.SpritePositions["scene.test.sprite"].ShouldBe(new ScenePoint(10, 20));
        clone.SpritePositions["scene.test.sprite"] = new ScenePoint(99, 88);
        original.SpritePositions["scene.test.sprite"].ShouldBe(new ScenePoint(10, 20));
    }
}
