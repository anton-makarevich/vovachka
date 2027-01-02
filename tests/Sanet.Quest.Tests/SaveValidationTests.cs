using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Persistence;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class SaveValidationTests
{
    private static readonly SequenceId PursuitSequence = new("sequence.test.save-validation.pursuit");

    [Fact]
    public void TryRestore_NullRequiredCollections_ReturnInvalidSnapshot()
    {
        var save = NewSave();
        SaveGame[] malformed =
        [
            save with { Flags = null! },
            save with { Variables = null! },
            save with { Inventory = null! },
            save with { Actors = null! },
            save with { SceneRuntime = null! },
            save with { ActiveSequences = null! },
            save with { Journal = null! },
            save with { VisitedScenes = null! },
            save with { VisitedHotspots = null! }
        ];

        foreach (var candidate in malformed)
        {
            AssertRejected(candidate);
        }
    }

    [Fact]
    public void Restore_NullRequiredCollection_ThrowsTypedValidationException()
    {
        var session = ToyWorld.CreateSession();
        var save = session.CreateSave() with { Flags = null! };

        var exception = Should.Throw<SaveGameValidationException>(() => session.Restore(save));

        exception.ErrorCode.ShouldBe(SaveGameErrorCode.InvalidSnapshot);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
    }

    [Fact]
    public void TryRestore_UnknownChapterOrSpawn_ReturnsInvalidSnapshot()
    {
        var save = NewSave();

        AssertRejected(save with { Chapter = new ChapterId("chapter.toy.missing") });
        AssertRejected(save with { Spawn = new SpawnId("spawn.toy.missing") });
        AssertRejected(save with { Hero = save.Hero! with { Actor = new ActorId("actor.toy.missing") } });
    }

    [Fact]
    public void TryRestore_UnknownActorReference_ReturnsInvalidSnapshot()
    {
        var save = NewSave();
        var missingActor = new ActorId("actor.toy.missing");
        var actors = new Dictionary<ActorId, SaveActor>(save.Actors)
        {
            [missingActor] = save.Hero! with { Actor = missingActor }
        };

        AssertRejected(save with { Actors = actors });
    }

    [Fact]
    public void TryRestore_InvalidActiveDialogueReference_ReturnsInvalidSnapshot()
    {
        var save = NewSave();

        AssertRejected(save with
        {
            ActiveDialogue = new SaveActiveDialogue(new DialogueId("dialogue.toy.missing"), "start")
        });
        AssertRejected(save with
        {
            ActiveDialogue = new SaveActiveDialogue(ToyWorld.ShopDialogue, "missing-node")
        });
    }

    [Fact]
    public void TryRestore_InvalidActiveSequenceReference_ReturnsInvalidSnapshot()
    {
        var save = NewSave();

        AssertRejected(save with
        {
            ActiveSequences = [new SaveActiveSequence(new SequenceId("sequence.toy.missing"), 0, SequenceScope.Scene)]
        });
        AssertRejected(save with
        {
            ActiveSequences = [new SaveActiveSequence(ToyWorld.IntroSequence, 99, SequenceScope.Scene)]
        });
        AssertRejected(save with { ActiveSequences = [null!] });
    }

    [Fact]
    public void TryRestore_MalformedCheckpoint_ReturnsInvalidSnapshot()
    {
        var save = NewSave();
        save.ChapterCheckpoint.ShouldNotBeNull();

        AssertRejected(save with
        {
            ChapterCheckpoint = save.ChapterCheckpoint! with { Flags = null! }
        });
        AssertRejected(save with
        {
            ChapterCheckpoint = save.ChapterCheckpoint! with { Scene = new SceneId("scene.toy.missing") }
        });
    }

    [Fact]
    public void TryRestore_WhenSaveIsNull_ReturnsInvalidSnapshot()
    {
        var session = ToyWorld.CreateSession();

        var restored = session.TryRestore(null!, out var error);

        restored.ShouldBeFalse();
        error.ShouldNotBeNull();
        error!.Code.ShouldBe(SaveGameErrorCode.InvalidSnapshot);
        error.Message.ShouldContain("null");
    }

    [Fact]
    public void TryRestore_WhenChapterCheckpointIsNull_RestoresWithoutCheckpoint()
    {
        var session = ToyWorld.CreateSession();
        var save = session.CreateSave() with { ChapterCheckpoint = null };
        var restored = ToyWorld.CreateSession();

        var result = restored.TryRestore(save, out var error);

        result.ShouldBeTrue();
        error.ShouldBeNull();
        restored.State.ChapterStart.ShouldBeNull();
    }

    [Fact]
    public void TryRestore_InvalidQuickItem_ReturnsInvalidSnapshot()
    {
        var save = NewSave();

        AssertRejected(save with { QuickItemId = new ItemId("item.toy.missing") });
        AssertRejected(save with { QuickItemId = ToyWorld.Coin });
        AssertRejected(save with
        {
            Inventory = [new SaveInventoryItem(ToyWorld.Coin, 0)],
            QuickItemId = ToyWorld.Coin
        });
    }

    [Fact]
    public void TryRestore_DuplicateInventoryEntries_ReturnsInvalidSnapshot()
    {
        var save = NewSave();

        AssertRejected(save with
        {
            Inventory = [new SaveInventoryItem(ToyWorld.Coin, 1), new SaveInventoryItem(ToyWorld.Coin, 0)],
            QuickItemId = ToyWorld.Coin
        });
        AssertRejected(save with
        {
            Inventory = [new SaveInventoryItem(ToyWorld.Coin, 1), new SaveInventoryItem(ToyWorld.Coin, 2)]
        });
    }

    [Fact]
    public void TryRestore_OwnedQuickItem_IsRestored()
    {
        var session = ToyWorld.CreateSession();
        var save = session.CreateSave() with
        {
            Inventory = [new SaveInventoryItem(ToyWorld.Coin, 2)],
            QuickItemId = ToyWorld.Coin
        };

        var restored = ToyWorld.CreateSession();
        var result = restored.TryRestore(save, out var error);

        result.ShouldBeTrue();
        error.ShouldBeNull();
        restored.State.QuickItemId.ShouldBe(ToyWorld.Coin);
    }

    [Fact]
    public void TryRestore_InvalidInventoryOrSceneRuntimeReference_ReturnsInvalidSnapshot()
    {
        var save = NewSave();
        var missingItem = new ItemId("item.toy.missing");
        var missingScene = new SceneId("scene.toy.missing");

        AssertRejected(save with { Inventory = [new SaveInventoryItem(missingItem, 1)] });
        AssertRejected(save with { Inventory = [new SaveInventoryItem(ToyWorld.Key, -1)] });
        AssertRejected(save with
        {
            Inventory =
            [
                new SaveInventoryItem(ToyWorld.Key, 1)
                {
                    Variables = new Dictionary<VariableId, int> { [new VariableId("")] = 1 }
                }
            ]
        });
        AssertRejected(save with
        {
            SceneRuntime = new Dictionary<SceneId, SaveSceneRuntime>(save.SceneRuntime)
            {
                [missingScene] = new SaveSceneRuntime()
            }
        });
    }

    [Fact]
    public void TryRestore_InvalidPendingInteraction_ReturnsInvalidSnapshot()
    {
        var save = NewSave();

        AssertRejected(save with { PendingInteraction = new SavePendingInteraction() });
        AssertRejected(save with
        {
            PendingInteraction = new SavePendingInteraction(RuleId: new RuleId("rule.toy.missing"))
        });
        AssertRejected(save with
        {
            PendingInteraction = new SavePendingInteraction(ConnectionId: new SceneConnectionId("connection.toy.missing"))
        });
        AssertRejected(save with
        {
            PendingInteraction = new SavePendingInteraction(ToyWorld.RuleChestDefault, ToyWorld.HallToYard)
        });
    }

    [Fact]
    public void TryRestore_CheckpointWithInvalidReferencesOrValues_ReturnsInvalidSnapshot()
    {
        var save = NewSave();
        var checkpoint = save.ChapterCheckpoint!;
        var missingActor = new ActorId("actor.toy.missing");
        var missingScene = new SceneId("scene.toy.missing");
        var missingHotspot = new HotspotId("hotspot.toy.missing");

        SaveGame[] malformed =
        [
            save with { ChapterCheckpoint = checkpoint with { Chapter = new ChapterId("chapter.toy.missing") } },
            save with { ChapterCheckpoint = checkpoint with { Spawn = new SpawnId("spawn.toy.missing") } },
            save with { ChapterCheckpoint = checkpoint with { Hero = missingActor } },
            save with { ChapterCheckpoint = checkpoint with { Flags = [new FlagId("")] } },
            save with
            {
                ChapterCheckpoint = checkpoint with
                {
                    Variables = new Dictionary<VariableId, int> { [new VariableId("")] = 1 }
                }
            },
            save with
            {
                ChapterCheckpoint = checkpoint with { Inventory = [new SaveInventoryItem(ToyWorld.Key, -1)] }
            },
            save with { ChapterCheckpoint = checkpoint with { Journal = [new TextKey("")] } },
            save with
            {
                ChapterCheckpoint = checkpoint with
                {
                    Actors = new Dictionary<ActorId, SaveActor> { [missingActor] = save.Hero! }
                }
            },
            save with
            {
                ChapterCheckpoint = checkpoint with
                {
                    SceneRuntime = new Dictionary<SceneId, SaveSceneRuntime> { [missingScene] = new() }
                }
            },
            save with { ChapterCheckpoint = checkpoint with { VisitedScenes = [missingScene] } },
            save with { ChapterCheckpoint = checkpoint with { VisitedHotspots = [missingHotspot] } }
        ];

        foreach (var candidate in malformed)
        {
            AssertRejected(candidate);
        }
    }

    [Fact]
    public void TryRestore_SaveWithMalformedReferencesOrEntries_ReturnsInvalidSnapshot()
    {
        var save = NewSave();

        AssertRejected(save with { Hero = null });
        AssertRejected(save with { Hero = save.Hero! with { Scene = new SceneId("scene.toy.missing") } });
        AssertRejected(save with { ActiveDialogue = new SaveActiveDialogue(ToyWorld.ShopDialogue, " ") });
        AssertRejected(save with { Flags = [new FlagId("")] });
        AssertRejected(save with
        {
            Variables = new Dictionary<VariableId, int> { [new VariableId("")] = 1 }
        });
        AssertRejected(save with { Journal = [new TextKey("")] });
        AssertRejected(save with { VisitedScenes = [new SceneId("scene.toy.missing")] });
        AssertRejected(save with { VisitedHotspots = [new HotspotId("hotspot.toy.missing")] });
        AssertRejected(save with { Inventory = [null!] });
        AssertRejected(save with
        {
            Actors = new Dictionary<ActorId, SaveActor> { [ToyWorld.Merchant] = null! }
        });
        AssertRejected(save with
        {
            SceneRuntime = new Dictionary<SceneId, SaveSceneRuntime> { [ToyWorld.Hall] = null! }
        });
    }

    [Fact]
    public void TryRestore_NonHeroActorWithUnknownScene_ReturnsInvalidSnapshot()
    {
        var save = NewSave();
        var unknownScene = new SceneId("scene.toy.missing");
        var actors = new Dictionary<ActorId, SaveActor>(save.Actors)
        {
            [ToyWorld.Merchant] = save.Actors[ToyWorld.Merchant] with { Scene = unknownScene }
        };
        var session = ToyWorld.CreateSession();

        var restored = session.TryRestore(save with { Actors = actors }, out var error);

        restored.ShouldBeFalse();
        error.ShouldNotBeNull();
        error!.Code.ShouldBe(SaveGameErrorCode.InvalidSnapshot);
        error.Message.ShouldContain($"references unknown scene '{unknownScene}'");
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void TryRestore_NonFiniteMovementTarget_ReturnsInvalidSnapshot(double coordinate)
    {
        var save = NewSave();
        var candidate = save with
        {
            Hero = save.Hero! with { MovementTarget = new ScenePoint(coordinate, 10) }
        };
        var session = ToyWorld.CreateSession();

        var restored = session.TryRestore(candidate, out var error);

        restored.ShouldBeFalse();
        error.ShouldNotBeNull();
        error!.Code.ShouldBe(SaveGameErrorCode.InvalidSnapshot);
        error.Message.ShouldContain("non-finite movement target");
    }

    [Fact]
    public void TryRestore_InvalidActorTransitionAndPursuitState_ReturnsInvalidSnapshot()
    {
        var definition = WorldWithPursuit();
        var save = NewSave(definition);
        var hero = save.Hero!;
        var missingScene = new SceneId("scene.toy.missing");
        var missingActor = new ActorId("actor.toy.missing");
        var missingSequence = new SequenceId("sequence.toy.missing");
        var validEntry = new SceneEntry(SceneEdge.Left, new ScenePoint(50, 50));
        var validTransition = new SceneTransition(
            ToyWorld.Yard,
            new ScenePoint(100, 100),
            ToyWorld.Hall,
            validEntry);
        SaveActor HeroWithTransition(SceneTransition transition, SceneEntry? entry = null) => hero with
        {
            Entry = entry ?? transition.Entry,
            LastSceneTransition = transition,
            SceneTransitions = [transition]
        };
        var first = new SceneTransition(
            ToyWorld.Hall,
            new ScenePoint(50, 50),
            ToyWorld.Yard,
            validEntry);
        var second = new SceneTransition(
            ToyWorld.Cellar,
            new ScenePoint(60, 60),
            ToyWorld.Hall,
            validEntry);
        SaveGame[] malformed =
        [
            save with { Hero = hero with { Position = new ScenePoint(double.NaN, 0) } },
            save with { Hero = hero with { Entry = new SceneEntry((SceneEdge)99, new ScenePoint(50, 50)) } },
            save with
            {
                Hero = hero with
                {
                    Entry = new SceneEntry(SceneEdge.Left, new ScenePoint(double.PositiveInfinity, 0))
                }
            },
            save with { Hero = hero with { Entry = validEntry } },
            save with { Hero = hero with { SceneTransitions = null! } },
            save with
            {
                Hero = hero with
                {
                    Entry = validEntry,
                    SceneTransitions = [validTransition]
                }
            },
            save with
            {
                Hero = HeroWithTransition(new SceneTransition(
                    missingScene,
                    new ScenePoint(50, 50),
                    ToyWorld.Hall,
                    validEntry))
            },
            save with
            {
                Hero = HeroWithTransition(new SceneTransition(
                    ToyWorld.Hall,
                    new ScenePoint(50, 50),
                    missingScene,
                    validEntry))
            },
            save with
            {
                Hero = HeroWithTransition(new SceneTransition(
                    ToyWorld.Yard,
                    new ScenePoint(50, 50),
                    ToyWorld.Cellar,
                    validEntry))
            },
            save with
            {
                Hero = HeroWithTransition(new SceneTransition(
                    ToyWorld.Yard,
                    new ScenePoint(double.NaN, 0),
                    ToyWorld.Hall,
                    validEntry))
            },
            save with
            {
                Hero = HeroWithTransition(new SceneTransition(
                    ToyWorld.Yard,
                    new ScenePoint(50, 50),
                    ToyWorld.Hall,
                    new SceneEntry((SceneEdge)99, new ScenePoint(50, 50))))
            },
            save with
            {
                Hero = hero with
                {
                    Entry = second.Entry,
                    LastSceneTransition = second,
                    SceneTransitions = [first, second]
                }
            },
            save with
            {
                Hero = HeroWithTransition(
                    validTransition,
                    new SceneEntry(SceneEdge.Right, new ScenePoint(60, 60)))
            },
            save with { Hero = hero with { PursuitState = CreatePursuit(ownerSequence: missingSequence) } },
            save with { Hero = hero with { PursuitState = CreatePursuit(ownerStepIndex: 1) } },
            save with
            {
                Hero = hero with
                {
                    PursuitState = CreatePursuit(
                        ownerSequence: ToyWorld.IntroSequence,
                        ownerStepIndex: 0)
                }
            },
            save with { Hero = hero with { PursuitState = CreatePursuit(target: ToyWorld.Hero) } },
            save with { Hero = hero with { PursuitState = CreatePursuit(target: missingActor) } },
            save with { Hero = hero with { PursuitState = CreatePursuit(target: ToyWorld.Cat) } },
            save with { Hero = hero with { PursuitState = CreatePursuit(targetScene: missingScene) } },
            save with { Hero = hero with { PursuitState = CreatePursuit(fromScene: missingScene) } },
            save with
            {
                Hero = hero with
                {
                    PursuitState = CreatePursuit(
                        fromScene: ToyWorld.Yard,
                        targetScene: ToyWorld.Cellar)
                }
            },
            save with
            {
                Hero = hero with
                {
                    PursuitState = CreatePursuit(
                        fromScene: ToyWorld.Hall,
                        targetScene: ToyWorld.Hall)
                }
            },
            save with { Hero = hero with { PursuitState = CreatePursuit(ownerStepIndex: -1) } },
            save with
            {
                Hero = hero with
                {
                    PursuitState = CreatePursuit(
                        targetEntry: new SceneEntry((SceneEdge)99, new ScenePoint(50, 50)))
                }
            },
            save with
            {
                Hero = hero with
                {
                    PursuitState = CreatePursuit(exitPoint: new ScenePoint(double.NaN, 0))
                }
            },
            save with { Hero = hero with { PursuitState = CreatePursuit(remainingDistance: double.NaN) } },
            save with
            {
                Hero = hero with
                {
                    PursuitState = CreatePursuit(remainingDistance: double.PositiveInfinity)
                }
            },
            save with { Hero = hero with { PursuitState = CreatePursuit(remainingDistance: -1) } },
            save with { Hero = hero with { PursuitState = CreatePursuit(remainingDistance: 0) } }
        ];

        foreach (var candidate in malformed)
        {
            AssertRejected(candidate, definition);
        }
    }

    [Fact]
    public void TryRestore_InvalidNonHeroActorEntry_ReturnsInvalidSnapshot()
    {
        var save = NewSave();
        var actors = new Dictionary<ActorId, SaveActor>(save.Actors)
        {
            [ToyWorld.Merchant] = save.Actors[ToyWorld.Merchant] with
            {
                Entry = new SceneEntry((SceneEdge)99, new ScenePoint(50, 50))
            }
        };

        AssertRejected(save with { Actors = actors });
    }

    [Fact]
    public void TryRestore_ValidActorTransitionAndPursuitState_IsAccepted()
    {
        var definition = WorldWithPursuit();
        var save = NewSave(definition);
        var entry = new SceneEntry(SceneEdge.Left, new ScenePoint(50, 50));
        var transition = new SceneTransition(
            ToyWorld.Yard,
            new ScenePoint(100, 100),
            ToyWorld.Hall,
            entry);
        var pursuit = CreatePursuit();
        var candidate = save with
        {
            Hero = save.Hero! with
            {
                Entry = entry,
                LastSceneTransition = transition,
                SceneTransitions = [transition],
                PursuitState = pursuit
            }
        };
        var restored = new QuestSession(
            definition,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        var result = restored.TryRestore(candidate, out var error);

        result.ShouldBeTrue();
        error.ShouldBeNull();
        restored.State.HeroState.Entry.ShouldBe(entry);
        restored.State.HeroState.LastSceneTransition.ShouldBe(transition);
        restored.State.HeroState.SceneTransitions.ShouldBe([transition]);
        restored.State.HeroState.PursuitState.ShouldNotBeNull();
        restored.State.HeroState.PursuitState!.Target.ShouldBe(ToyWorld.Merchant);
        restored.State.HeroState.PursuitState.RemainingDistance.ShouldBe(10);
    }

    private static PursuitState CreatePursuit(
        SequenceId? ownerSequence = null,
        int ownerStepIndex = 0,
        ActorId? target = null,
        SceneId? targetScene = null,
        SceneEntry? targetEntry = null,
        SceneId? fromScene = null,
        ScenePoint? exitPoint = null,
        double remainingDistance = 10) => new()
    {
        OwnerSequence = ownerSequence ?? PursuitSequence,
        OwnerStepIndex = ownerStepIndex,
        Target = target ?? ToyWorld.Merchant,
        TargetScene = targetScene ?? ToyWorld.Yard,
        TargetEntry = targetEntry ?? new SceneEntry(SceneEdge.Left, new ScenePoint(50, 50)),
        FromScene = fromScene ?? ToyWorld.Hall,
        ExitPoint = exitPoint ?? new ScenePoint(110, 100),
        RemainingDistance = remainingDistance
    };

    private static QuestDefinition WorldWithPursuit()
    {
        var world = ToyWorld.Create();
        var sequence = new SequenceDefinition(
            PursuitSequence,
            SequenceScope.Global,
            [new PursueActorStep(ToyWorld.Hero, ToyWorld.Merchant, 20)]);
        return world with { Sequences = [.. world.Sequences, sequence] };
    }

    private static SaveGame NewSave(QuestDefinition? definition = null) =>
        new QuestSession(
            definition ?? ToyWorld.Create(),
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)))
            .CreateSave();

    private static void AssertRejected(SaveGame save, QuestDefinition? definition = null)
    {
        var session = new QuestSession(
            definition ?? ToyWorld.Create(),
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        var scene = session.State.CurrentScene;
        var position = session.State.HeroState.Position;

        var restored = session.TryRestore(save, out var error);

        restored.ShouldBeFalse();
        error.ShouldNotBeNull();
        error!.Code.ShouldBe(SaveGameErrorCode.InvalidSnapshot);
        session.State.CurrentScene.ShouldBe(scene);
        session.State.HeroState.Position.ShouldBe(position);
    }

    [Fact]
    public void TryRestore_UnknownScene_ReturnsInvalidSnapshot()
    {
        var save = NewSave();

        AssertRejected(save with { Scene = new SceneId("scene.toy.missing") });
    }

    [Fact]
    public void TryRestore_ActorStateIdMismatch_ReturnsInvalidSnapshot()
    {
        var save = NewSave();
        var actors = new Dictionary<ActorId, SaveActor>(save.Actors)
        {
            [ToyWorld.Hero] = save.Hero! with { Actor = ToyWorld.Merchant }
        };

        AssertRejected(save with { Actors = actors });
    }

    [Fact]
    public void TryRestore_SceneRuntimeWithNegativeVisitCount_ReturnsInvalidSnapshot()
    {
        var save = NewSave();
        var sceneRuntime = new Dictionary<SceneId, SaveSceneRuntime>(save.SceneRuntime)
        {
            [ToyWorld.Hall] = save.SceneRuntime[ToyWorld.Hall] with { VisitCount = -1 }
        };

        AssertRejected(save with { SceneRuntime = sceneRuntime });
    }

    [Fact]
    public void TryRestore_SceneRuntimeWithNullHotspots_IsAccepted()
    {
        var session = ToyWorld.CreateSession();
        var save = session.CreateSave();
        var sceneRuntime = new Dictionary<SceneId, SaveSceneRuntime>(save.SceneRuntime)
        {
            [ToyWorld.Hall] = save.SceneRuntime[ToyWorld.Hall] with { Hotspots = null! }
        };

        var restored = session.TryRestore(save with { SceneRuntime = sceneRuntime }, out var error);

        restored.ShouldBeTrue();
        error.ShouldBeNull();
    }

    [Fact]
    public void TryRestore_SceneRuntimeWithUnknownOrNullHotspotState_ReturnsInvalidSnapshot()
    {
        var save = NewSave();
        var unknownHotspot = new Dictionary<SceneId, SaveSceneRuntime>(save.SceneRuntime)
        {
            [ToyWorld.Hall] = save.SceneRuntime[ToyWorld.Hall] with
            {
                Hotspots = new Dictionary<HotspotId, SaveHotspotRuntime>
                {
                    [new HotspotId("hotspot.toy.missing")] = new SaveHotspotRuntime()
                }
            }
        };
        var nullHotspot = new Dictionary<SceneId, SaveSceneRuntime>(save.SceneRuntime)
        {
            [ToyWorld.Hall] = save.SceneRuntime[ToyWorld.Hall] with
            {
                Hotspots = new Dictionary<HotspotId, SaveHotspotRuntime>
                {
                    [ToyWorld.Box] = null!
                }
            }
        };

        AssertRejected(save with { SceneRuntime = unknownHotspot });
        AssertRejected(save with { SceneRuntime = nullHotspot });
    }

    [Fact]
    public void TryRestore_SceneRuntimeWithNullProperties_IsAccepted()
    {
        var session = ToyWorld.CreateSession();
        var save = session.CreateSave();
        var sceneRuntime = new Dictionary<SceneId, SaveSceneRuntime>(save.SceneRuntime)
        {
            [ToyWorld.Hall] = save.SceneRuntime[ToyWorld.Hall] with { Properties = null! }
        };

        var restored = session.TryRestore(save with { SceneRuntime = sceneRuntime }, out var error);

        restored.ShouldBeTrue();
        error.ShouldBeNull();
    }

    [Fact]
    public void TryRestore_SceneRuntimeWithInvalidPropertyEntry_ReturnsInvalidSnapshot()
    {
        var save = NewSave();
        var sceneRuntime = new Dictionary<SceneId, SaveSceneRuntime>(save.SceneRuntime)
        {
            [ToyWorld.Hall] = save.SceneRuntime[ToyWorld.Hall] with
            {
                Properties = new Dictionary<string, string> { [" "] = "value" }
            }
        };

        AssertRejected(save with { SceneRuntime = sceneRuntime });
    }

    [Fact]
    public void TryRestore_ActiveSequenceWithMismatchedScopeOrOrigin_ReturnsInvalidSnapshot()
    {
        var save = NewSave();

        AssertRejected(save with
        {
            ActiveSequences =
            [
                new SaveActiveSequence(ToyWorld.IntroSequence, 0, SequenceScope.Global)
            ]
        });
        AssertRejected(save with
        {
            ActiveSequences =
            [
                new SaveActiveSequence(
                    ToyWorld.IntroSequence,
                    0,
                    SequenceScope.Scene,
                    OriginScene: new SceneId("scene.toy.missing"))
            ]
        });
    }

    [Fact]
    public void TryRestore_SceneRuntimeWithValidHotspotAndPropertyEntries_IsAccepted()
    {
        var session = ToyWorld.CreateSession();
        var save = session.CreateSave();
        var sceneRuntime = new Dictionary<SceneId, SaveSceneRuntime>(save.SceneRuntime)
        {
            [ToyWorld.Hall] = save.SceneRuntime[ToyWorld.Hall] with
            {
                Hotspots = new Dictionary<HotspotId, SaveHotspotRuntime>
                {
                    [ToyWorld.Box] = new SaveHotspotRuntime { VisibleOverride = true, EnabledOverride = false }
                },
                Properties = new Dictionary<string, string> { ["state"] = "open" }
            }
        };

        var restored = session.TryRestore(save with { SceneRuntime = sceneRuntime }, out var error);

        restored.ShouldBeTrue();
        error.ShouldBeNull();
        session.State.Scenes[ToyWorld.Hall].Hotspots[ToyWorld.Box].VisibleOverride.ShouldBe(true);
        session.State.Scenes[ToyWorld.Hall].Hotspots[ToyWorld.Box].EnabledOverride.ShouldBe(false);
        session.State.Scenes[ToyWorld.Hall].Properties["state"].ShouldBe("open");
    }

    [Fact]
    public void TryRestore_SceneRuntimeWithNullSpritePositions_IsAccepted()
    {
        var session = ToyWorld.CreateSession();
        var save = session.CreateSave();
        var sceneRuntime = new Dictionary<SceneId, SaveSceneRuntime>(save.SceneRuntime)
        {
            [ToyWorld.Hall] = save.SceneRuntime[ToyWorld.Hall] with { SpritePositions = null! }
        };

        var restored = session.TryRestore(save with { SceneRuntime = sceneRuntime }, out var error);

        restored.ShouldBeTrue();
        error.ShouldBeNull();
        session.State.Scenes[ToyWorld.Hall].SpritePositions.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(" ", 10, 10)]
    [InlineData("scene.test.sprite", double.NaN, 10)]
    [InlineData("scene.test.sprite", 10, double.PositiveInfinity)]
    public void TryRestore_SceneRuntimeWithInvalidSpritePositionEntry_ReturnsInvalidSnapshot(
        string assetKey,
        double x,
        double y)
    {
        var save = NewSave();
        var sceneRuntime = new Dictionary<SceneId, SaveSceneRuntime>(save.SceneRuntime)
        {
            [ToyWorld.Hall] = save.SceneRuntime[ToyWorld.Hall] with
            {
                SpritePositions = new Dictionary<string, ScenePoint> { [assetKey] = new ScenePoint(x, y) }
            }
        };

        AssertRejected(save with { SceneRuntime = sceneRuntime });
    }

    [Fact]
    public void TryRestore_SceneRuntimeWithUnknownSpritePositionKey_ReturnsInvalidSnapshot()
    {
        var save = NewSave();
        var sceneRuntime = new Dictionary<SceneId, SaveSceneRuntime>(save.SceneRuntime)
        {
            [ToyWorld.Hall] = save.SceneRuntime[ToyWorld.Hall] with
            {
                SpritePositions = new Dictionary<string, ScenePoint>
                {
                    ["scene.test.missing"] = new ScenePoint(10, 10)
                }
            }
        };

        AssertRejected(save with { SceneRuntime = sceneRuntime });
    }

    [Fact]
    public void TryRestore_SceneRuntimeWithSpritePositionKeyFromAnotherScene_IsAccepted()
    {
        var baseWorld = ToyWorld.Create();
        var yard = baseWorld.FindScene(ToyWorld.Yard)!;
        const string spriteKey = "scene.test.yard-sprite";
        var world = ToyWorld.ReplaceScene(baseWorld, yard with
        {
            Sprites = [new SceneSpriteDefinition(spriteKey, new ScenePoint(0, 0), 10, 10)]
        });
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        var save = session.CreateSave();
        var sceneRuntime = new Dictionary<SceneId, SaveSceneRuntime>(save.SceneRuntime)
        {
            [ToyWorld.Hall] = save.SceneRuntime[ToyWorld.Hall] with
            {
                SpritePositions = new Dictionary<string, ScenePoint>
                {
                    [spriteKey] = new ScenePoint(10, 10)
                }
            }
        };

        var restored = session.TryRestore(save with { SceneRuntime = sceneRuntime }, out var error);

        restored.ShouldBeTrue();
        error.ShouldBeNull();
    }
}
