using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.State;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class CorePrimitivesTests
{
    [Fact]
    public void SceneId_WhenConstructedWithSameValue_AreEqual()
    {
        var first = new SceneId("scene.toy.hall");
        var second = new SceneId("scene.toy.hall");

        first.ShouldBe(second);
        first.GetHashCode().ShouldBe(second.GetHashCode());
        first.ToString().ShouldBe("scene.toy.hall");
    }

    [Fact]
    public void SceneId_WhenComparedWithDifferentIdType_AreNotEqual()
    {
        object sceneId = new SceneId("same");
        object itemId = new ItemId("same");

        sceneId.ShouldNotBe(itemId);
    }

    [Fact]
    public void TextKey_AndAudioCueId_PreserveTheirValues()
    {
        var textKey = new TextKey("text.toy.hello");
        var cue = new AudioCueId("audio.toy.chime");

        textKey.Value.ShouldBe("text.toy.hello");
        cue.Value.ShouldBe("audio.toy.chime");
        textKey.ShouldNotBe(new TextKey("text.toy.other"));
    }

    [Fact]
    public void IdValueTypes_ToString_ReturnWrappedValue()
    {
        new AnimationCueId("anim.wave").ToString().ShouldBe("anim.wave");
        new AudioCueId("audio.chime").ToString().ShouldBe("audio.chime");
        new FlagId("flag.secret").ToString().ShouldBe("flag.secret");
        new SceneRegionId("region.floor").ToString().ShouldBe("region.floor");
        new TextKey("text.hello").ToString().ShouldBe("text.hello");
        new VariableId("var.money").ToString().ShouldBe("var.money");
        new VerbId("verb.look").ToString().ShouldBe("verb.look");
    }

    [Fact]
    public void ScenePoint_DistanceTo_ComputesEuclideanDistance()
    {
        var start = new ScenePoint(0, 0);
        var end = new ScenePoint(3, 4);

        start.DistanceTo(end).ShouldBe(5, 0.0001);
        ScenePoint.Zero.ShouldBe(new ScenePoint(0, 0));
    }

    [Fact]
    public void SceneExtent_Contains_ReturnsTrueOnlyWithinBounds()
    {
        var extent = new SceneExtent(800, 600);

        extent.Contains(new ScenePoint(400, 300)).ShouldBeTrue();
        extent.Contains(new ScenePoint(0, 0)).ShouldBeTrue();
        extent.Contains(new ScenePoint(800, 600)).ShouldBeTrue();
        extent.Contains(new ScenePoint(-1, 10)).ShouldBeFalse();
        extent.Contains(new ScenePoint(10, 601)).ShouldBeFalse();
    }

    [Fact]
    public void ScenePolygon_Contains_DetectsInsideOutsideAndBoundaryPoints()
    {
        var polygon = new ScenePolygon(
        [
            new ScenePoint(0, 0),
            new ScenePoint(100, 0),
            new ScenePoint(100, 100),
            new ScenePoint(0, 100)
        ]);

        polygon.Contains(new ScenePoint(50, 50)).ShouldBeTrue();
        polygon.Contains(new ScenePoint(0, 50)).ShouldBeTrue();
        polygon.Contains(new ScenePoint(150, 50)).ShouldBeFalse();
        polygon.Contains(new ScenePoint(-10, -10)).ShouldBeFalse();
    }

    [Fact]
    public void ScenePolygon_Contains_WhenPolygonHasFewerThanThreePoints_ReturnsFalse()
    {
        var polygon = new ScenePolygon([new ScenePoint(0, 0), new ScenePoint(10, 0)]);

        polygon.Contains(new ScenePoint(0, 0)).ShouldBeFalse();
    }

    [Fact]
    public void Facing_Values_ExposeFourDiscreteDirections()
    {
        Enum.GetValues<Facing>().ShouldBe([Facing.Left, Facing.Right, Facing.Up, Facing.Down]);
    }

    [Fact]
    public void SceneGraph_BuildWithoutWorld_EvaluatesConditionsWhenStateIsSupplied()
    {
        var world = ToyWorld.Create();
        var graph = SceneGraph.Build(world.Scenes);
        var state = new QuestState
        {
            WorldId = ToyWorld.WorldId,
            WorldVersion = ToyWorld.FormatVersion,
            Chapter = ToyWorld.ChapterOne,
            CurrentScene = ToyWorld.Hall,
            CurrentSpawn = ToyWorld.HallStart,
            Hero = ToyWorld.Hero
        };

        var locked = graph.ReachableFrom(ToyWorld.Hall, state);
        state.Flags.Add(ToyWorld.CellarUnlocked);
        var unlocked = graph.ReachableFrom(ToyWorld.Hall, state);

        locked.ShouldNotContain(ToyWorld.Cellar);
        unlocked.ShouldContain(ToyWorld.Cellar);
    }
}
