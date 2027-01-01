using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Validation;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Tests;

public class WorldValidationTests
{
    [Fact]
    public void Create_World_HasExpectedIdentityChaptersAndCatalog()
    {
        var world = VovachkaWorld.Create();

        world.WorldId.ShouldBe("vovachka");
        world.FormatVersion.ShouldBe(1);
        world.Chapters.Count.ShouldBe(3);
        world.Chapters[0].Id.ShouldBe(Chapters.Act1);
        world.Chapters[0].StartScene.ShouldBe(Scenes.HomeHall);
        world.Chapters[0].StartSpawn.ShouldBe(Spawns.HomeHallStart);
        world.Chapters[0].NextChapter.ShouldBe(Chapters.Act2);
        world.Chapters[1].Id.ShouldBe(Chapters.Act2);
        world.Chapters[1].StartScene.ShouldBe(Scenes.Street);
        world.Chapters[1].StartSpawn.ShouldBe(Spawns.StreetFromHall);
        world.Chapters[1].NextChapter.ShouldBe(Chapters.Act3);
        world.Chapters[2].Id.ShouldBe(Chapters.Act3);
        world.Chapters[2].StartScene.ShouldBe(Scenes.Village);
        world.Chapters[2].StartSpawn.ShouldBe(Spawns.VillageFromBus);
        world.Scenes.Select(scene => scene.Id).ShouldBe(
            [
                Scenes.HomeHall,
                Scenes.HomeBedroom,
                Scenes.HomeLiving,
                Scenes.HomeCorridor,
                Scenes.Street,
                Scenes.ShopExterior,
                Scenes.PharmacyExterior,
                Scenes.ShopInterior,
                Scenes.PharmacyInterior,
                Scenes.BusStop,
                Scenes.Village,
                Scenes.BekishYard,
                Scenes.GrandfatherYard
            ]);
        world.Items.Select(item => item.Id).ShouldBe(
            [
                Items.Letter,
                Items.Hammer,
                Items.Wallet,
                Items.Key,
                Items.Pencil,
                Items.Bread,
                Items.Baton,
                Items.Milk,
                Items.Cola,
                Items.Sausage,
                Items.Moonshine,
                Items.Vitamins,
                Items.Aspirin,
                Items.SleepingPills,
                Items.SausageSleeping,
                Items.SausageDoctors,
                Items.SausageSleepingDoctors,
                Items.StickNails
            ]);
        world.Verbs.Select(verb => verb.Id).ShouldBe([Verbs.Walk, Verbs.Use, Verbs.Look]);
        world.Actors.Select(actor => actor.Id).ShouldBe([Actors.Hero, Actors.Policeman, Actors.Dog]);
        world.Endings.Select(ending => ending.Id).ShouldBe(
            [Endings.Suicide, Endings.ToiletAccident, Endings.Arrested, Endings.WrongVillage, Endings.DogCatch, Endings.Win]);
    }

    [Fact]
    public void Validate_World_ReturnsNoErrors()
    {
        var world = VovachkaWorld.Create();

        var result = new QuestDefinitionValidator(world).Validate();

        result.IsValid.ShouldBeTrue(string.Join("; ", result.Errors.Select(error => error.Message)));
        result.Errors.ShouldBeEmpty();
    }

    [Fact]
    public void World_AllScenes_AreReachableFromAct1Start()
    {
        var world = VovachkaWorld.Create();

        var reachable = world.SceneGraph.ReachableFrom(ChaptersStartScene(world));

        reachable.ShouldBe(world.Scenes.Select(scene => scene.Id), ignoreOrder: true);
    }

    [Fact]
    public void World_Connections_TargetKnownScenesSpawnsAndTriggerHotspots()
    {
        var world = VovachkaWorld.Create();
        var connections = world.Scenes.SelectMany(scene => scene.Connections).ToList();

        connections.Count.ShouldBe(22);
        foreach (var connection in connections)
        {
            connection.From.ShouldBe(world.Scenes.Single(scene => scene.Connections.Contains(connection)).Id);
            world.FindScene(connection.To).ShouldNotBeNull();
            world.FindSpawn(connection.To, connection.TargetSpawn).ShouldNotBeNull();
            if (connection.Trigger == SceneConnectionTrigger.Hotspot)
            {
                connection.TriggerHotspot.ShouldNotBeNull();
                var hotspot = world.FindHotspot(connection.TriggerHotspot!.Value);
                hotspot.ShouldNotBeNull();
                hotspot!.Scene.ShouldBe(connection.From);
            }
        }
    }

    [Fact]
    public void World_CanonicalConnections_MatchContentModelTopology()
    {
        var world = VovachkaWorld.Create();

        AssertConnection(world, Connections.HallToBedroom, Scenes.HomeHall, Scenes.HomeBedroom, Spawns.HomeBedroomFromHall, SceneTransitionStyle.WalkThrough);
        AssertConnection(world, Connections.BedroomToHall, Scenes.HomeBedroom, Scenes.HomeHall, Spawns.HomeHallFromBedroom, SceneTransitionStyle.WalkThrough);
        AssertConnection(world, Connections.HallToLiving, Scenes.HomeHall, Scenes.HomeLiving, Spawns.HomeLivingFromHall, SceneTransitionStyle.WalkThrough);
        AssertConnection(world, Connections.LivingToHall, Scenes.HomeLiving, Scenes.HomeHall, Spawns.HomeHallFromLiving, SceneTransitionStyle.WalkThrough);
        AssertConnection(world, Connections.HallToCorridor, Scenes.HomeHall, Scenes.HomeCorridor, Spawns.HomeCorridorFromHall, SceneTransitionStyle.WalkThrough);
        AssertConnection(world, Connections.CorridorToHall, Scenes.HomeCorridor, Scenes.HomeHall, Spawns.HomeHallFromCorridor, SceneTransitionStyle.WalkThrough);
        AssertConnection(world, Connections.HallToStreet, Scenes.HomeHall, Scenes.Street, Spawns.StreetFromHall, SceneTransitionStyle.Fade);

        var street = world.FindConnection(Connections.HallToStreet)!;
        street.Effects.ShouldNotBeNull();
        street.Effects!.OfType<RemoveItem>().ShouldContain(effect => effect.Item == Items.Key);
        street.Effects!.OfType<StartChapter>().ShouldContain(effect => effect.Chapter == Chapters.Act2);

        AssertConnection(world, Connections.BusStopToVillage, Scenes.BusStop, Scenes.Village, Spawns.VillageFromBus, SceneTransitionStyle.Travel, SceneConnectionTrigger.TravelNode);
        AssertConnection(world, Connections.VillageToBekishYard, Scenes.Village, Scenes.BekishYard, Spawns.BekishYardFromVillage, SceneTransitionStyle.WalkThrough);
        AssertConnection(world, Connections.VillageToGrandfatherYard, Scenes.Village, Scenes.GrandfatherYard, Spawns.GrandfatherYardFromVillage, SceneTransitionStyle.WalkThrough);
        AssertConnection(world, Connections.BekishYardToVillage, Scenes.BekishYard, Scenes.Village, Spawns.VillageFromBekishYard, SceneTransitionStyle.WalkThrough);
        AssertConnection(world, Connections.GrandfatherYardToVillage, Scenes.GrandfatherYard, Scenes.Village, Spawns.VillageFromGrandfatherYard, SceneTransitionStyle.WalkThrough);
    }

    [Fact]
    public void CreateValidated_ReturnsValidDefinition()
    {
        var definition = VovachkaWorld.CreateValidated();

        definition.WorldId.ShouldBe("vovachka");
        definition.FormatVersion.ShouldBe(1);
        definition.Scenes.ShouldNotBeEmpty();
        definition.Rules.ShouldNotBeEmpty();
    }

    [Fact]
    public void World_EveryRule_ReferencesOnlyKnownIds()
    {
        var world = VovachkaWorld.Create();

        var result = world.Validate();

        result.Errors.ShouldNotContain(error => error.Code == QuestValidationErrorCode.UnknownReference);
        result.Errors.ShouldNotContain(error => error.Code == QuestValidationErrorCode.InvalidRuleMatch);
        foreach (var rule in world.Rules)
        {
            world.FindRule(rule.Id).ShouldNotBeNull($"Rule '{rule.Id}' could not be found again.");
        }
    }

    [Fact]
    public void World_RuleApproaches_MatchWalkThenActAndImmediatePolicy()
    {
        var world = VovachkaWorld.Create();

        foreach (var ruleId in new[]
                 {
                     RuleIds.HallWardrobeOpen,
                     RuleIds.HallWardrobeClose,
                     RuleIds.HallBagTake,
                     RuleIds.HallLetterTake,
                     RuleIds.BedroomHammerTake,
                     RuleIds.BedroomPencilTake,
                     RuleIds.BusStopFencePanelPencil,
                     RuleIds.BusStopFencePanelPencilSecond,
                     RuleIds.BusStopFenceSectionPencil,
                     RuleIds.BusStopFenceSectionPencilSecond,
                     RuleIds.BedroomLampSwitchUse,
                     RuleIds.LivingDoorOpen,
                     RuleIds.LivingDoorClose,
                     RuleIds.LivingKeyTake,
                     RuleIds.LivingWalletTake,
                     RuleIds.CorridorToiletUse,
                     RuleIds.CorridorToiletDoorClose,
                     RuleIds.CorridorToiletSeatUse,
                     RuleIds.HallExitStreetKey
                 })
        {
            world.FindRule(ruleId)!.Approach.ShouldBe(InteractionApproach.WalkThenApply, $"Rule '{ruleId}' should walk then act.");
        }

        foreach (var ruleId in new[]
                 {
                     RuleIds.HallWardrobeLook,
                     RuleIds.HallWardrobePanelUse,
                     RuleIds.HallExitBedroomWalk,
                     RuleIds.BedroomBookDraw,
                     RuleIds.BedroomBookDrawAlready,
                     RuleIds.BusStopFencePanelPencilAlready,
                     RuleIds.BusStopFenceSectionPencilAlready,
                     RuleIds.LivingDoorAlreadyOpen,
                     RuleIds.SelfHammerHit1,
                     RuleIds.SelfHammerHit2,
                     RuleIds.SelfHammerHit3
                 })
        {
            world.FindRule(ruleId)!.Approach.ShouldBe(InteractionApproach.Immediate, $"Rule '{ruleId}' should apply immediately.");
        }
    }

    [Fact]
    public void World_ActionScoreRules_AwardOnceWithPerActionValuesAndSkipNonScoringRules()
    {
        var world = VovachkaWorld.Create();

        AssertOneTimeScore(world.FindRule(RuleIds.HallWardrobeOpen)!, 1);
        AssertOneTimeScore(world.FindRule(RuleIds.HallBagTake)!, 10);
        AssertOneTimeScore(world.FindRule(RuleIds.HallLetterTake)!, 5);
        AssertOneTimeScore(world.FindRule(RuleIds.BedroomPencilTake)!, 5);
        AssertOneTimeScore(world.FindRule(RuleIds.BedroomBookDraw)!, 5);
        AssertNoScore(world.FindRule(RuleIds.BedroomBookDrawAlready)!);
        AssertNoScore(world.FindRule(RuleIds.BedroomPencilLook)!);
        AssertNoScore(world.FindRule(RuleIds.BedroomPencilNeedBag)!);
        AssertOneTimeScore(world.FindRule(RuleIds.CorridorToiletSeatUse)!, 10);
        AssertNoScore(world.FindRule(RuleIds.HallWardrobeLook)!);
        AssertNoScore(world.FindRule(RuleIds.HallWardrobeDoorAlreadyClosed)!);
        AssertNoScore(world.FindRule(RuleIds.HallExitStreetUseLocked)!);
        AssertNoScore(world.FindRule(RuleIds.SelfHammerHit1)!);
    }

    [Fact]
    public void World_Act2ActionRules_AwardOnceWithPerActionValuesAndSkipNonScoringRules()
    {
        var world = VovachkaWorld.Create();

        AssertNoScore(world.FindRule(new RuleId("street.window.left.hammer"))!);
        AssertNoScore(world.FindRule(new RuleId("street.window.middle.hammer"))!);
        AssertNoScore(world.FindRule(new RuleId("street.window.right.hammer"))!);
        AssertNoScore(world.FindRule(new RuleId("shop-exterior.window.hammer"))!);
        AssertNoScore(world.FindRule(new RuleId("shop-exterior.shop-window.hammer"))!);
        AssertNoScore(world.FindRule(new RuleId("pharmacy-exterior.window.hammer"))!);
        AssertOneTimeScore(world.FindRule(new RuleId("pharmacy-interior.cabinet.hammer"))!, 10);
        AssertOneTimeScore(world.FindRule(new RuleId("pharmacy-interior.pills.use"))!, 5);
        AssertOneTimeScore(world.FindRule(RuleIds.InventorySausageSleepingPills)!, 10);
        AssertNoScore(world.FindRule(RuleIds.InventorySausageDoctorsSleepingPills)!);
        AssertNoScore(world.FindRule(new RuleId("inventory.sausage-sleeping.sleeping-pills"))!);
        AssertOneTimeScore(world.FindRule(new RuleId("policeman.moonshine"))!, 10);
        AssertOneTimeScore(world.FindRule(RuleIds.BusStopFencePanelPencil)!, 5);
        AssertOneTimeScore(world.FindRule(RuleIds.BusStopFencePanelPencilSecond)!, 10);
        AssertNoScore(world.FindRule(RuleIds.BusStopFencePanelPencilAlready)!);
        AssertOneTimeScore(world.FindRule(RuleIds.BusStopFenceSectionPencil)!, 5);
        AssertOneTimeScore(world.FindRule(RuleIds.BusStopFenceSectionPencilSecond)!, 10);
        AssertNoScore(world.FindRule(RuleIds.BusStopFenceSectionPencilAlready)!);
        AssertNoScore(world.FindRule(new RuleId("street.exit.shop"))!);
        AssertNoScore(world.FindRule(new RuleId("shop-interior.bread.look"))!);
    }

    [Fact]
    public void World_Act3ActionRules_AwardExpectedScores()
    {
        var world = VovachkaWorld.Create();

        AssertOneTimeScore(world.FindRule(RuleIds.VillageStickTake)!, 5);
        var dogKill = world.FindRule(RuleIds.DogStickKill)!;
        var asleep = dogKill.Effects!.OfType<Conditional>().ShouldHaveSingleItem();
        var scoreGuard = asleep.ThenEffects.OfType<Conditional>().ShouldHaveSingleItem();
        var setFlag = scoreGuard.ThenEffects.OfType<SetFlag>().ShouldHaveSingleItem();
        var addScore = scoreGuard.ThenEffects.OfType<AddScore>().ShouldHaveSingleItem();
        scoreGuard.Condition.ShouldBeOfType<FlagClear>().Flag.ShouldBe(setFlag.Flag);
        addScore.Amount.ShouldBe(20);
        AssertNoScore(world.FindRule(new RuleId("dog.stick.miss"))!);
    }

    [Fact]
    public void World_Act3SequencesAndChapter_UseVillageAmbienceAndArrivalStart()
    {
        var world = VovachkaWorld.Create();

        var act3 = world.FindChapter(Chapters.Act3).ShouldNotBeNull();
        act3.StartScene.ShouldBe(Scenes.Village);
        act3.StartSpawn.ShouldBe(Spawns.VillageFromBus);
        act3.AmbienceCue.ShouldBe(AudioCues.MusicVillage);
        act3.StartEffects.ShouldNotBeNull();
        act3.StartEffects!.OfType<StartSequence>().ShouldContain(effect => effect.Sequence == Sequences.Act3Arrival);

        var village = world.FindScene(Scenes.Village).ShouldNotBeNull();
        village.Labels.ShouldNotBeNull().Select(label => label.Text).ShouldBe(
        [
            Texts.VillageLabelGrandfather,
            Texts.VillageLabelBekish,
            Texts.VillageLabelVaroni
        ]);
        var grandfatherLabel = village.Labels!.Single(label => label.Text == Texts.VillageLabelGrandfather);
        grandfatherLabel.Width.ShouldBeGreaterThanOrEqualTo(110);
        (grandfatherLabel.Position.X + (grandfatherLabel.Width / 2)).ShouldBe(57);
        var bekish = world.FindScene(Scenes.BekishYard).ShouldNotBeNull();
        bekish.Labels.ShouldNotBeNull().Single().Text.ShouldBe(Texts.VillageLabelBekish);
    }

    [Fact]
    public void World_EveryHotspot_HasLookAndUseFallbackRules()
    {
        var world = VovachkaWorld.Create();

        foreach (var hotspot in world.Scenes.SelectMany(scene => scene.Hotspots))
        {
            world.Rules.Any(rule =>
                rule.Match.Hotspot == hotspot.Id &&
                rule.Match.Verb == Verbs.Look &&
                rule.Match.Tool == null)
                .ShouldBeTrue($"Hotspot '{hotspot.Id}' needs a look rule.");
            world.Rules.Any(rule =>
                rule.Match.Hotspot == hotspot.Id &&
                rule.Match.Verb == Verbs.Use &&
                rule.Match.Tool == null)
                .ShouldBeTrue($"Hotspot '{hotspot.Id}' needs a use fallback rule.");
        }
    }

    [Fact]
    public void World_EveryItem_HasSourceAndUseOrRedHerringStatus()
    {
        var world = VovachkaWorld.Create();
        var sources = new HashSet<ItemId>();
        foreach (var rule in world.Rules)
        {
            CollectItems(rule.Effects, sources);
        }

        foreach (var dialogue in world.Dialogues)
        {
            foreach (var node in dialogue.Nodes)
            {
                switch (node)
                {
                    case ChoiceNode choice:
                        foreach (var option in choice.Options)
                        {
                            CollectItems(option.Effects, sources);
                        }

                        break;
                    case EffectsNode effects:
                        CollectItems(effects.Effects, sources);
                        break;
                }
            }
        }

        foreach (var scene in world.Scenes)
        {
            foreach (var connection in scene.Connections)
            {
                CollectItems(connection.Effects, sources);
            }

            foreach (var sceneEvent in scene.Events)
            {
                CollectItems(sceneEvent.Effects, sources);
            }
        }

        foreach (var sequence in world.Sequences)
        {
            foreach (var step in sequence.Steps.OfType<ApplyEffectsStep>())
            {
                CollectItems(step.Effects, sources);
            }
        }

        foreach (var item in world.Items)
        {
            sources.ShouldContain(item.Id, $"Item '{item.Id}' needs a source.");
            var hasUseRule = world.Rules.Any(rule =>
                rule.Match.Tool == item.Id ||
                rule.Match.InventoryItem == item.Id);
            (item.UseText is not null || hasUseRule).ShouldBeTrue($"Item '{item.Id}' needs a use or red-herring status.");
            item.LookText.ShouldNotBeNull();
        }
    }

    [Fact]
    public void World_ChaseSpawns_DeclareExplicitEntryEdges()
    {
        var world = VovachkaWorld.Create();

        AssertSpawnEntryEdge(world, Scenes.Street, Spawns.StreetFromHall, SceneEdge.Top);
        AssertSpawnEntryEdge(world, Scenes.Street, Spawns.StreetFromShop, SceneEdge.Right);
        AssertSpawnEntryEdge(world, Scenes.Street, Spawns.StreetFromBusStop, SceneEdge.Left);
        AssertSpawnEntryEdge(world, Scenes.ShopExterior, Spawns.ShopExteriorFromStreet, SceneEdge.Left);
        AssertSpawnEntryEdge(world, Scenes.ShopExterior, Spawns.ShopExteriorFromPharmacy, SceneEdge.Right);
        AssertSpawnEntryEdge(world, Scenes.ShopExterior, Spawns.ShopExteriorFromInterior, SceneEdge.Top);
        AssertSpawnEntryEdge(world, Scenes.PharmacyExterior, Spawns.PharmacyExteriorFromShop, SceneEdge.Left);
        AssertSpawnEntryEdge(world, Scenes.PharmacyExterior, Spawns.PharmacyExteriorFromInterior, SceneEdge.Top);
        AssertSpawnEntryEdge(world, Scenes.ShopInterior, Spawns.ShopInteriorFromStreet, SceneEdge.Left);
        AssertSpawnEntryEdge(world, Scenes.PharmacyInterior, Spawns.PharmacyInteriorFromStreet, SceneEdge.Right);
        AssertSpawnEntryEdge(world, Scenes.BusStop, Spawns.BusStopFromStreet, SceneEdge.Right);
        AssertSpawnEntryEdge(world, Scenes.Village, Spawns.VillageFromBus, SceneEdge.Bottom);
        AssertSpawnEntryEdge(world, Scenes.Village, Spawns.VillageFromBekishYard, SceneEdge.Right);
        AssertSpawnEntryEdge(world, Scenes.Village, Spawns.VillageFromGrandfatherYard, SceneEdge.Left);
        AssertSpawnEntryEdge(world, Scenes.BekishYard, Spawns.BekishYardFromVillage, SceneEdge.Left);
        AssertSpawnEntryEdge(world, Scenes.GrandfatherYard, Spawns.GrandfatherYardFromVillage, SceneEdge.Right);
    }

    [Fact]
    public void World_ChaseSequences_UseSharedChapterScopedPursuitDefinitions()
    {
        var world = VovachkaWorld.Create();

        var policemanChases = world.Sequences
            .Where(sequence => sequence.Id.Value.Contains(".policeman.chase", StringComparison.Ordinal))
            .ToList();
        policemanChases.ShouldHaveSingleItem().Id.ShouldBe(Sequences.PolicemanChase);
        var policemanChase = world.FindSequence(Sequences.PolicemanChase).ShouldNotBeNull();
        policemanChase.Scope.ShouldBe(SequenceScope.Chapter);
        var policemanPursuit = policemanChase.Steps.OfType<PursueActorStep>().ShouldHaveSingleItem();
        policemanPursuit.Actor.ShouldBe(Actors.Policeman);
        policemanPursuit.Target.ShouldBe(Actors.Hero);
        policemanPursuit.CaptureDistance.ShouldBe(VovachkaChaseValues.PolicemanCaptureDistance);
        policemanPursuit.CaptureEffects.ShouldNotBeNull();
        policemanPursuit.CaptureEffects!.OfType<StopSound>()
            .ShouldContain(effect => effect.Cue == AudioCues.Alarm);
        policemanPursuit.CaptureEffects.OfType<StopSound>()
            .ShouldContain(effect => effect.Cue == AudioCues.PolicemanStep);
        policemanPursuit.CaptureEffects.OfType<EndGame>()
            .ShouldContain(effect => effect.Ending == Endings.Arrested);

        var dogChase = world.FindSequence(Sequences.DogPursuit).ShouldNotBeNull();
        dogChase.Scope.ShouldBe(SequenceScope.Chapter);
        var dogPursuit = dogChase.Steps.OfType<PursueActorStep>().ShouldHaveSingleItem();
        dogPursuit.Actor.ShouldBe(Actors.Dog);
        dogPursuit.Target.ShouldBe(Actors.Hero);
        dogPursuit.CaptureDistance.ShouldBe(VovachkaChaseValues.DogCaptureDistance);
        dogPursuit.CaptureEffects.ShouldNotBeNull();
        dogPursuit.CaptureEffects!.OfType<EndGame>()
            .ShouldContain(effect => effect.Ending == Endings.DogCatch);

        world.FindSequence(new SequenceId("sequence.policeman.chase.street")).ShouldBeNull();
        world.FindSequence(new SequenceId("sequence.policeman.chase.shop-exterior")).ShouldBeNull();
        world.FindSequence(new SequenceId("sequence.policeman.chase.pharmacy-exterior")).ShouldBeNull();
        world.FindSequence(new SequenceId("sequence.policeman.chase.shop-interior")).ShouldBeNull();
        world.FindSequence(new SequenceId("sequence.policeman.chase.pharmacy-interior")).ShouldBeNull();
        world.FindSequence(new SequenceId("sequence.policeman.chase.bus-stop")).ShouldBeNull();
    }

    private static void AssertSpawnEntryEdge(
        QuestDefinition world,
        SceneId sceneId,
        SpawnId spawnId,
        SceneEdge expected)
    {
        var spawn = world.FindSpawn(sceneId, spawnId).ShouldNotBeNull();
        spawn.EntryEdge.ShouldBe(expected);
    }

    private static SceneId ChaptersStartScene(QuestDefinition world) => world.Chapters[0].StartScene;

    private static void AssertOneTimeScore(QuestRule rule, int expectedAmount)
    {
        var conditional = rule.Effects!.OfType<Conditional>().ShouldHaveSingleItem();
        var condition = conditional.Condition.ShouldBeOfType<FlagClear>();
        var setFlag = conditional.ThenEffects.OfType<SetFlag>().ShouldHaveSingleItem();
        var addScore = conditional.ThenEffects.OfType<AddScore>().ShouldHaveSingleItem();
        condition.Flag.ShouldBe(setFlag.Flag);
        addScore.Amount.ShouldBe(expectedAmount);
        rule.Effects!.OfType<AddScore>().ShouldBeEmpty();
    }

    private static void AssertNoScore(QuestRule rule)
    {
        rule.Effects!.OfType<AddScore>().ShouldBeEmpty();
        rule.Effects!.OfType<Conditional>().SelectMany(effect => effect.ThenEffects)
            .OfType<AddScore>()
            .ShouldBeEmpty();
    }

    private static void AssertConnection(
        QuestDefinition world,
        SceneConnectionId id,
        SceneId from,
        SceneId to,
        SpawnId targetSpawn,
        SceneTransitionStyle style,
        SceneConnectionTrigger trigger = SceneConnectionTrigger.Hotspot)
    {
        var connection = world.FindConnection(id);
        connection.ShouldNotBeNull($"Connection '{id}' is missing.");
        connection!.From.ShouldBe(from);
        connection.To.ShouldBe(to);
        connection.TargetSpawn.ShouldBe(targetSpawn);
        connection.Style.ShouldBe(style);
        connection.Trigger.ShouldBe(trigger);
    }

    private static void CollectItems(IReadOnlyList<IQuestEffect>? effects, HashSet<ItemId> sources)
    {
        if (effects is null)
        {
            return;
        }

        foreach (var effect in effects)
        {
            if (effect is GiveItem give)
            {
                sources.Add(give.Item);
            }
            else if (effect is TransformItem transform)
            {
                sources.Add(transform.To);
            }
            else if (effect is Conditional conditional)
            {
                CollectItems(conditional.ThenEffects, sources);
                CollectItems(conditional.ElseEffects, sources);
            }
        }
    }
}
