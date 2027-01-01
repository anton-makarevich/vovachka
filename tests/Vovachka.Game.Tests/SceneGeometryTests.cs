using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Tests;

public class SceneGeometryTests
{
    [Fact]
    public void World_Act1AndStreetScenes_UseLogical1100x800Geometry()
    {
        var world = VovachkaWorld.Create();

        foreach (var scene in world.Scenes)
        {
            scene.Extent.ShouldBe(new SceneExtent(1100, 800), $"Scene '{scene.Id}' should use the 1100x800 logical extent.");
            foreach (var spawn in scene.SpawnPoints)
            {
                IsWalkable(scene, spawn.Position).ShouldBeTrue(
                    $"Spawn '{spawn.Id}' is outside walkable geometry of scene '{scene.Id}'.");
            }

            foreach (var hotspot in scene.Hotspots)
            {
                hotspot.Shape.Points.All(point => scene.Extent.Contains(point)).ShouldBeTrue(
                    $"Hotspot '{hotspot.Id}' shape is outside scene '{scene.Id}'.");
                hotspot.ApproachPoint.ShouldNotBeNull();
                IsWalkable(scene, hotspot.ApproachPoint!.Value).ShouldBeTrue(
                    $"Hotspot '{hotspot.Id}' approach point is outside walkable geometry of scene '{scene.Id}'.");
                hotspot.InteractionRange.ShouldBe(40);
            }
        }
    }

    [Fact]
    public void World_WalkAreas_ArePreciseFloorPolygonsAndExcludeWallsAndFurniture()
    {
        var world = VovachkaWorld.Create();

        AssertWalkable(world, Scenes.HomeHall, true,
            new ScenePoint(588, 646),
            new ScenePoint(200, 700),
            new ScenePoint(900, 700),
            new ScenePoint(334, 512));
        AssertWalkable(world, Scenes.HomeHall, false,
            new ScenePoint(100, 100),
            new ScenePoint(600, 200),
            new ScenePoint(600, 400),
            new ScenePoint(40, 620));

        AssertWalkable(world, Scenes.HomeBedroom, true,
            new ScenePoint(550, 650),
            new ScenePoint(200, 650),
            new ScenePoint(900, 650),
            new ScenePoint(1004, 726));
        AssertWalkable(world, Scenes.HomeBedroom, false,
            new ScenePoint(100, 100),
            new ScenePoint(200, 400),
            new ScenePoint(700, 300),
            new ScenePoint(30, 560));

        AssertWalkable(world, Scenes.HomeLiving, true,
            new ScenePoint(550, 560),
            new ScenePoint(200, 560),
            new ScenePoint(900, 560),
            new ScenePoint(456, 600));
        AssertWalkable(world, Scenes.HomeLiving, false,
            new ScenePoint(100, 100),
            new ScenePoint(500, 350),
            new ScenePoint(500, 700),
            new ScenePoint(100, 760));

        AssertWalkable(world, Scenes.HomeCorridor, true,
            new ScenePoint(500, 650),
            new ScenePoint(200, 650),
            new ScenePoint(900, 650),
            new ScenePoint(267, 507),
            new ScenePoint(267, 627));
        AssertWalkable(world, Scenes.HomeCorridor, false,
            new ScenePoint(500, 300),
            new ScenePoint(267, 300),
            new ScenePoint(900, 300),
            new ScenePoint(110, 500));

        AssertWalkable(world, Scenes.Street, true,
            new ScenePoint(200, 650),
            new ScenePoint(796, 534),
            new ScenePoint(1000, 700));
        AssertWalkable(world, Scenes.Street, false,
            new ScenePoint(200, 300),
            new ScenePoint(796, 400),
            new ScenePoint(100, 500));
    }

    [Fact]
    public void World_LegacyHotspots_MapLegacyControlsOntoLogicalPixels()
    {
        var world = VovachkaWorld.Create();

        AssertRect(world, Hotspots.HallWardrobe, 512, 208, 306, 306);
        AssertRect(world, Hotspots.HallWardrobePanel, 816, 208, 162, 306);
        var hallWardrobeDoor = world.FindHotspot(Hotspots.HallWardrobeDoor).ShouldNotBeNull();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(400, 300)).ShouldBeTrue();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(900, 300)).ShouldBeTrue();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(600, 300)).ShouldBeFalse();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(600, 209)).ShouldBeTrue();
        hallWardrobeDoor.Shape.Contains(new ScenePoint(600, 211)).ShouldBeFalse();
        AssertRect(world, Hotspots.HallWardrobeInterior, 656, 448, 64, 64);
        AssertRect(world, Hotspots.HallWardrobeHanger, 688, 256, 82, 50);
        AssertRect(world, Hotspots.HallWardrobeMirror, 560, 368, 86, 166);
        AssertRect(world, Hotspots.HallShelf, 160, 48, 818, 162);
        AssertRect(world, Hotspots.HallFloor, 128, 512, 866, 258);
        AssertRect(world, Hotspots.HallLetter, 672, 576, 64, 64);
        AssertRect(world, Hotspots.HallExitBedroom, 0, 208, 98, 530);
        AssertRect(world, Hotspots.HallExitLiving, 0, 768, 290, 32);
        AssertRect(world, Hotspots.HallExitCorridor, 176, 208, 338, 306);
        AssertRect(world, Hotspots.HallExitStreet, 992, 160, 98, 386);

        AssertRect(world, Hotspots.BedroomPencil, 96, 496, 64, 64);
        AssertRect(world, Hotspots.BedroomHammer, 320, 496, 64, 64);
        AssertRect(world, Hotspots.BedroomLamp, 64, 192, 66, 98);
        AssertRect(world, Hotspots.BedroomLampSwitch, 128, 288, 34, 34);
        AssertRect(world, Hotspots.BedroomWardrobe, 496, 96, 466, 482);
        AssertRect(world, Hotspots.BedroomTable, 160, 336, 290, 178);
        AssertRect(world, Hotspots.BedroomBook, 288, 336, 98, 50);
        AssertRect(world, Hotspots.BedroomFloor, 32, 576, 978, 224);
        AssertRect(world, Hotspots.BedroomExitHall, 1008, 208, 92, 434);

        AssertRect(world, Hotspots.LivingDoor, 960, 48, 98, 450);
        AssertRect(world, Hotspots.LivingDoorClose, 746, 76, 226, 386);
        AssertRect(world, Hotspots.LivingDoorMirror, 815, 348, 86, 166);
        AssertRect(world, Hotspots.LivingKey, 970, 444, 64, 64);
        AssertRect(world, Hotspots.LivingWallet, 400, 592, 64, 64);
        AssertRect(world, Hotspots.LivingExitHall, 768, 96, 178, 402);
        AssertRect(world, Hotspots.LivingPortrait, 608, 144, 98, 130);
        AssertRect(world, Hotspots.LivingClock, 320, 64, 98, 98);
        AssertRect(world, Hotspots.LivingTv, 0, 240, 130, 130);
        AssertRect(world, Hotspots.LivingTable, 384, 624, 226, 98);
        AssertRect(world, Hotspots.LivingTableBook, 368, 304, 258, 178);
        AssertRect(world, Hotspots.LivingFloor, 16, 496, 1074, 114);
        AssertRect(world, Hotspots.LivingForegroundLeft, 0, 608, 178, 192);
        AssertRect(world, Hotspots.LivingForegroundRight, 816, 608, 242, 192);

        AssertRect(world, Hotspots.CorridorToilet, 160, 160, 210, 402);
        AssertRect(world, Hotspots.CorridorToiletDoor, 112, 144, 66, 466);
        AssertRect(world, Hotspots.CorridorToiletSeat, 240, 400, 82, 34);
        AssertRect(world, Hotspots.CorridorBath, 576, 160, 210, 402);
        AssertRect(world, Hotspots.CorridorKitchen, 0, 144, 114, 450);
        AssertRect(world, Hotspots.CorridorExitHall, 704, 768, 370, 32);
        AssertRect(world, Hotspots.CorridorLightSwitch, 448, 256, 50, 82);
        AssertRect(world, Hotspots.CorridorFloor, 64, 576, 930, 194);
    }

    [Fact]
    public void World_LegacyHotspots_DeriveApproachPointsFromWalkTargets()
    {
        var world = VovachkaWorld.Create();

        AssertApproach(world, Hotspots.HallWardrobe, 600, 512);
        AssertApproach(world, Hotspots.HallWardrobePanel, 856, 540);
        AssertApproach(world, Hotspots.HallWardrobeDoor, 600, 512);
        AssertApproach(world, Hotspots.HallWardrobeInterior, 600, 512);
        AssertApproach(world, Hotspots.HallWardrobeHanger, 600, 512);
        AssertApproach(world, Hotspots.HallWardrobeMirror, 600, 512);
        AssertApproach(world, Hotspots.HallShelf, 600, 512);
        AssertApproach(world, Hotspots.HallFloor, 588, 646);
        AssertApproach(world, Hotspots.HallLetter, 654, 626);
        AssertApproach(world, Hotspots.HallExitBedroom, 126, 734);
        AssertApproach(world, Hotspots.HallExitLiving, 174, 768);
        AssertApproach(world, Hotspots.HallExitCorridor, 334, 512);
        AssertApproach(world, Hotspots.HallExitStreet, 978, 666);

        AssertApproach(world, Hotspots.BedroomPencil, 160, 576);
        AssertApproach(world, Hotspots.BedroomHammer, 386, 576);
        AssertApproach(world, Hotspots.BedroomLamp, 146, 576);
        AssertApproach(world, Hotspots.BedroomLampSwitch, 146, 576);
        AssertApproach(world, Hotspots.BedroomWardrobe, 600, 590);
        AssertApproach(world, Hotspots.BedroomTable, 386, 576);
        AssertApproach(world, Hotspots.BedroomBook, 430, 590);
        AssertApproach(world, Hotspots.BedroomFloor, 550, 650);
        AssertApproach(world, Hotspots.BedroomExitHall, 1004, 734);

        AssertApproach(world, Hotspots.LivingDoor, 856, 498);
        AssertApproach(world, Hotspots.LivingDoorClose, 856, 498);
        AssertApproach(world, Hotspots.LivingDoorMirror, 856, 498);
        AssertApproach(world, Hotspots.LivingKey, 950, 498);
        AssertApproach(world, Hotspots.LivingWallet, 456, 600);
        AssertApproach(world, Hotspots.LivingExitHall, 856, 494);
        AssertApproach(world, Hotspots.LivingPortrait, 656, 500);
        AssertApproach(world, Hotspots.LivingClock, 368, 520);
        AssertApproach(world, Hotspots.LivingTv, 80, 540);
        AssertApproach(world, Hotspots.LivingTable, 500, 600);
        AssertApproach(world, Hotspots.LivingTableBook, 500, 520);
        AssertApproach(world, Hotspots.LivingFloor, 550, 560);
        AssertApproach(world, Hotspots.LivingForegroundLeft, 80, 600);
        AssertApproach(world, Hotspots.LivingForegroundRight, 900, 600);

        AssertApproach(world, Hotspots.CorridorToilet, 352, 576);
        AssertApproach(world, Hotspots.CorridorToiletDoor, 352, 576);
        AssertApproach(world, Hotspots.CorridorToiletSeat, 267, 507);
        AssertApproach(world, Hotspots.CorridorBath, 680, 600);
        AssertApproach(world, Hotspots.CorridorKitchen, 110, 600);
        AssertApproach(world, Hotspots.CorridorExitHall, 894, 766);
        AssertApproach(world, Hotspots.CorridorLightSwitch, 473, 600);
        AssertApproach(world, Hotspots.CorridorFloor, 500, 650);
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
        var pencil = AssertSprite(bedroom, Assets.PencilIcon, 96, 496, 64, 64);
        pencil.LinkedHotspot.ShouldBe(Hotspots.BedroomPencil);
        AssertSprite(bedroom, Assets.HammerIcon, 320, 496, 64, 64);

        var living = world.FindScene(Scenes.HomeLiving).ShouldNotBeNull();
        AssertSprite(living, Assets.LivingDoorOverlay, 746, 44, 316, 464);
        AssertSprite(living, Assets.WalletIcon, 400, 592, 64, 64);
        AssertSprite(living, Assets.KeyIcon, 970, 444, 64, 64);

        var corridor = world.FindScene(Scenes.HomeCorridor).ShouldNotBeNull();
        world.FindHotspot(Hotspots.CorridorToiletSeat).ShouldNotBeNull()
            .CursorKey.ShouldBe(Assets.PipeCursor);
        var toiletOverlay = AssertSprite(corridor, Assets.CorridorToiletOpenOverlay, 115, 141, 254, 468);
        toiletOverlay.VisibleWhen.ShouldNotBeNull().OfType<FlagSet>().ShouldContain(condition => condition.Flag == Flags.CorridorToiletOpen);

        var street = world.FindScene(Scenes.Street).ShouldNotBeNull();
        foreach (var room in new[] { hall, bedroom, living, corridor, street })
        {
            room.AmbienceCue.ShouldBeNull();
        }

        world.FindChapter(Chapters.Act1).ShouldNotBeNull().AmbienceCue.ShouldBe(AudioCues.MusicHall);
        world.FindChapter(Chapters.Act2).ShouldNotBeNull().AmbienceCue.ShouldBe(AudioCues.MusicStreet);
        AudioCues.Step.Value.ShouldBe("sfx.krok");
    }

    [Fact]
    public void World_Act2InteriorScenes_DeclareLocalizedShelfLabels()
    {
        var world = VovachkaWorld.Create();

        var shop = world.FindScene(Scenes.ShopInterior).ShouldNotBeNull();
        shop.Labels.ShouldNotBeNull();
        shop.Labels!.Select(label => label.Text).ShouldBe(
        [
            Texts.ShopInteriorBreadLabel,
            Texts.ShopInteriorDrinksLabel,
            Texts.ShopInteriorSausageLabel
        ]);
        shop.Labels!.Select(label => label.Position).ShouldBe(
        [
            new ScenePoint(304, 80),
            new ScenePoint(656, 80),
            new ScenePoint(656, 496)
        ]);

        var pharmacy = world.FindScene(Scenes.PharmacyInterior).ShouldNotBeNull();
        pharmacy.Labels.ShouldNotBeNull();
        pharmacy.Labels!.Select(label => label.Text).ShouldBe(
        [
            Texts.PharmacyInteriorVitaminsLabel,
            Texts.PharmacyInteriorMedicineLabel
        ]);
        pharmacy.Labels!.Select(label => label.Position).ShouldBe(
        [
            new ScenePoint(288, 80),
            new ScenePoint(640, 80)
        ]);
    }

    [Fact]
    public void World_Act2RecoveredSpriteAndHotspotDimensions_MatchManifestGoldenRecord()
    {
        var world = VovachkaWorld.Create();

        var busStop = world.FindScene(Scenes.BusStop).ShouldNotBeNull();
        AssertSprite(busStop, Assets.BusStopBus, 66, 352, 990, 462);
        AssertFenceDrawing(busStop, Flags.BusStopFenceLeftDrawn, 123, 278, 140, 214);
        AssertFenceDrawing(busStop, Flags.BusStopFenceRightDrawn, 811, 278, 140, 214);

        var pharmacyInterior = world.FindScene(Scenes.PharmacyInterior).ShouldNotBeNull();
        var cabinet = pharmacyInterior.Sprites!.Single(sprite => sprite.AssetKey == Assets.PharmacyInteriorCabinetBrokenOverlay);
        AssertRect(world, Hotspots.PharmacyInteriorCabinet, 496, 208, 146, 214);
        cabinet.Width.ShouldBe(146);
        cabinet.Height.ShouldBe(214);
    }

    [Fact]
    public void World_Act3Scenes_MapLegacyControlsSpawnsWalkAreasAndSprites()
    {
        var world = VovachkaWorld.Create();

        AssertRect(world, Hotspots.VillageStick, 208, 528, 194, 22);
        AssertApproach(world, Hotspots.VillageStick, 200, 576);
        AssertRect(world, Hotspots.VillageExitBekish, 1056, 512, 44, 288);
        AssertRect(world, Hotspots.VillageExitGrandfather, 0, 512, 50, 288);
        AssertApproach(world, Hotspots.VillageExitBekish, 1067, 667);
        AssertApproach(world, Hotspots.VillageExitGrandfather, 31, 667);
        AssertRect(world, Hotspots.BekishHouse, 784, 80, 316, 210);
        AssertRect(world, Hotspots.BekishHouseDoor, 896, 288, 204, 50);
        AssertRect(world, Hotspots.GrandfatherHouse, 112, 0, 450, 322);
        AssertRect(world, Hotspots.GrandfatherHouseRight, 608, 0, 274, 322);
        AssertRect(world, Hotspots.GrandfatherYardExitVillage, 1040, 512, 60, 288);

        AssertSpawn(world, Scenes.Village, Spawns.VillageFromBus, 603, 725);
        AssertSpawn(world, Scenes.Village, Spawns.VillageFromBekishYard, 1067, 667);
        AssertSpawn(world, Scenes.Village, Spawns.VillageFromGrandfatherYard, 31, 667);
        AssertSpawn(world, Scenes.BekishYard, Spawns.BekishYardFromVillage, 43, 693);
        AssertSpawn(world, Scenes.GrandfatherYard, Spawns.GrandfatherYardFromVillage, 1067, 677);

        AssertWalkable(world, Scenes.Village, true,
            new ScenePoint(200, 576),
            new ScenePoint(603, 725),
            new ScenePoint(1067, 667),
            new ScenePoint(550, 690));
        AssertWalkable(world, Scenes.Village, false,
            new ScenePoint(200, 300),
            new ScenePoint(600, 400));
        AssertWalkable(world, Scenes.BekishYard, true,
            new ScenePoint(43, 693),
            new ScenePoint(961, 600));
        AssertWalkable(world, Scenes.BekishYard, false,
            new ScenePoint(500, 300),
            new ScenePoint(100, 400));
        AssertWalkable(world, Scenes.GrandfatherYard, true,
            new ScenePoint(60, 560),
            new ScenePoint(750, 650),
            new ScenePoint(1067, 677));
        AssertWalkable(world, Scenes.GrandfatherYard, false,
            new ScenePoint(100, 400),
            new ScenePoint(750, 480));

        var village = world.FindScene(Scenes.Village).ShouldNotBeNull();
        AssertSprite(village, Assets.VillageStick, 208, 528, 194, 22);
        AssertSprite(village, Assets.BusStopBus, 66, 352, 990, 462);
        var bekish = world.FindScene(Scenes.BekishYard).ShouldNotBeNull();
        var smoke = AssertSprite(bekish, Assets.BekishYardSmoke1, 525, 23, 88, 76);
        smoke.FrameKeys.ShouldBe(
        [
            null,
            Assets.BekishYardSmoke1,
            Assets.BekishYardSmoke2,
            Assets.BekishYardSmoke3
        ]);
        smoke.FrameDuration.ShouldBe(TimeSpan.FromMilliseconds(250));
        var grandfather = world.FindScene(Scenes.GrandfatherYard).ShouldNotBeNull();
        AssertSprite(grandfather, Assets.GrandfatherYardGrandfather, 16, 432, 300, 300);
        AssertSprite(grandfather, Assets.GrandfatherYardGrandmother, 256, 512, 220, 220);
    }

    private static bool IsWalkable(SceneDefinition scene, ScenePoint point)
    {
        foreach (var area in scene.WalkAreas)
        {
            if (!area.Area.Contains(point))
            {
                continue;
            }

            if (area.BlockedAreas?.Any(blocked => blocked.Contains(point)) == true)
            {
                continue;
            }

            return true;
        }

        return false;
    }

    private static void AssertWalkable(
        QuestDefinition world,
        SceneId sceneId,
        bool expected,
        params ScenePoint[] points)
    {
        var scene = world.FindScene(sceneId).ShouldNotBeNull();
        foreach (var point in points)
        {
            IsWalkable(scene, point).ShouldBe(
                expected,
                $"Point ({point.X}, {point.Y}) walkability in scene '{sceneId}' should be {expected}.");
        }
    }

    private static SceneSpriteDefinition AssertSprite(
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
        return sprite;
    }

    private static SceneSpriteDefinition AssertFenceDrawing(
        SceneDefinition scene,
        FlagId flag,
        double x,
        double y,
        double width,
        double height)
    {
        var sprites = scene.Sprites.ShouldNotBeNull()
            .Where(candidate => candidate.AssetKey == Assets.BusStopFenceDrawingOverlay)
            .Where(candidate =>
                candidate.VisibleWhen is not null &&
                candidate.VisibleWhen.OfType<FlagSet>().Any(condition => condition.Flag == flag))
            .ToList();
        var sprite = sprites.ShouldHaveSingleItem();
        sprite.Position.ShouldBe(new ScenePoint(x, y));
        sprite.Width.ShouldBe(width);
        sprite.Height.ShouldBe(height);
        return sprite;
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
