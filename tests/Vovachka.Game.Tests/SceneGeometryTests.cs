using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Tests;

public class SceneGeometryTests
{
    [Fact]
    public void World_Act1AndStreetScenes_UseLogical1100x800Geometry()
    {
        var world = VovachkaWorld.Create();
        var expectedPoints = new ScenePoint[]
        {
            new(0, 0),
            new(1100, 0),
            new(1100, 800),
            new(0, 800)
        };

        foreach (var scene in world.Scenes)
        {
            scene.Extent.ShouldBe(new SceneExtent(1100, 800), $"Scene '{scene.Id}' should use the 1100x800 logical extent.");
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
                hotspot.InteractionRange.ShouldBe(40);
            }
        }
    }

    [Fact]
    public void World_LegacyHotspots_MapLegacyControlsOntoLogicalPixels()
    {
        var world = VovachkaWorld.Create();

        AssertRect(world, Hotspots.HallWardrobe, 512, 208, 306, 306);
        var hallWardrobeDoor = world.FindHotspot(Hotspots.HallWardrobeDoor).ShouldNotBeNull();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(400, 300)).ShouldBeTrue();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(900, 300)).ShouldBeTrue();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(600, 300)).ShouldBeFalse();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(600, 209)).ShouldBeTrue();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(600, 211)).ShouldBeFalse();
        AssertRect(world, Hotspots.HallWardrobeInterior, 656, 448, 64, 64);
        AssertRect(world, Hotspots.HallLetter, 672, 576, 64, 64);
        AssertRect(world, Hotspots.HallExitBedroom, 0, 208, 98, 530);
        AssertRect(world, Hotspots.HallExitLiving, 0, 768, 290, 32);
        AssertRect(world, Hotspots.HallExitCorridor, 176, 208, 338, 306);
        AssertRect(world, Hotspots.HallExitStreet, 992, 160, 98, 386);

        AssertRect(world, Hotspots.BedroomHammer, 320, 496, 64, 64);
        AssertRect(world, Hotspots.BedroomLamp, 64, 192, 98, 130);
        AssertRect(world, Hotspots.BedroomExitHall, 1008, 208, 92, 434);

        AssertRect(world, Hotspots.LivingCabinet, 960, 48, 98, 450);
        AssertRect(world, Hotspots.LivingCabinetClose, 746, 76, 226, 386);
        AssertRect(world, Hotspots.LivingKey, 970, 444, 64, 64);
        AssertRect(world, Hotspots.LivingWallet, 400, 592, 64, 64);
        AssertRect(world, Hotspots.LivingExitHall, 768, 96, 178, 402);

        AssertRect(world, Hotspots.CorridorToilet, 160, 160, 210, 402);
        AssertRect(world, Hotspots.CorridorBath, 576, 160, 210, 402);
        AssertRect(world, Hotspots.CorridorKitchen, 0, 144, 114, 450);
        AssertRect(world, Hotspots.CorridorExitHall, 704, 768, 370, 32);
    }

    [Fact]
    public void World_LegacyHotspots_DeriveApproachPointsFromWalkTargets()
    {
        var world = VovachkaWorld.Create();

        AssertApproach(world, Hotspots.HallWardrobe, 600, 512);
        AssertApproach(world, Hotspots.HallWardrobeDoor, 600, 512);
        AssertApproach(world, Hotspots.HallWardrobeInterior, 600, 512);
        AssertApproach(world, Hotspots.HallLetter, 654, 626);
        AssertApproach(world, Hotspots.HallExitBedroom, 126, 734);
        AssertApproach(world, Hotspots.HallExitLiving, 174, 768);
        AssertApproach(world, Hotspots.HallExitCorridor, 334, 512);
        AssertApproach(world, Hotspots.HallExitStreet, 978, 666);

        AssertApproach(world, Hotspots.BedroomHammer, 386, 576);
        AssertApproach(world, Hotspots.BedroomLamp, 146, 576);
        AssertApproach(world, Hotspots.BedroomExitHall, 1004, 734);

        AssertApproach(world, Hotspots.LivingCabinet, 856, 498);
        AssertApproach(world, Hotspots.LivingCabinetClose, 856, 498);
        AssertApproach(world, Hotspots.LivingKey, 950, 498);
        AssertApproach(world, Hotspots.LivingWallet, 456, 600);
        AssertApproach(world, Hotspots.LivingExitHall, 856, 494);

        AssertApproach(world, Hotspots.CorridorToilet, 352, 576);
        AssertApproach(world, Hotspots.CorridorBath, 680, 600);
        AssertApproach(world, Hotspots.CorridorKitchen, 58, 600);
        AssertApproach(world, Hotspots.CorridorExitHall, 894, 766);
    }

    [Fact]
    public void World_Spawns_MapLegacyHeroAnchorsAndDoorPositions()
    {
        var world = VovachkaWorld.Create();

        AssertSpawn(world, Scenes.HomeHall, Spawns.HomeHallStart, 588, 646);
        AssertSpawn(world, Scenes.HomeHall, Spawns.HomeHallFromBedroom, 126, 734);
        AssertSpawn(world, Scenes.HomeHall, Spawns.HomeHallFromLiving, 174, 768);
        AssertSpawn(world, Scenes.HomeHall, Spawns.HomeHallFromCorridor, 334, 512);
        AssertSpawn(world, Scenes.HomeBedroom, Spawns.HomeBedroomFromHall, 1004, 726);
        AssertSpawn(world, Scenes.HomeLiving, Spawns.HomeLivingFromHall, 858, 496);
        AssertSpawn(world, Scenes.HomeCorridor, Spawns.HomeCorridorFromHall, 876, 758);
        AssertSpawn(world, Scenes.Street, Spawns.StreetFromHall, 796, 534);
    }

    [Fact]
    public void World_Act1Scenes_DeclareRecoveredOverlaysPickupsAndChapterAmbience()
    {
        var world = VovachkaWorld.Create();

        var hall = world.FindScene(Scenes.HomeHall).ShouldNotBeNull();
        AssertSprite(hall, Assets.HallWardrobeOpenOverlay, 384, 208, 594, 306);
        AssertSprite(hall, Assets.BagIcon, 656, 448, 64, 64);
        AssertSprite(hall, Assets.LetterIcon, 672, 576, 64, 64);
        hall.Sprites!.Single(sprite => sprite.AssetKey == Assets.LetterIcon)
            .LinkedHotspot.ShouldBe(Hotspots.HallLetter);

        var bedroom = world.FindScene(Scenes.HomeBedroom).ShouldNotBeNull();
        AssertSprite(bedroom, Assets.BedroomLampOverlay, 62, 188, 84, 98);
        AssertSprite(bedroom, Assets.HammerIcon, 320, 496, 64, 64);

        var living = world.FindScene(Scenes.HomeLiving).ShouldNotBeNull();
        AssertSprite(living, Assets.LivingCabinetOverlay, 746, 44, 316, 464);
        AssertSprite(living, Assets.WalletIcon, 400, 592, 64, 64);
        AssertSprite(living, Assets.KeyIcon, 970, 444, 64, 64);

        var corridor = world.FindScene(Scenes.HomeCorridor).ShouldNotBeNull();
        var street = world.FindScene(Scenes.Street).ShouldNotBeNull();
        foreach (var room in new[] { hall, bedroom, living, corridor, street })
        {
            room.AmbienceCue.ShouldBeNull();
        }

        world.FindChapter(Chapters.Act1).ShouldNotBeNull().AmbienceCue.ShouldBe(AudioCues.MusicHall);
        world.FindChapter(Chapters.Act2).ShouldNotBeNull().AmbienceCue.ShouldBe(AudioCues.MusicStreet);
        AudioCues.Step.Value.ShouldBe("sfx.krok");
    }

    private static void AssertSprite(
        SceneDefinition scene,
        string assetKey,
        double x,
        double y,
        double width,
        double height)
    {
        var sprite = scene.Sprites.ShouldNotBeNull().Single(candidate => candidate.AssetKey == assetKey);
        sprite.Position.ShouldBe(new ScenePoint(x, y));
        sprite.Width.ShouldBe(width);
        sprite.Height.ShouldBe(height);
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
