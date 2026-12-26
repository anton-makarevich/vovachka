using Sanet.Quest.Core;
using Sanet.Quest.Persistence;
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
    public void TryRestore_InvalidInventoryOrSceneRuntimeReference_ReturnsInvalidSnapshot()
    {
        var save = NewSave();
        var missingItem = new ItemId("item.toy.missing");
        var missingScene = new SceneId("scene.toy.missing");

        AssertRejected(save with { Inventory = [new SaveInventoryItem(missingItem, 1)] });
        AssertRejected(save with { Inventory = [new SaveInventoryItem(ToyWorld.Key, -1)] });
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
}
