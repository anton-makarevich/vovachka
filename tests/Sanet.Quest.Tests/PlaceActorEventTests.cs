using Sanet.Quest.Core;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Tests;

public class PlaceActorEventTests
{
    [Fact]
    public void Constructor_WithoutFacing_SetsFacingToNull()
    {
        var actor = new ActorId("actor.test.hero");
        var scene = new SceneId("scene.test.hall");
        var point = new ScenePoint(10, 20);

        var evt = new PlaceActorEvent(actor, scene, point);

        evt.Actor.ShouldBe(actor);
        evt.Scene.ShouldBe(scene);
        evt.Point.ShouldBe(point);
        evt.Facing.ShouldBeNull();
    }
}
