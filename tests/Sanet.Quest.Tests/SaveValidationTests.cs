using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Persistence;
using Sanet.Quest.Runtime;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class SaveValidationTests
{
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

    private static SaveGame NewSave() =>
        ToyWorld.CreateSession(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)).CreateSave();

    private static void AssertRejected(SaveGame save)
    {
        var session = ToyWorld.CreateSession();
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
