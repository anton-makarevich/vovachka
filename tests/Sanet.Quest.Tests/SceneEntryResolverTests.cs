using Sanet.Quest.Core;
using Sanet.Quest.Runtime;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class SceneEntryResolverTests
{
    [Fact]
    public void Resolve_WithExplicitEdge_UsesExplicitEdgeOverNearestBoundary()
    {
        var scene = ToyWorld.Create().FindScene(ToyWorld.Hall)!;
        var point = new ScenePoint(50, 50);

        var entry = SceneEntryResolver.Resolve(scene, point, SceneEdge.Bottom);

        entry.ShouldBe(new SceneEntry(SceneEdge.Bottom, point));
    }

    [Theory]
    [InlineData(50, 300, SceneEdge.Left)]
    [InlineData(750, 300, SceneEdge.Right)]
    [InlineData(400, 50, SceneEdge.Top)]
    [InlineData(400, 550, SceneEdge.Bottom)]
    public void Resolve_WithoutExplicitEdge_ClassifiesNearestBoundary(
        double x,
        double y,
        SceneEdge expected)
    {
        var scene = ToyWorld.Create().FindScene(ToyWorld.Hall)!;

        var entry = SceneEntryResolver.Resolve(scene, new ScenePoint(x, y));

        entry.Edge.ShouldBe(expected);
        entry.Point.ShouldBe(new ScenePoint(x, y));
    }

    [Theory]
    [InlineData(50, 50, SceneEdge.Left)]
    [InlineData(750, 50, SceneEdge.Right)]
    [InlineData(400, 300, SceneEdge.Top)]
    public void Resolve_WhenDistancesTie_UsesDocumentedEdgeOrder(
        double x,
        double y,
        SceneEdge expected)
    {
        var scene = ToyWorld.Create().FindScene(ToyWorld.Hall)!;

        var entry = SceneEntryResolver.Resolve(scene, new ScenePoint(x, y));

        entry.Edge.ShouldBe(expected);
    }

    [Fact]
    public void Resolve_WhenLeftAndRightTie_PrefersLeft()
    {
        var scene = ToyWorld.Create().FindScene(ToyWorld.Hall)! with
        {
            Extent = new SceneExtent(800, 1000)
        };

        var entry = SceneEntryResolver.Resolve(scene, new ScenePoint(400, 500));

        entry.Edge.ShouldBe(SceneEdge.Left);
    }

    [Fact]
    public void Resolve_ForSpawnDefinition_UsesSpawnEntryEdge()
    {
        var scene = ToyWorld.Create().FindScene(ToyWorld.Hall)!;
        var spawn = scene.SpawnPoints[0] with { EntryEdge = SceneEdge.Right };

        var entry = SceneEntryResolver.Resolve(scene, spawn);

        entry.ShouldBe(new SceneEntry(SceneEdge.Right, spawn.Position));
    }
}
