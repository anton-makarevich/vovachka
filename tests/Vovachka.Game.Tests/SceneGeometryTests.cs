using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Tests;

public class SceneGeometryTests
{
    [Fact]
    public void World_Act1AndStreetScenes_UseOriginal550x400Geometry()
    {
        var world = VovachkaWorld.Create();
        var expectedPoints = new ScenePoint[]
        {
            new(0, 0),
            new(550, 0),
            new(550, 400),
            new(0, 400)
        };

        foreach (var scene in world.Scenes)
        {
            scene.Extent.ShouldBe(new SceneExtent(550, 400), $"Scene '{scene.Id}' should use the 550x400 background extent.");
            var walkArea = scene.WalkAreas.ShouldHaveSingleItem().Area;
            walkArea.Points.ShouldBe(expectedPoints);
            foreach (var spawn in scene.SpawnPoints)
            {
                scene.Extent.Contains(spawn.Position).ShouldBeTrue($"Spawn '{spawn.Id}' is outside scene '{scene.Id}'.");
            }

            foreach (var hotspot in scene.Hotspots)
            {
                hotspot.Shape.Points.All(point => scene.Extent.Contains(point)).ShouldBeTrue(
                    $"Hotspot '{hotspot.Id}' shape is outside scene '{scene.Id}'.");
                hotspot.ApproachPoint.ShouldNotBeNull();
                scene.Extent.Contains(hotspot.ApproachPoint!.Value).ShouldBeTrue(
                    $"Hotspot '{hotspot.Id}' approach point is outside scene '{scene.Id}'.");
            }
        }
    }

    [Fact]
    public void World_LegacyHotspots_MapLegacyControlsOntoBackgroundPixels()
    {
        var world = VovachkaWorld.Create();

        AssertRect(world, Hotspots.HallWardrobe, 256, 104, 153, 153);
        var hallWardrobeDoor = world.FindHotspot(Hotspots.HallWardrobeDoor).ShouldNotBeNull();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(200, 150)).ShouldBeTrue();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(450, 150)).ShouldBeTrue();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(300, 150)).ShouldBeFalse();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(300, 104.5)).ShouldBeTrue();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(300, 105.5)).ShouldBeFalse();
        AssertRect(world, Hotspots.HallWardrobeInterior, 328, 224, 32, 32);
        AssertRect(world, Hotspots.HallLetter, 336, 288, 32, 32);
        AssertRect(world, Hotspots.HallExitBedroom, 0, 104, 49, 265);
        AssertRect(world, Hotspots.HallExitLiving, 0, 384, 145, 16);
        AssertRect(world, Hotspots.HallExitCorridor, 88, 104, 169, 153);
        AssertRect(world, Hotspots.HallExitStreet, 496, 80, 49, 193);

        AssertRect(world, Hotspots.BedroomHammer, 160, 248, 32, 32);
        AssertRect(world, Hotspots.BedroomLamp, 32, 96, 49, 65);
        AssertRect(world, Hotspots.BedroomExitHall, 504, 104, 46, 217);

        AssertRect(world, Hotspots.LivingCabinet, 480, 24, 49, 225);
        AssertRect(world, Hotspots.LivingCabinetClose, 373, 38, 113, 193);
        AssertRect(world, Hotspots.LivingKey, 485, 222, 32, 32);
        AssertRect(world, Hotspots.LivingWallet, 200, 296, 32, 32);
        AssertRect(world, Hotspots.LivingExitHall, 384, 48, 89, 201);

        AssertRect(world, Hotspots.CorridorToilet, 80, 80, 105, 201);
        AssertRect(world, Hotspots.CorridorBath, 288, 80, 105, 201);
        AssertRect(world, Hotspots.CorridorKitchen, 0, 72, 57, 225);
        AssertRect(world, Hotspots.CorridorExitHall, 352, 384, 185, 16);
    }

    [Fact]
    public void World_LegacyHotspots_DeriveApproachPointsFromWalkTargets()
    {
        var world = VovachkaWorld.Create();

        AssertApproach(world, Hotspots.HallWardrobe, 300, 256);
        AssertApproach(world, Hotspots.HallWardrobeDoor, 300, 256);
        AssertApproach(world, Hotspots.HallWardrobeInterior, 300, 256);
        AssertApproach(world, Hotspots.HallLetter, 327, 313);
        AssertApproach(world, Hotspots.HallExitBedroom, 63, 367);
        AssertApproach(world, Hotspots.HallExitLiving, 87, 384);
        AssertApproach(world, Hotspots.HallExitCorridor, 167, 256);
        AssertApproach(world, Hotspots.HallExitStreet, 489, 333);

        AssertApproach(world, Hotspots.BedroomHammer, 193, 288);
        AssertApproach(world, Hotspots.BedroomLamp, 73, 288);
        AssertApproach(world, Hotspots.BedroomExitHall, 502, 367);

        AssertApproach(world, Hotspots.LivingCabinet, 428, 249);
        AssertApproach(world, Hotspots.LivingCabinetClose, 428, 249);
        AssertApproach(world, Hotspots.LivingKey, 475, 249);
        AssertApproach(world, Hotspots.LivingWallet, 228, 300);
        AssertApproach(world, Hotspots.LivingExitHall, 428, 247);

        AssertApproach(world, Hotspots.CorridorToilet, 176, 288);
        AssertApproach(world, Hotspots.CorridorBath, 340, 300);
        AssertApproach(world, Hotspots.CorridorKitchen, 29, 300);
        AssertApproach(world, Hotspots.CorridorExitHall, 447, 383);
    }

    [Fact]
    public void World_Spawns_MapLegacyHeroAnchorsAndDoorPositions()
    {
        var world = VovachkaWorld.Create();

        AssertSpawn(world, Scenes.HomeHall, Spawns.HomeHallStart, 294, 323);
        AssertSpawn(world, Scenes.HomeHall, Spawns.HomeHallFromBedroom, 63, 367);
        AssertSpawn(world, Scenes.HomeHall, Spawns.HomeHallFromLiving, 87, 384);
        AssertSpawn(world, Scenes.HomeHall, Spawns.HomeHallFromCorridor, 167, 256);
        AssertSpawn(world, Scenes.HomeBedroom, Spawns.HomeBedroomFromHall, 502, 363);
        AssertSpawn(world, Scenes.HomeLiving, Spawns.HomeLivingFromHall, 429, 248);
        AssertSpawn(world, Scenes.HomeCorridor, Spawns.HomeCorridorFromHall, 438, 379);
        AssertSpawn(world, Scenes.Street, Spawns.StreetFromHall, 398, 267);
    }

    private static void AssertRect(QuestDefinition world, HotspotId id, double x, double y, double width, double height)
    {
        var hotspot = world.FindHotspot(id).ShouldNotBeNull();
        hotspot.Shape.Points.ShouldBe(
        [
            new ScenePoint(x, y),
            new ScenePoint(x + width, y),
            new ScenePoint(x + width, y + height),
            new ScenePoint(x, y + height)
        ]);
    }

    private static void AssertApproach(QuestDefinition world, HotspotId id, double x, double y)
    {
        var hotspot = world.FindHotspot(id).ShouldNotBeNull();
        hotspot.ApproachPoint.ShouldBe(new ScenePoint(x, y));
    }

    private static void AssertSpawn(QuestDefinition world, SceneId scene, SpawnId id, double x, double y)
    {
        var spawn = world.FindSpawn(scene, id).ShouldNotBeNull();
        spawn.Position.ShouldBe(new ScenePoint(x, y));
    }
}
